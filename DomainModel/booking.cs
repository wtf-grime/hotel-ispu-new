namespace DomainModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("public.booking")]
    public partial class booking
    {
        public int id { get; set; }

        [Column(TypeName = "date")]
        public DateTime booking_date { get; set; }

        [Column(TypeName = "date")]
        public DateTime check_in_date { get; set; }

        [Column(TypeName = "date")]
        public DateTime check_out_date { get; set; }

        public int room_id { get; set; }

        public string guest_name { get; set; }

        public string guest_number { get; set; }

        public decimal total_price { get; set; }

        public int status_id { get; set; }

        public virtual room room { get; set; }

        public virtual status status { get; set; }

        public virtual ICollection<bookingaddservice> bookingaddservice { get; set; } = new List<bookingaddservice>();
    }
}
