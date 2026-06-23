using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainModel
{
    [Table("public.addservice")]
    public partial class addservice
    {
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("Price")]
        public decimal Price { get; set; }

        public virtual ICollection<bookingaddservice> bookingaddservice { get; set; } = new List<bookingaddservice>();
    }
}
