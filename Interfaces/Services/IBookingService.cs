using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Services
{
    public interface IBookingService
    {
        List<BookingDTO> GetBookings();
        bool MakeBooking(BookingDTO bookingDTO);
        bool UpdateBooking(BookingDTO bookingDTO);
        void UpdateBookingStatus(int id, int statusId);
        void DeleteBooking(int id);
        List<StatusDTO> GetStatuses();
        List<AddServiceDTO> GetAddServices();
        List<BookingAddServiceDTO> GetBookingAddServices(int bookingId);
        void AddServiceToBooking(int bookingId, int addServiceId, int quantity);
    }
}
