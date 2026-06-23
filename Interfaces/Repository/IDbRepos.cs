using DomainModel;

namespace Interfaces.Repository
{
    public interface IDbRepos
    {
        IRepository<booking> Bookings { get; }
        IRepository<bookingaddservice> BookingAddServices { get; }
        IRepository<addservice> AddServices { get; }
        IRepository<room> Rooms { get; }
        IRepository<room_type> RoomTypes { get; }
        IRepository<status> Statuses { get; }
        IReportsRepository Reports { get; }
        int Save();
    }
}
