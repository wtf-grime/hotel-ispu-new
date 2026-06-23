using System.ComponentModel.DataAnnotations.Schema;

namespace DomainModel
{
    [Table("public.bookingaddservice")]
    public partial class bookingaddservice
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("BookingId")]
        public int BookingId { get; set; }

        [Column("AddServiceId")]
        public int AddServiceId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; }

        public virtual booking booking { get; set; }

        public virtual addservice addservice { get; set; }
    }
}
