using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.HotelDbContext
{
    public static class InitialData
    {
        public static IList<room_type> RoomTypeList => new List<room_type>
        {
            new room_type()
            {
                id = 1,
                name = "Одноместная",
                seats_count = 1,
                beds_count = 1,
                price = 1000.00m
            },
            new room_type()
            {
                id = 2,
                name = "Двуместная с двуспальной кроватью",
                seats_count = 2,
                beds_count = 1,
                price = 2000.00m
            },
            new room_type()
            {
                id = 3,
                name = "Двуместная с односпальными кроватями",
                seats_count = 2,
                beds_count = 2,
                price = 3500.00m
            }
        };
    }
}
