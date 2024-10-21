using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RusTelecomServer {
    public static class DbStructs {

        [Table("sessions")]
        public class dbSession {
            [Key]
            public string token { get; set; }

            [Required]
            public DateTime valid_untill { get; set; }

            [Required]
            public uint user_id { get; set; }
            public virtual dbUser user { get; set; }
        }

        [Table("users")]
        public class dbUser {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public uint id { get; set; }

            [Required]
            public string name { get; set; }

            [Required]
            public ulong passport { get; set; } //login

            [Required]
            public string password_sha1_base64 { get; set; }

            public virtual ICollection<dbClient> client_profile { get; set; }

            public virtual ICollection<dbStaff> staff_profile { get; set; }

            public virtual ICollection<dbDirector> director_profile { get; set; }
        }

        [Table("directors")]
        public class dbDirector {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public ushort id { get; set; }

            [Required]
            public uint user_id { get; set; }
            public virtual dbUser user { get; set; }
        }

        [Table("staff")]
        public class dbStaff {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public ushort id { get; set; }

            public virtual ICollection<dbTicket> current_tickets { get; set; }

            [Required]
            public ushort station_number { get; set; }
            public virtual dbStation station { get; set; }

            [Required]
            public uint user_id { get; set; }
            public virtual dbUser user { get; set; }
        }

        [Table("clients")]
        public class dbClient {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public uint id { get; set; }

            [Required]
            public uint user_id { get; set; }
            public virtual dbUser user { get; set; }

            [Required]
            public DateTime register_time { get; set; }

            public virtual ICollection<dbPhone> phones { get; set; }

            public virtual ICollection<dbTicket> tickets { get; set; }
        }

        [Table("phones")]
        public class dbPhone {
            [Key]
            public ulong number { get; set; } //Number with station Id

            [Required]
            public string setup_address { get; set; }

            [Required]
            public DateTime setup_time { get; set; }

            [Required]
            public uint client_id { get; set; }
            public virtual dbClient client { get; set; }

            [Required]
            public ushort station_number { get; set; }
            public virtual dbStation station { get; set; }

            [Required]
            public ushort tariff_id { get; set; }
            public virtual dbTariff tariff { get; set; }

            public virtual ICollection<dbPay> pays { get; set; }

            public virtual ICollection<dbTicket> tickets { get; set; }
        }

        [Table("stations")]
        public class dbStation {
            [Key]
            public ushort number { get; set; }

            [Required]
            public string address { get; set; }

            [Required]
            public DateTime create_time { get; set; }

            public virtual ICollection<dbPhone> phones { get; set; }

            public virtual ICollection<dbStaff> staff { get; set; }

            public virtual ICollection<dbTicket> staff_tickets { get; set; }
        }

        [Table("tickets_phonereg")]
        public class dbTicket_PhoneReg {
            [Key]
            public ulong number { get; set; }

            [Required]
            public string setup_address { get; set; }

            [Required]
            public uint ticket_id { get; set; }
            public virtual dbTicket ticket { get; set; }
        }

        [Table("tickets")]
        public class dbTicket {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public uint id { get; set; }

            [Required]
            public ushort target_time_slot_id { get; set; }
            public virtual dbTimeSlot target_time_slot { get; set; }

            [Required]
            public DateTime target_date { get; set; } //Slot target date

            [Required]
            public uint client_id { get; set; }
            public virtual dbClient client { get; set; }

            [Required]
            public ushort preferred_station_number { get; set; }
            public virtual dbStation preferred_station { get; set; }

            public ushort? worker_id { get; set; }
            public virtual dbStaff worker { get; set; }

            /*
             * PAY_PHONES - if phone_number == NULL && tariff_id == NULL
             * NEW_PHONE - if phone_number == NULL && tariff_id != NULL
             * CLOSE_PHONE - if phone_number != NULL && tariff_id == NULL
             * TARIFF_CHANGE - if phone_numbers != NULL && tariff_id != NULL
             */
            public ushort? tariff_id { get; set; }
            public virtual dbTariff tariff { get; set; }

            public ulong? phone_number { get; set; }
            public virtual dbPhone phone { get; set; }

            public virtual ICollection<dbTicket_PhoneReg> phonereg { get; set; }
        }

        [Table("pays")]
        public class dbPay {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public uint id { get; set; }

            [Required]
            public DateTime paytime { get; set; }

            [Required]
            public decimal amount { get; set; }

            [Required]
            public ulong phone_number { get; set; }
            public virtual dbPhone phone { get; set; }

            public ushort? tariff_id { get; set; }
            public virtual dbTariff tariff { get; set; }
        }

        [Table("tariff")]
        public class dbTariff {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public ushort id { get; set; }

            [Required]
            public string name { get; set; }

            [Required]
            public decimal amount { get; set; }

            [Required]
            public DateTime pay_period { get; set; }

            [Required]
            public string description { get; set; }

            public virtual ICollection<dbPhone> phones { get; set; }
        }

        [Table("timeslots")]
        public class dbTimeSlot {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public ushort id { get; set; }

            [Required]
            public DateTime slot_start { get; set; }

            [Required]
            public DateTime slot_end { get; set; }

            [Required]
            public DayOfWeek day_of_week { get; set; }

            public virtual ICollection<dbTimeSlot_disabled> disables { get; set; }

            public virtual ICollection<dbTicket> tickets { get; set; }
        }

        [Table("timeslots_disabled")]
        public class dbTimeSlot_disabled {
            [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public ushort id { get; set; }

            [Required]
            public DateTime date { get; set; }

            [Required]
            public ushort timeslot_id { get; set; }
            public virtual dbTimeSlot timeslot { get; set; }
        }
    }
}
