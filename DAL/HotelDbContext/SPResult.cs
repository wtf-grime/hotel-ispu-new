using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.HotelDbContext
{
    [Keyless]
    public class SPResult
    {
        public int booking_id { get; set; }
        public DateTime booking_date { get; set; }
        public DateTime check_in_date { get; set; }
        public DateTime check_out_date { get; set; }
        public int room_id { get; set; }
    }
}
