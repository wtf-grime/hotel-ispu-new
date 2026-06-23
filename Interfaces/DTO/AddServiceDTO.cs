using DomainModel;
using System.ComponentModel;

namespace DTO
{
    public class AddServiceDTO
    {
        public int Id { get; set; }

        [DisplayName("Услуга")]
        public string Name { get; set; }

        [DisplayName("Цена")]
        public decimal Price { get; set; }

        public AddServiceDTO() { }

        public AddServiceDTO(addservice service)
        {
            Id = service.Id;
            Name = service.Name;
            Price = service.Price;
        }
    }
}
