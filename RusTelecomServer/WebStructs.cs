using System;
using System.Collections.Generic;


namespace RusTelecomServer {
    public static class WebStructs {

        public class Intent {
            public string intent;
            public string token;
            public object obj;
        }

        public class RegisterClientData {
            public ulong passport;
            public string password_sha1_base64;
            public string name;
        }

        public class LoginData {
            public ulong passport;
            public string password_sha1_base64;
        }

        public class ViewClientSelfProfile {
            public class Ticket {
                public enum TicketType {
                    NEW_PHONE, CLOSE_PHONE, TARIFF_CHANGE, PAY_PHONES
                }
                public uint id;
                public TicketType kind;
                public DateTime time_start, time_end;
            }

            public class Phone {
                public ulong number;
                public string setup_address;
                public string tariff_name;
            }

            public string name;
            public ulong passport;
            public DateTime register_time;
            public IEnumerable<Ticket> tickets;
            public IEnumerable<Phone> phones;
        }

        public class ViewClientProfile_Pays {
            public DateTime paytime;
            public decimal amount;
            public ushort? tariff_id;
            public string tariff_name;
        }

        public class ViewTimeSlot {
            public ushort time_slot_id;
            public DateTime slot_start;
            public DateTime slot_end;
            public DayOfWeek day_of_week;
            public IEnumerable<DateTime> disables;
        }

        public class Station {
            public ushort number;
            public string address;
        }

        public class ViewTariffDetails {
            public ushort id;
            public string name;
            public decimal amount;
            public DateTime pay_period;
            public string description;
        }

        public class ViewSelfTicketDetails {
            public class RegPhone {
                public ulong number;
                public string setup_address;
            }

            public class ChTariffData {
                public ulong number;
                public ushort tariff_id;
            }

            public enum TicketType {
                NEW_PHONE, CLOSE_PHONE, TARIFF_CHANGE, PAY_PHONES
            }
            public uint id;
            public uint target_time_slot_id;
            public TicketType kind;
            public DateTime time_start, time_end; //DateTime (both)
            public string worker_name; //if NULL - not in work
            public string station_address;
            public object more_info; //RegPhone if NEW_PHONE, ulong if CLOSE_PHONE, TARIFF_CHANGE if ChTariffData, null if PAY_PHONES
        }

        public class ViewSelfPhoneDetails {
            public ulong number;
            public string setup_address;
            public DateTime setup_time;
            public ushort tariff_id;
            public string tariff_name;
            public ushort station_number;
            public string station_address;
        }

        public class ViewAvailRoles {
            public bool client;
            public bool staff;
            public bool director;
        }

        public class CreateTicket_PhoneAddData {
            public ushort station_number;
            public ulong number;
            public string setup_address;
            public ushort tariff_id;
            public ushort time_slot_id;
            public DateTime target_date;
        }

        public class CreateTicket_PhoneRemoveData {
            public ushort station_number;
            public ulong number;
            public ushort time_slot_id;
            public DateTime target_date;
        }

        public class CreateTicket_ChangeTariffData {
            public ushort station_number;
            public ulong number;
            public ushort tariff_id;
            public ushort time_slot_id;
            public DateTime target_date;
        }

        public class CreateTicket_PayData {
            public ushort station_number;
            public ushort time_slot_id;
            public DateTime target_date;
        }


        public class ViewStaffsTicket {
            public class RegPhone {
                public ulong number;
                public string setup_address;
            }

            public class ChTariffData {
                public ulong number;
                public ushort tariff_id;
            }

            public enum TicketType {
                NEW_PHONE, CLOSE_PHONE, TARIFF_CHANGE, PAY_PHONES
            }
            public uint id;
            public uint target_time_slot_id;
            public TicketType kind;
            public DateTime time_start, time_end; //DateTime (both)
            public uint client_id;
            public object more_info; //RegPhone if NEW_PHONE, ulong if CLOSE_PHONE, TARIFF_CHANGE if ChTariffData, null if PAY_PHONES
        }

        public class ViewClientProfile {
            public class Phone {
                public ulong number;
                public string setup_address;
                public DateTime setup_time;
                public ushort tariff_id;
            }

            public string name;
            public ulong passport;
            public DateTime register_time;
            public IEnumerable<Phone> phones;
        }

        public class ViewDebtPhone {
            public ulong number;
            public ushort tariff_id;
            public DateTime last_payed;
            public DateTime tariff_pay_period;
        }


        public class RegisterStaffData {
            public ulong passport;
            public string password_sha1_base64;
            public string name;
            public ushort station_number;
        }

        public class ViewStaffData {
            public uint id;
            public ulong passport;
            public string name;
            public ushort station_number;
            public IEnumerable<uint> inwork_tickets;
        }

        public class CreateTariff {
            public string name;
            public decimal amount;
            public DateTime pay_period;
            public string description;
        }

        public class ViewTariffsExtraDetails {
            public ushort id;
            public string name;
            public decimal amount;
            public DateTime pay_period;
            public string description;
            public uint phones_count;
            public uint clients_count;
        }

    }
}
