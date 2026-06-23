using DomainModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class BookingDTO
    {
        public int id { get; set; }
        [DisplayName("Дата брони")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime booking_date { get; set; }
        [DisplayName("Дата заезда")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime check_in_date { get; set; }
        [DisplayName("Дата выезда")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", ApplyFormatInEditMode = true)]
        public DateTime check_out_date { get; set; }
        [DisplayName("Название номера")]
        public string room_name { get; set; }
        public int room_id { get; set; }
        [DisplayName("Клиент")]
        public string customer { get; set; }
        [DisplayName("Номер клиента")]
        public string phoneNumber { get; set; }
        public List<int> bookingRoomsIds { get; set; }
        [DisplayName("Стоимость брони")]
        public decimal price { get; set; }
        public int status_id { get; set; }
        [DisplayName("Статус")]
        public string status_name { get; set; }
        [DisplayName("Добавить услугу")]
        public string add_services_title { get; set; }
        public List<BookingAddServiceDTO> services { get; set; } = new List<BookingAddServiceDTO>();
        public BookingDTO() { }
        public BookingDTO(booking b)
        {
            id = b.id;
            booking_date = b.booking_date;
            check_in_date = b.check_in_date;
            check_out_date = b.check_out_date;
            room_id = b.room_id;
            customer = b.guest_name;
            phoneNumber = b.guest_number;
            price = b.total_price;
            status_id = b.status_id;
            status_name = b.status?.Name;
            services = b.bookingaddservice?.Select(i => new BookingAddServiceDTO(i)).ToList() ?? new List<BookingAddServiceDTO>();
            add_services_title = services.Count == 0 ? "Добавить" : $"Услуг: {services.Count}";
        }
    }
}
