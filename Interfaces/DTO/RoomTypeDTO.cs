using DomainModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DTO
{
    public class RoomTypeDTO
    {
        public int id { get; set; }
        public string name { get; set; }
        public int seats_count { get; set; }
        public int beds_count { get; set; }
        public decimal price { get; set; }
        public RoomTypeDTO() { }
        public RoomTypeDTO(room_type rt)
        {
            id = rt.id;
            name = rt.name;
            seats_count = rt.seats_count;
            beds_count = rt.beds_count;
            price = rt.price;
        }
    }
}
