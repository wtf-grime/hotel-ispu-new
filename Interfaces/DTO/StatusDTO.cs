using DomainModel;

namespace DTO
{
    public class StatusDTO
    {
        public int id { get; set; }
        public string Name { get; set; }

        public StatusDTO() { }

        public StatusDTO(status status)
        {
            id = status.id;
            Name = status.Name;
        }
    }
}
