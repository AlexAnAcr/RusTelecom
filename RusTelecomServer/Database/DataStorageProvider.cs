using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;



namespace RusTelecomServer {
    internal class DataStorageProvider : IDisposable {

        //Any
        internal string Login(WebStructs.LoginData data) {
            lock (this) {
                var dbuser = db.table_users
                .Where(e => e.passport == data.passport && e.password_sha1_base64 == data.password_sha1_base64)
                .AsTracking()
                .First();

                string rtoken;
                byte[] token = new byte[40];
                while (true) {
                    Program.randomGenerator.GetBytes(token);
                    rtoken = Convert.ToBase64String(token);

                    db.table_sessions.Add(new() {
                        user = dbuser,
                        token = rtoken,
                        valid_untill = DateTime.Now.AddDays(1)
                    });

                    try {
                        db.SaveChanges();
                        break;
                    } catch (DbUpdateException) { }
                }

                return rtoken;
            }
        }

        //Any
        internal void UnLogin(string token) {
            lock (this) {
                db.table_sessions.Remove(db.table_sessions.Where(e => e.token == token).AsTracking().First());

                db.SaveChanges();
            }
        }

        //Any
        internal WebStructs.ViewAvailRoles GetAvailRoles(string token) {
            lock (this) {
                var dbuser = db.table_sessions
               .Where(e => e.token == token)
               .Include(p => p.user.client_profile)
               .Include(p => p.user.staff_profile)
               .Include(p => p.user.director_profile)
               .First().user;

                var result = new WebStructs.ViewAvailRoles() {
                    client = dbuser.client_profile.Any(),
                    staff = dbuser.staff_profile.Any(),
                    director = dbuser.director_profile.Any()
                };

                return result;
            }
        }

        //Any
        internal IEnumerable<WebStructs.ViewTimeSlot> ViewTimeSlots() {
            lock (this) {
                var slots = db.table_timeslots
                .Include(p => p.disables)
                .AsSingleQuery()
                .Select(x => new WebStructs.ViewTimeSlot() {
                    time_slot_id = x.id,
                    slot_start = x.slot_start,
                    slot_end = x.slot_end,
                    day_of_week = x.day_of_week,
                    disables = x.disables.Select(y => y.date)
                })
                .ToList();

                return slots;
            }
        }

        //Any
        internal IEnumerable<WebStructs.Station> ViewStations() {
            lock (this) {
                var slots = db.table_stations
                .Select(x => new WebStructs.Station() {
                    number = x.number,
                    address = x.address
                })
                .ToList();

                return slots;
            }
        }

        //Any
        internal WebStructs.ViewTariffDetails ViewTariffDetails(ushort tariff_id) {
            lock (this) {
                var tariff = db.table_tariffs
                .Where(e => e.id == tariff_id)
                .First();

                return new() {
                    id = tariff.id,
                    amount = tariff.amount,
                    name = tariff.name,
                    description = tariff.description,
                    pay_period = tariff.pay_period
                };
            }
        }

        //Any
        internal IEnumerable<WebStructs.ViewTariffDetails> ViewTariffsDetails() {
            lock (this) {
                var tariffs = db.table_tariffs
                .Select(x => new WebStructs.ViewTariffDetails() {
                    id = x.id,
                    amount = x.amount,
                    name = x.name,
                    description = x.description,
                    pay_period = x.pay_period
                })
                .ToList();

                return tariffs;
            }
        }

        //Any
        internal IEnumerable<ulong> GetSomeNumbers(string token, ushort preferred_station) {
            lock (this) {
                if (!db.table_sessions.Where(e => e.token == token).Any() ||
                !db.table_stations.Where(e => e.number == preferred_station).Any()) {
                    throw new Exception();
                }

                List<ulong> numers = new();

                byte[] bytes = new byte[4]; //Randon 10 digits (or more)
                string station_str = preferred_station.ToString();

                for (byte i = 0; i != 20 && numers.Count != 10; ++i) {
                    Program.randomGenerator.GetBytes(bytes);
                    ulong temp = ulong.Parse(station_str + BitConverter.ToUInt32(bytes).ToString().PadLeft(10, '0').Substring(station_str.Length));

                    if (!db.table_phones.Where(e => e.number == temp).Any()) {
                        numers.Add(temp);
                    }
                }

                return numers;
            }
        }

        //Client
        internal void Register(WebStructs.RegisterClientData data) {
            DbStructs.dbUser user = new() {
                passport = data.passport,
                password_sha1_base64 = data.password_sha1_base64,
                name = data.name
            };

            lock (this) {
                db.table_users.Add(user);

                db.table_clients.Add(new() {
                    user = user,
                    register_time = DateTime.Now
                });

                db.SaveChanges();
            }
        }

        //Client
        internal void CreateTicket_AddPhone(string token, WebStructs.CreateTicket_PhoneAddData data) {
            var now = DateTime.Now;
            if (data.target_date.Date.Subtract(now).TotalDays > 7) throw new Exception();

            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.client_profile)
                .AsTracking()
                .First().user;

                var dbslot = db.table_timeslots
                      .Where(e => e.id == data.time_slot_id)
                      .Include(p => p.disables)
                      .AsTracking()
                      .First();

                if (now.Date == data.target_date.Date && now.Date + dbslot.slot_start.TimeOfDay < now) throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == data.station_number)
                    .AsTracking()
                    .First();

                var dbtariff = db.table_tariffs
                    .Where(e => e.id == data.tariff_id)
                    .AsTracking()
                    .First();

