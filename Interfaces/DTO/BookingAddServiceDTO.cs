using DomainModel;
using System.ComponentModel;

namespace DTO
{
    public class BookingAddServiceDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int AddServiceId { get; set; }

        [DisplayName("Услуга")]
        public string ServiceName { get; set; }

        [DisplayName("Количество")]
        public int Quantity { get; set; }

        [DisplayName("Цена")]
        public decimal Price { get; set; }

        [DisplayName("Сумма")]
        public decimal TotalPrice => Price * Quantity;

        public BookingAddServiceDTO() { }

        public BookingAddServiceDTO(bookingaddservice service)
        {
            Id = service.Id;
            BookingId = service.BookingId;
            AddServiceId = service.AddServiceId;
            Quantity = service.Quantity;
            ServiceName = service.addservice?.Name;
            Price = service.addservice?.Price ?? 0;
        }
    }
}
