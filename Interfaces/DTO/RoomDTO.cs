using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class RoomDTO
    {
        public int id { get; set; }
        public string name { get; set; }
        public int room_type_id { get; set; }
        public decimal price { get; set; }
        public RoomDTO() { }
        public RoomDTO(room r)
        {
            id = r.id;
            name = r.name;
            room_type_id = r.room_type_id;
            price = r.price ?? 2500m;
        }
    }
}