                {
                    string number_str = data.number.ToString();
                    if (dbslot.disables.Any(e => e.date == data.target_date.Date)
                    || db.table_phones.Any(e => e.number == data.number)
                    || !db.table_stations.AsEnumerable().Any(e => number_str.StartsWith(e.number.ToString()))) {
                        throw new Exception();
                    }
                }

                DbStructs.dbTicket dbticket = new() {
                    client = dbuser.client_profile.First(),
                    target_date = data.target_date.Date,
                    target_time_slot = dbslot,
                    preferred_station = dbstation,
                    tariff = dbtariff,

                };

                db.table_tickets.Add(dbticket);

                db.table_tickets_phonereg.Add(new() {
                    number = data.number,
                    setup_address = data.setup_address,
                    ticket = dbticket
                });

                db.SaveChanges();
            }
        }

        //Client
        internal void CreateTicket_RemovePhone(string token, WebStructs.CreateTicket_PhoneRemoveData data) {
            var now = DateTime.Now;
            if (data.target_date.Date.Subtract(now).TotalDays > 7) throw new Exception();

            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.client_profile)
                .ThenInclude(p => p.phones)
                .AsTracking()
                .First().user;

                var dbslot = db.table_timeslots
                      .Where(e => e.id == data.time_slot_id)
                      .Include(p => p.disables)
                      .AsTracking()
                      .First();

                if (now.Date == data.target_date.Date && now.Date + dbslot.slot_start.TimeOfDay < now) throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == data.station_number)
                    .AsTracking()
                    .First();

                var cprofile = dbuser.client_profile.First();

                var dbphone = cprofile.phones.First(e => e.number == data.number);

                if (dbslot.disables.Any(e => e.date == data.target_date.Date)) {
                    throw new Exception();
                }

                db.table_tickets.Add(new() {
                    client = cprofile,
                    target_date = data.target_date.Date,
                    target_time_slot = dbslot,
                    preferred_station = dbstation,
                    phone = dbphone
                });

                db.SaveChanges();
            }
        }

        //Client
        internal void CreateTicket_ChangeTariff(string token, WebStructs.CreateTicket_ChangeTariffData data) {
            var now = DateTime.Now;
            if (data.target_date.Date.Subtract(now).TotalDays > 7) throw new Exception();

            lock (this) {
                var dbuser = db.table_sessions
                    .Where(e => e.token == token)
                    .Include(p => p.user.client_profile)
                    .ThenInclude(p => p.phones)
                    .AsTracking()
                    .First().user;

                var dbslot = db.table_timeslots
                      .Where(e => e.id == data.time_slot_id)
                      .Include(p => p.disables)
                      .AsTracking()
                      .First();

                if (now.Date == data.target_date.Date && now.Date + dbslot.slot_start.TimeOfDay < now) throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == data.station_number)
                    .AsTracking()
                    .First();

                var dbtariff = db.table_tariffs
                    .Where(e => e.id == data.tariff_id)
                    .AsTracking()
                    .First();

                var cprofile = dbuser.client_profile.First();

                var dbphone = cprofile.phones.First(e => e.number == data.number);

                if (dbslot.disables.Any(e => e.date == data.target_date.Date)) {
                    throw new Exception();
                }

                db.table_tickets.Add(new() {
                    client = cprofile,
                    target_date = data.target_date.Date,
                    target_time_slot = dbslot,
                    preferred_station = dbstation,
                    tariff = dbtariff,
                    phone = dbphone
                });

                db.SaveChanges();
            }
        }

        //Client
        internal void CreateTicket_Pay(string token, WebStructs.CreateTicket_PayData data) {
            var now = DateTime.Now;
            if (data.target_date.Date.Subtract(now).TotalDays > 7) throw new Exception();

            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.client_profile)
                .AsTracking()
                .First().user;

                var dbslot = db.table_timeslots
                      .Where(e => e.id == data.time_slot_id)
                      .Include(p => p.disables)
                      .AsTracking()
                      .First();

                if (now.Date == data.target_date.Date && now.Date + dbslot.slot_start.TimeOfDay < now) throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == data.station_number)
                    .AsTracking()
                    .First();

                if (dbslot.disables.Any(e => e.date == data.target_date.Date)) {
                    throw new Exception();
                }

                db.table_tickets.Add(new() {
                    client = dbuser.client_profile.First(),
                    target_date = data.target_date.Date,
                    target_time_slot = dbslot,
                    preferred_station = dbstation
                });

                db.SaveChanges();
            }
        }

        //Client
        internal WebStructs.ViewClientSelfProfile ViewSelfProfile(string token) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.client_profile)
                .ThenInclude(p => p.tickets)
                .ThenInclude(p => p.target_time_slot)
                .Include(p => p.user.client_profile)
                .ThenInclude(p => p.phones)
                .ThenInclude(p => p.tariff)
                .First().user;

                var cprofile = dbuser.client_profile.First();

                WebStructs.ViewClientSelfProfile result = new() {
                    name = dbuser.name,
                    passport = dbuser.passport,
                    register_time = cprofile.register_time,
                    tickets = cprofile.tickets.Select(x => new WebStructs.ViewClientSelfProfile.Ticket {
                        id = x.id,
                        kind = (x.phone_number.HasValue && x.tariff_id.HasValue ? WebStructs.ViewClientSelfProfile.Ticket.TicketType.TARIFF_CHANGE :
                                (x.phone_number.HasValue && !x.tariff_id.HasValue ? WebStructs.ViewClientSelfProfile.Ticket.TicketType.CLOSE_PHONE :
                                (!x.phone_number.HasValue && x.tariff_id.HasValue ? WebStructs.ViewClientSelfProfile.Ticket.TicketType.NEW_PHONE : WebStructs.ViewClientSelfProfile.Ticket.TicketType.PAY_PHONES))),
                        time_start = x.target_date.AddHours(x.target_time_slot.slot_start.Hour).AddMinutes(x.target_time_slot.slot_start.Minute).AddSeconds(x.target_time_slot.slot_start.Second),
                        time_end = x.target_date.AddHours(x.target_time_slot.slot_end.Hour).AddMinutes(x.target_time_slot.slot_end.Minute).AddSeconds(x.target_time_slot.slot_end.Second)
                    }),
                    phones = cprofile.phones.Select(x => new WebStructs.ViewClientSelfProfile.Phone {
                        number = x.number,
                        setup_address = x.setup_address,
                        tariff_name = x.tariff.name
                    })
                };

                return result;
            }
        }

        //Client
        internal IEnumerable<WebStructs.ViewClientProfile_Pays> ViewSelfPays(string token, ulong number) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.client_profile)
                .ThenInclude(p => p.phones) //Need for fast check of occurence
                .First().user;

                var cprofile = dbuser.client_profile.First();

                if (!cprofile.phones.Any(e => e.number == number))
                    throw new Exception();

                var dbpays = db.table_pays.Where(e => e.phone_number == number)
                    .Include(p => p.tariff)
                    .Select(x => new WebStructs.ViewClientProfile_Pays() {
                        paytime = x.paytime,
                        amount = x.amount,
                        tariff_id = x.tariff_id,
                        tariff_name = x.tariff_id.HasValue ? x.tariff.name : null
                    })
                    .ToList();

                return dbpays;
            }
        }

        //Client
        internal WebStructs.ViewSelfTicketDetails ViewSelfTicketDetails(string token, uint ticket_id) {
            lock (this) {
                var dbuser = db.table_sessions
                               .Where(e => e.token == token)
                               .Include(p => p.user.client_profile)
                               .First().user;

                var cprofile = dbuser.client_profile.First();

                var dbticket = db.table_tickets
                    .Where(e => e.id == ticket_id && e.client_id == cprofile.id)
                    .Include(p => p.worker)
                    .Include(p => p.phonereg)
                    .Include(p => p.preferred_station)
                    .Include(p => p.target_time_slot)
                    .First();

                WebStructs.ViewSelfTicketDetails result = new() {
                    id = dbticket.id,
                    target_time_slot_id = dbticket.target_time_slot_id,
                    kind = (dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE :
                                (dbticket.phone_number.HasValue && !dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE :
                                (!dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE : WebStructs.ViewSelfTicketDetails.TicketType.PAY_PHONES))),
                    time_start = dbticket.target_date.AddHours(dbticket.target_time_slot.slot_start.Hour).AddMinutes(dbticket.target_time_slot.slot_start.Minute).AddSeconds(dbticket.target_time_slot.slot_start.Second),
                    time_end = dbticket.target_date.AddHours(dbticket.target_time_slot.slot_end.Hour).AddMinutes(dbticket.target_time_slot.slot_end.Minute).AddSeconds(dbticket.target_time_slot.slot_end.Second),
                    worker_name = dbticket.worker_id.HasValue ? dbticket.worker.user.name : null,
                    station_address = dbticket.preferred_station.address
                };

                switch (result.kind) {
                    case WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE: {
                        var phreg = dbticket.phonereg.First();
                        result.more_info = new WebStructs.ViewSelfTicketDetails.RegPhone() {
                            number = phreg.number,
                            setup_address = phreg.setup_address
                        };
                    }
                    break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE:
                        result.more_info = dbticket.phone_number.Value;
                        break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE:
                        result.more_info = new WebStructs.ViewSelfTicketDetails.ChTariffData() {
                            number = dbticket.phone_number.Value,
                            tariff_id = dbticket.tariff_id.Value
                        };
                        break;
                    default:
                        result.more_info = null;
                        break;
                }

                return result;
            }
        }

        //Client
        internal IEnumerable<WebStructs.ViewSelfTicketDetails> ViewSelfTicketsDetails(string token) {
            lock (this) {
                var dbuser = db.table_sessions
               .Where(e => e.token == token)
               .Include(p => p.user.client_profile)
               .First().user;

                var cprofile = dbuser.client_profile.First();

                var result = db.table_tickets
                    .Where(e => e.client_id == cprofile.id)
                    .Include(p => p.worker)
                    .Include(p => p.phonereg)
                    .Include(p => p.preferred_station)
                    .Include(p => p.target_time_slot)
                    .Select(p => new KeyValuePair<WebStructs.ViewSelfTicketDetails.TicketType, DbStructs.dbTicket>((p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE :
                                (p.phone_number.HasValue && !p.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE :
                                (!p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE : WebStructs.ViewSelfTicketDetails.TicketType.PAY_PHONES))), p))
                    .ToList()
                    .Select(x => new WebStructs.ViewSelfTicketDetails() {
                        id = x.Value.id,
                        target_time_slot_id = x.Value.target_time_slot_id,
                        kind = x.Key,
                        time_start = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_start.Hour).AddMinutes(x.Value.target_time_slot.slot_start.Minute).AddSeconds(x.Value.target_time_slot.slot_start.Second),
                        time_end = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_end.Hour).AddMinutes(x.Value.target_time_slot.slot_end.Minute).AddSeconds(x.Value.target_time_slot.slot_end.Second),
                        worker_name = x.Value.worker_id.HasValue ? x.Value.worker.user.name : null,
                        station_address = x.Value.preferred_station.address,
                        more_info = (x.Key == WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE ? new WebStructs.ViewSelfTicketDetails.RegPhone() {
                            number = x.Value.phonereg.First().number,
                            setup_address = x.Value.phonereg.First().setup_address
                        } : (x.Key == WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE ? x.Value.phone_number.Value
                          : (x.Key == WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE ? new WebStructs.ViewSelfTicketDetails.ChTariffData() {
                              number = x.Value.phone_number.Value,
                              tariff_id = x.Value.tariff_id.Value
                          } : null)))
                    });

                return result;
            }
        }

        //Client
        internal WebStructs.ViewSelfPhoneDetails ViewSelfPhoneDetails(string token, ulong phone) {
            lock (this) {
                var dbuser = db.table_sessions
               .Where(e => e.token == token)
               .Include(p => p.user.client_profile)
               .First().user;

                var cprofile = dbuser.client_profile.First();

                var dbphone = db.table_phones
                    .Where(e => e.number == phone && e.client_id == cprofile.id)
                    .Include(p => p.tariff)
                    .Include(p => p.station)
                    .First();

                WebStructs.ViewSelfPhoneDetails result = new() {
                    number = dbphone.number,
                    setup_address = dbphone.setup_address,
                    setup_time = dbphone.setup_time,
                    tariff_id = dbphone.tariff_id,
                    tariff_name = dbphone.tariff.name,
                    station_number = dbphone.station_number,
                    station_address = dbphone.station.address
                };

                return result;
            }
        }

        //Client
        internal IEnumerable<WebStructs.ViewSelfPhoneDetails> ViewSelfPhonesDetails(string token) {
            lock (this) {
                var dbuser = db.table_sessions
               .Where(e => e.token == token)
               .Include(p => p.user.client_profile)
               .First().user;

                var cprofile = dbuser.client_profile.First();

                var result = db.table_phones
                    .Where(e => e.client_id == cprofile.id)
                    .Include(p => p.tariff)
                    .Include(p => p.station)
                    .Select(x => new WebStructs.ViewSelfPhoneDetails() {
                        number = x.number,
                        setup_address = x.setup_address,
                        setup_time = x.setup_time,
                        tariff_id = x.tariff_id,
                        tariff_name = x.tariff.name,
                        station_number = x.station_number,
                        station_address = x.station.address
                    })
                    .ToList();

                return result;
            }
        }

        //Staff
        internal IEnumerable<WebStructs.ViewStaffsTicket> ListUnhandedStaffsTickets(string token) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var now = DateTime.Now;

                var result = db.table_tickets
                    .Where(e => e.preferred_station_number == sprofile.station_number && !e.worker_id.HasValue)
                    .Include(p => p.phonereg)
                    .Include(p => p.target_time_slot)
                    .Where(e => now.Date == e.target_date && now.Date.AddHours(e.target_time_slot.slot_start.Hour).AddMinutes(e.target_time_slot.slot_start.Minute).AddSeconds(e.target_time_slot.slot_start.Second) <= now && now.Date.AddHours(e.target_time_slot.slot_end.Hour).AddMinutes(e.target_time_slot.slot_end.Minute).AddSeconds(e.target_time_slot.slot_end.Second) >= now)
                    .Select(p => new KeyValuePair<WebStructs.ViewStaffsTicket.TicketType, DbStructs.dbTicket>((p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE :
                                (p.phone_number.HasValue && !p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE :
                                (!p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE : WebStructs.ViewStaffsTicket.TicketType.PAY_PHONES))), p))
                    .ToList()
                    .Select(x => new WebStructs.ViewStaffsTicket() {
                        id = x.Value.id,
                        target_time_slot_id = x.Value.target_time_slot_id,
                        kind = x.Key,
                        time_start = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_start.Hour).AddMinutes(x.Value.target_time_slot.slot_start.Minute).AddSeconds(x.Value.target_time_slot.slot_start.Second),
                        time_end = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_end.Hour).AddMinutes(x.Value.target_time_slot.slot_end.Minute).AddSeconds(x.Value.target_time_slot.slot_end.Second),
                        client_id = x.Value.client_id,
                        more_info = (x.Key == WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE ? new WebStructs.ViewStaffsTicket.RegPhone() {
                            number = x.Value.phonereg.First().number,
                            setup_address = x.Value.phonereg.First().setup_address
                        } : (x.Key == WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE ? x.Value.phone_number.Value
                          : (x.Key == WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE ? new WebStructs.ViewStaffsTicket.ChTariffData() {
                              number = x.Value.phone_number.Value,
                              tariff_id = x.Value.tariff_id.Value
                          } : null)))
                    });

                return result;
            }
        }

        //Staff
        internal IEnumerable<WebStructs.ViewStaffsTicket> ListTakenTickets(string token) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var result = db.table_tickets
                    .Where(e => e.preferred_station_number == sprofile.station_number && e.worker_id == sprofile.id)
                    .Include(p => p.phonereg)
                    .Include(p => p.target_time_slot)
                    .Select(p => new KeyValuePair<WebStructs.ViewStaffsTicket.TicketType, DbStructs.dbTicket>((p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE :
                                (p.phone_number.HasValue && !p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE :
                                (!p.phone_number.HasValue && p.tariff_id.HasValue ? WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE : WebStructs.ViewStaffsTicket.TicketType.PAY_PHONES))), p))
                    .ToList()
                    .Select(x => new WebStructs.ViewStaffsTicket() {
                        id = x.Value.id,
                        target_time_slot_id = x.Value.target_time_slot_id,
                        kind = x.Key,
                        time_start = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_start.Hour).AddMinutes(x.Value.target_time_slot.slot_start.Minute).AddSeconds(x.Value.target_time_slot.slot_start.Second),
                        time_end = x.Value.target_date.AddHours(x.Value.target_time_slot.slot_end.Hour).AddMinutes(x.Value.target_time_slot.slot_end.Minute).AddSeconds(x.Value.target_time_slot.slot_end.Second),
                        client_id = x.Value.client_id,
                        more_info = (x.Key == WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE ? new WebStructs.ViewStaffsTicket.RegPhone() {
                            number = x.Value.phonereg.First().number,
                            setup_address = x.Value.phonereg.First().setup_address
                        } : (x.Key == WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE ? x.Value.phone_number.Value
                          : (x.Key == WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE ? new WebStructs.ViewStaffsTicket.ChTariffData() {
                              number = x.Value.phone_number.Value,
                              tariff_id = x.Value.tariff_id.Value
                          } : null)))
                    });

                return result;
            }
        }

        //Staff
        internal void TakeTicket(string token, uint ticket_id) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .AsTracking()
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var result = db.table_tickets
                    .Where(e => e.preferred_station_number == sprofile.station_number && !e.worker_id.HasValue && e.id == ticket_id)
                    .AsTracking()
                    .First()
                    .worker = sprofile;

                db.SaveChanges();
            }
        }

        //Staff
        internal WebStructs.ViewClientProfile ViewClientProfile(string token, uint client_id) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var cprofile = db.table_clients
                    .Where(e => e.id == client_id)
                    .Include(p => p.user)
                    .Include(p => p.phones.Where(e => e.station_number == sprofile.station_number))
                    .First();

                var result = new WebStructs.ViewClientProfile() {
                    name = cprofile.user.name,
                    passport = cprofile.user.passport,
                    register_time = cprofile.register_time,
                    phones = cprofile.phones.Where(e => e.station_number == sprofile.station_number)
                                         .Select(y => new WebStructs.ViewClientProfile.Phone() {
                                             number = y.number,
                                             setup_address = y.setup_address,
                                             setup_time = y.setup_time,
                                             tariff_id = y.tariff_id
                                         })
                };

                return result;
            }
        }

        //Staff
        internal IEnumerable<WebStructs.ViewClientProfile_Pays> ViewPhonePays(string token, ulong number) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                if (!db.table_phones.Any(e => e.number == number && e.station_number == sprofile.station_number))
                    throw new Exception();

                var dbpays = db.table_pays.Where(e => e.phone_number == number)
                    .Include(p => p.tariff)
                    .Select(x => new WebStructs.ViewClientProfile_Pays() {
                        paytime = x.paytime,
                        amount = x.amount,
                        tariff_id = x.tariff_id,
                        tariff_name = x.tariff_id.HasValue ? x.tariff.name : null
                    })
                    .ToList();

                return dbpays;
            }
        }

        //Staff
        internal IEnumerable<WebStructs.ViewDebtPhone> ListDebtPhoneNumbers(string token) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var now = DateTime.Now;
                var result = db.table_phones
                    .Where(e => e.station_number == sprofile.station_number)
                    .Include(p => p.pays)
                    .Include(p => p.tariff)
                    .Where(e => e.pays.Any() && (e.pays.First().paytime.AddMonths(e.tariff.pay_period.Month - 1).AddDays(e.tariff.pay_period.Day - 1).AddHours(e.tariff.pay_period.Hour).AddMinutes(e.tariff.pay_period.Minute).AddSeconds(e.tariff.pay_period.Second) < now) || (e.setup_time.AddMonths(e.tariff.pay_period.Month - 1).AddDays(e.tariff.pay_period.Day - 1).AddHours(e.tariff.pay_period.Hour).AddMinutes(e.tariff.pay_period.Minute).AddSeconds(e.tariff.pay_period.Second) < now))
                    .Select(x => new WebStructs.ViewDebtPhone() {
                        number = x.number,
                        tariff_id = x.tariff_id,
                        last_payed = (x.pays.Any() ? x.pays.First().paytime : x.setup_time),
                        tariff_pay_period = x.tariff.pay_period
                    })
                    .ToList();

                return result;
            }
        }
        
        //Staff
        internal void DoneTakenTicket(string token, uint ticket_id) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var now = DateTime.Now;
                var dbticket = db.table_tickets
                    .Where(e => e.preferred_station_number == sprofile.station_number && e.worker_id == sprofile.id && e.id == ticket_id
                            && now.Date == e.target_date && now.Date.AddHours(e.target_time_slot.slot_start.Hour).AddMinutes(e.target_time_slot.slot_start.Minute).AddSeconds(e.target_time_slot.slot_start.Second) <= now && now.Date.AddHours(e.target_time_slot.slot_end.Hour).AddMinutes(e.target_time_slot.slot_end.Minute).AddSeconds(e.target_time_slot.slot_end.Second) >= now)
                    .Include(p => p.phone)
                    .Include(p => p.tariff)
                    .AsTracking()
                    .First();

                if (dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue) { //Ch tariff
                    dbticket.phone.tariff = dbticket.tariff;
                } else if (!dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue) { //Reg phone
                    var ticket2 = db.table_tickets
                        .Where(e => e.id == ticket_id)
                        .Include(p => p.phonereg)
                        .Include(p => p.client)
                        .Include(p => p.preferred_station)
                        .AsTracking()
                        .First();
                    var phreg = ticket2.phonereg.First();
                    db.table_phones.Add(new() {
                        number = phreg.number,
                        setup_address = phreg.setup_address,
                        client = ticket2.client,
                        setup_time = now,
                        tariff = dbticket.tariff,
                        station = ticket2.preferred_station
                    });
                } else if (dbticket.phone_number.HasValue && !dbticket.tariff_id.HasValue) { //Remove phone
                    db.table_phones.Remove(dbticket.phone);
                } //else if (!dbticket.phone_number.HasValue && !dbticket.tariff_id.HasValue) //Pays

                db.table_tickets.Remove(dbticket);

                db.SaveChanges();
            }
        }

        //Staff
        internal void CancelTakenTicket(string token, uint ticket_id) {
            lock (this) {
                var dbuser = db.table_sessions
                    .Where(e => e.token == token)
                    .Include(p => p.user.staff_profile)
                    .First().user;

                var sprofile = dbuser.staff_profile.First();

                var now = DateTime.Now;
                var dbticket = db.table_tickets
                    .Where(e => e.preferred_station_number == sprofile.station_number && e.worker_id == sprofile.id && e.id == ticket_id
                            && now.Date == e.target_date && now.Date.AddHours(e.target_time_slot.slot_start.Hour).AddMinutes(e.target_time_slot.slot_start.Minute).AddSeconds(e.target_time_slot.slot_start.Second) <= now && now.Date.AddHours(e.target_time_slot.slot_end.Hour).AddMinutes(e.target_time_slot.slot_end.Minute).AddSeconds(e.target_time_slot.slot_end.Second) >= now)
                    .Include(p => p.phonereg)
                    .AsTracking()
                    .First();

                if (!dbticket.phone_number.HasValue && !dbticket.tariff_id.HasValue)
                    throw new Exception(); //Pay ticket can't be failed, can only be done

                db.table_tickets.Remove(dbticket);

                db.SaveChanges();
            }
        }

        //Staff
        internal void CloseDebtPhoneNumber(string token, ulong number) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var now = DateTime.Now;

                var result = db.table_phones
                    .Where(e => e.station_number == sprofile.station_number && e.number == number)
                    .Include(p => p.pays)
                    .Include(p => p.tariff)
                    .Where(e => e.pays.Any() && (e.pays.First().paytime.AddMonths(e.tariff.pay_period.Month - 1).AddDays(e.tariff.pay_period.Day - 1).AddHours(e.tariff.pay_period.Hour).AddMinutes(e.tariff.pay_period.Minute).AddSeconds(e.tariff.pay_period.Second) < now) || (e.setup_time.AddMonths(e.tariff.pay_period.Month - 1).AddDays(e.tariff.pay_period.Day - 1).AddHours(e.tariff.pay_period.Hour).AddMinutes(e.tariff.pay_period.Minute).AddSeconds(e.tariff.pay_period.Second) < now))
                    .AsTracking()
                    .First();

                db.table_phones.Remove(result);

                db.SaveChanges();
            }
        }

        //Staff
        internal void AccountPayedPhoneNumber(string token, ulong number) {
            lock (this) {
                var dbuser = db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.staff_profile)
                .ThenInclude(p => p.current_tickets)
                .ThenInclude(p => p.target_time_slot)
                .First().user;

                var sprofile = dbuser.staff_profile.First();

                var dbphone = db.table_phones
                    .Where(e => e.number == number)
                    .Include(p => p.tariff)
                    .AsTracking()
                    .First();

                var now = DateTime.Now;
                if (!sprofile.current_tickets.Any(e => e.client_id == dbphone.client_id
                && !e.phone_number.HasValue && !e.tariff_id.HasValue
                && now.Date == e.target_date && now.Date.AddHours(e.target_time_slot.slot_start.Hour).AddMinutes(e.target_time_slot.slot_start.Minute).AddSeconds(e.target_time_slot.slot_start.Second) <= now && now.Date.AddHours(e.target_time_slot.slot_end.Hour).AddMinutes(e.target_time_slot.slot_end.Minute).AddSeconds(e.target_time_slot.slot_end.Second) >= now)) {
                    throw new Exception();
                }

                db.table_pays.Add(new() {
                    paytime = now,
                    amount = dbphone.tariff.amount,
                    tariff = dbphone.tariff,
                    phone = dbphone
                });

                db.SaveChanges();
            }
        }

        //Director
        internal void AddStaff(string token, WebStructs.RegisterStaffData data) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == data.station_number)
                    .AsTracking()
                    .First();

                DbStructs.dbUser user = new() {
                    passport = data.passport,
                    password_sha1_base64 = data.password_sha1_base64,
                    name = data.name
                };

                db.table_users.Add(user);

                db.table_staff.Add(new() {
                    user = user,
                    station = dbstation
                });

                db.SaveChanges();
            }
        }

        //Director
        internal IEnumerable<WebStructs.ViewStaffData> ViewStaff(string token) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var result = db.table_users
                    .Include(p => p.staff_profile)
                    .ThenInclude(p => p.current_tickets)
                    .Where(e => e.staff_profile.Any())
                    .ToList()
                    .Select(x => new WebStructs.ViewStaffData() {
                        id = x.id,
                        name = x.name,
                        passport = x.passport,
                        station_number = x.staff_profile.First().station_number,
                        inwork_tickets = x.staff_profile.First().current_tickets.Select(y => y.id),
                    });

                return result;
            }
        }

        //Director
        internal WebStructs.ViewSelfTicketDetails ViewStaffTicketDetails(string token, uint ticket_id) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var dbticket = db.table_tickets
                    .Where(e => e.id == ticket_id)
                    .Include(p => p.worker)
                    .Include(p => p.phonereg)
                    .Include(p => p.preferred_station)
                    .Include(p => p.target_time_slot)
                    .First();

                WebStructs.ViewSelfTicketDetails result = new() {
                    id = dbticket.id,
                    target_time_slot_id = dbticket.target_time_slot_id,
                    kind = (dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE :
                                (dbticket.phone_number.HasValue && !dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE :
                                (!dbticket.phone_number.HasValue && dbticket.tariff_id.HasValue ? WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE : WebStructs.ViewSelfTicketDetails.TicketType.PAY_PHONES))),
                    time_start = dbticket.target_date.AddHours(dbticket.target_time_slot.slot_start.Hour).AddMinutes(dbticket.target_time_slot.slot_start.Minute).AddSeconds(dbticket.target_time_slot.slot_start.Second),
                    time_end = dbticket.target_date.AddHours(dbticket.target_time_slot.slot_end.Hour).AddMinutes(dbticket.target_time_slot.slot_end.Minute).AddSeconds(dbticket.target_time_slot.slot_end.Second),
                    worker_name = dbticket.worker_id.HasValue ? dbticket.worker.user.name : null,
                    station_address = dbticket.preferred_station.address
                };

                switch (result.kind) {
                    case WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE: {
                        var phreg = dbticket.phonereg.First();
                        result.more_info = new WebStructs.ViewSelfTicketDetails.RegPhone() {
                            number = phreg.number,
                            setup_address = phreg.setup_address
                        };
                    }
                    break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE:
                        result.more_info = dbticket.phone_number.Value;
                        break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE:
                        result.more_info = new WebStructs.ViewSelfTicketDetails.ChTariffData() {
                            number = dbticket.phone_number.Value,
                            tariff_id = dbticket.tariff_id.Value
                        };
                        break;
                    default:
                        result.more_info = null;
                        break;
                }

                return result;
            }
        }

        //Director
        internal void RemoveStaff(string token, uint staff_id) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var dbuser = db.table_users
                    .Include(p => p.staff_profile)
                    .Where(e => e.id == staff_id && e.staff_profile.Any())
                    .AsTracking()
                    .First();

                db.table_users.Remove(dbuser);

                db.SaveChanges();
            }
        }

        //Director
        internal void AddStation(string token, WebStructs.Station data) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                db.table_stations.Add(new() { 
                    number = data.number,
                    address = data.address,
                    create_time = DateTime.Now
                });

                db.SaveChanges();
            }
        }

        //Director
        internal void RemoveStation(string token, ushort staion_number) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var dbstation = db.table_stations
                    .Where(e => e.number == staion_number)
                    .AsTracking()
                    .First();

                db.table_stations.Remove(dbstation);

                db.SaveChanges();
            }
        }

        //Director
        internal void AddTariff(string token, WebStructs.CreateTariff data) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                db.table_tariffs.Add(new() {
                    name = data.name,
                    amount = data.amount,
                    pay_period = data.pay_period,
                    description = data.description
                });

                db.SaveChanges();
            }
        }

        //Director
        internal IEnumerable<WebStructs.ViewTariffsExtraDetails> ViewTariffsExtraDetails(string token) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var tariffs = db.table_tariffs
                .Include(p => p.phones)
                .Select(x => new WebStructs.ViewTariffsExtraDetails() {
                    id = x.id,
                    amount = x.amount,
                    name = x.name,
                    description = x.description,
                    pay_period = x.pay_period,
                    phones_count = (uint)x.phones.Count,
                    clients_count = (uint)db.table_clients.Include(p => p.phones).Where(e => e.phones.Where(t => t.tariff_id == x.id).Any()).Count()
                })
                .ToList();

                return tariffs;
            }
        }

        //Director
        internal void RemoveTariff(string token, ushort tariff_id) {
            lock (this) {
                if (!db.table_sessions
                .Where(e => e.token == token)
                .Include(p => p.user.director_profile)
                .First().user.director_profile.Any())
                    throw new Exception();

                var dbtariff = db.table_tariffs
                    .Where(e => e.id == tariff_id)
                    .AsTracking()
                    .First();

                db.table_tariffs.Remove(dbtariff);

                db.SaveChanges();
            }
        }


        LocalDB db;
        internal DataStorageProvider(string file_path) {
            DbContextOptionsBuilder opts = new();
            opts.UseSqlite("Data Source=\"" + file_path + "\"",
                o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
            opts.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            db = new(opts.Options);

            if (db.Database.EnsureCreated()) {
                FillWithDefaults();
            }
        }

        private void FillWithDefaults() {
            //Add simple director
            DbStructs.dbUser user = new() {
                passport = 1234567890,
                password_sha1_base64 = "W6ph5Mm5Pz8GgiULbPgzG37mj9g=", //Password: "password"
                name = "Иван Иванов"
            };

            lock (this) {
                db.table_users.Add(user);

                db.table_directors.Add(new() {
                    user = user
                });

                //Add time slots
                var weekdays = new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Tuesday,
                DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };

                foreach (var wday in weekdays) {
                    for (byte i = 9; i < 19; ++i) {
                        db.table_timeslots.Add(new() {
                            slot_start = new DateTime(2000, 1, 1, i, 0, 0),
                            slot_end = new DateTime(2000, 1, 1, i, 59, 59),
                            day_of_week = wday
                        });
                    }
                }

                db.SaveChanges();
            }
        }

        public void Dispose() {
            db.Database.CloseConnection();
            db.Dispose();
        }

        internal void CleanUp() {
            var now = DateTime.Now;

            lock (this) {
                //Remove old sessions
                db.table_sessions.RemoveRange(db.table_sessions.Where(e => e.valid_untill < now).AsTracking());
                
                //Remove old tickets
                db.table_tickets.RemoveRange(db.table_tickets.Include(p => p.target_time_slot).Where(e => e.target_date.AddHours(e.target_time_slot.slot_end.Hour).AddMinutes(e.target_time_slot.slot_end.Minute).AddSeconds(e.target_time_slot.slot_end.Second) < now).AsTracking());

                db.SaveChanges();
            }
        }

        class LocalDB : DbContext {
            internal LocalDB(DbContextOptions options) : base(options) { }

            public DbSet<DbStructs.dbUser> table_users { get; set; }
            public DbSet<DbStructs.dbStaff> table_staff { get; set; }
            public DbSet<DbStructs.dbClient> table_clients { get; set; }
            public DbSet<DbStructs.dbDirector> table_directors { get; set; }

            public DbSet<DbStructs.dbSession> table_sessions { get; set; }

            public DbSet<DbStructs.dbPhone> table_phones { get; set; }
            public DbSet<DbStructs.dbStation> table_stations { get; set; }

            public DbSet<DbStructs.dbTicket_PhoneReg> table_tickets_phonereg { get; set; }
            public DbSet<DbStructs.dbTicket> table_tickets { get; set; }

            public DbSet<DbStructs.dbPay> table_pays { get; set; }
            public DbSet<DbStructs.dbTariff> table_tariffs { get; set; }

            public DbSet<DbStructs.dbTimeSlot> table_timeslots { get; set; }
            public DbSet<DbStructs.dbTimeSlot_disabled> table_timeslots_disabled { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder) {
                modelBuilder.Entity<DbStructs.dbUser>(entity => {
                    entity.HasIndex(e => e.passport).IsUnique();

                    entity.Property(e => e.name).HasMaxLength(40);
                    entity.Property(e => e.password_sha1_base64).HasMaxLength(28).IsUnicode(false);
                });

                modelBuilder.Entity<DbStructs.dbClient>(entity => {
                    entity.HasOne(e => e.user)
                    .WithMany(e => e.client_profile)
                    .HasForeignKey(e => e.user_id)
                    .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.user_id).IsUnique();
                });

                modelBuilder.Entity<DbStructs.dbStaff>(entity => {
                    entity.HasOne(e => e.user)
                    .WithMany(e => e.staff_profile)
                    .HasForeignKey(e => e.user_id)
                    .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.user_id).IsUnique();

                    entity.HasOne(e => e.station)
                    .WithMany(e => e.staff)
                    .HasForeignKey(e => e.station_number)
                    .OnDelete(DeleteBehavior.Restrict);
                });

                modelBuilder.Entity<DbStructs.dbDirector>(entity => {
                    entity.HasOne(e => e.user)
                    .WithMany(e => e.director_profile)
                    .HasForeignKey(e => e.user_id)
                    .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.user_id).IsUnique();
                });

                modelBuilder.Entity<DbStructs.dbPhone>(entity => {
                    entity.HasOne(e => e.client)
                    .WithMany(e => e.phones)
                    .HasForeignKey(e => e.client_id)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(e => e.station)
                    .WithMany(e => e.phones)
                    .HasForeignKey(e => e.station_number)
                    .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(e => e.tariff)
                    .WithMany(e => e.phones)
                    .HasForeignKey(e => e.tariff_id)
                    .OnDelete(DeleteBehavior.Restrict);
                });

                modelBuilder.Entity<DbStructs.dbPay>(entity => {
                    entity.HasOne(e => e.phone)
                    .WithMany(e => e.pays)
                    .HasForeignKey(e => e.phone_number)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(e => e.tariff)
                    .WithMany()
                    .HasForeignKey(e => e.tariff_id)
                    .OnDelete(DeleteBehavior.SetNull);
                });

                modelBuilder.Entity<DbStructs.dbTicket>(entity => {
                    entity.HasOne(e => e.client)
                    .WithMany(e => e.tickets)
                    .HasForeignKey(e => e.client_id)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(e => e.phone)
                    .WithMany(e => e.tickets)
                    .HasForeignKey(e => e.phone_number)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(e => e.worker)
                    .WithMany(e => e.current_tickets)
                    .HasForeignKey(e => e.worker_id)
                    .OnDelete(DeleteBehavior.SetNull);

                    entity.HasOne(e => e.tariff)
                    .WithMany()
                    .HasForeignKey(e => e.tariff_id)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(e => e.target_time_slot)
                   .WithMany(e => e.tickets)
                   .HasForeignKey(e => e.target_time_slot_id)
                   .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(e => e.preferred_station)
                    .WithMany(e => e.staff_tickets)
                    .HasForeignKey(e => e.preferred_station_number)
                    .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<DbStructs.dbTicket_PhoneReg>(entity => {
                    entity.HasOne(e => e.ticket)
                    .WithMany(e => e.phonereg)
                    .HasForeignKey(e => e.ticket_id)
                    .OnDelete(DeleteBehavior.Cascade);
                    entity.HasIndex(e => e.ticket_id).IsUnique();
                });

                modelBuilder.Entity<DbStructs.dbTimeSlot_disabled>(entity => {
                    entity.HasOne(e => e.timeslot)
                    .WithMany(e => e.disables)
                    .HasForeignKey(e => e.timeslot_id)
                    .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<DbStructs.dbSession>(entity => {
                    entity.HasOne(e => e.user)
                    .WithMany()
                    .HasForeignKey(e => e.user_id)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.Property(e => e.token).HasMaxLength(56).IsUnicode(false);
                });
            }
        }
    }
}
