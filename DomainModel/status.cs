using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainModel
{
    [Table("public.status")]
    public partial class status
    {
        [Column("Id")]
        public int id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        public virtual ICollection<booking> booking { get; set; } = new List<booking>();
    }
}
