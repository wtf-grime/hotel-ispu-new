using DomainModel;
using DTO;
using Interfaces.Repository;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace BLL.Services
{
    public class BookingService : IBookingService
    {
        private IDbRepos db;
        public BookingService(IDbRepos db) {
            this.db = db;
        }
        public List<BookingDTO> GetBookings()
        {
            List<BookingDTO> bookings = db.Bookings.GetList().Select(i => new BookingDTO(i)).ToList();
            foreach (var b in bookings)
            {
                b.room_name = db.Rooms.GetItem(b.room_id).name;
                room r = db.Rooms.GetItem(b.room_id);
                room_type rt = db.RoomTypes.GetItem(r.room_type_id);
                if (b.price == 0)
                {
                    b.price = (b.check_out_date - b.check_in_date).Days * rt.price;
                }
                try
                {
                    b.status_name = db.Statuses.GetItem(b.status_id)?.Name ?? "Не указан";
                }
                catch
                {
                    b.status_name = "Не указан";
                }
                try
                {
                    b.services = GetBookingAddServices(b.id);
                    b.add_services_title = b.services.Count == 0 ? "Добавить" : $"Услуг: {b.services.Count}";
                }
                catch
                {
                    b.services = new List<BookingAddServiceDTO>();
                    b.add_services_title = "Добавить";
                }
            }
            return bookings;
        }
        public bool MakeBooking(BookingDTO bookingDTO)

        {
            if (bookingDTO.check_in_date >= bookingDTO.check_out_date)
            {
                throw new ArgumentException("Дата заезда должна быть раньше даты выезда!");
            }
            foreach (var rId in bookingDTO.bookingRoomsIds)
            {
                room r = db.Rooms.GetItem(rId);
                if (r == null) throw new ArgumentNullException("Номер не найден!");
                bool hasOverlap = false;
                List<booking> bList = db.Bookings.GetList();
                foreach (var i in bList)
                {
                    if (i.room_id != rId) continue;
                    if (i.check_in_date <= bookingDTO.check_in_date && bookingDTO.check_out_date <= i.check_out_date) hasOverlap = true;
                    if (bookingDTO.check_in_date <= i.check_in_date && i.check_out_date <= bookingDTO.check_out_date) hasOverlap = true;
                    if (bookingDTO.check_in_date < i.check_out_date && i.check_out_date < bookingDTO.check_out_date) hasOverlap = true;
                    if (i.check_in_date < bookingDTO.check_out_date && bookingDTO.check_out_date < i.check_out_date) hasOverlap = true;
                }
                if (hasOverlap)
                {
                    throw new ArgumentException($"Номер {r.name} уже забронирован на указанные даты!");
                }
                booking b = new booking
                {
                    booking_date = DateTime.UtcNow.AddHours(3),
                    check_in_date = bookingDTO.check_in_date.ToUniversalTime().AddHours(3),
                    check_out_date = bookingDTO.check_out_date.ToUniversalTime().AddHours(3),
                    room_id = rId,
                    guest_name = bookingDTO.customer,
                    guest_number = bookingDTO.phoneNumber,
                    total_price = bookingDTO.price == 0
                        ? (bookingDTO.check_out_date - bookingDTO.check_in_date).Days * db.RoomTypes.GetItem(r.room_type_id).price
                        : bookingDTO.price,
                    status_id = bookingDTO.status_id == 0 ? 1 : bookingDTO.status_id
                };
                db.Bookings.Create(b);
            }
            db.Save();
            return true;
        }
        public BookingDTO GetBooking(int id)
        {
            return new BookingDTO(db.Bookings.GetItem(id));
        }
        public bool UpdateBooking(BookingDTO bookingDTO)
        {
            if (bookingDTO.check_in_date >= bookingDTO.check_out_date)
            {
                throw new Exception("Дата заезда должна быть раньше даты выезда!");
            }
            booking originalBooking = db.Bookings.GetItem(bookingDTO.id);
            if (originalBooking == null) throw new Exception("Бронь не найдена!");
            if (bookingDTO.bookingRoomsIds == null || bookingDTO.bookingRoomsIds.Count == 0)
            {
                bookingDTO.bookingRoomsIds = new List<int> { originalBooking.room_id };
            }
            foreach (var rId in bookingDTO.bookingRoomsIds)
            {
                room r = db.Rooms.GetItem(rId);
                if (r == null) throw new Exception("Номер не найден!");
                bool hasOverlap = false;
                bool roomOrDatesChanged = originalBooking.room_id != rId
                    || originalBooking.check_in_date.Date != bookingDTO.check_in_date.Date
                    || originalBooking.check_out_date.Date != bookingDTO.check_out_date.Date;

                if (roomOrDatesChanged)
                {
                    List<booking> bList = db.Bookings.GetList();
                    foreach (var i in bList)
                    {
                        if (i.id == bookingDTO.id) continue;
                        if (i.room_id != rId) continue;
                        if (i.check_in_date <= bookingDTO.check_in_date && bookingDTO.check_out_date <= i.check_out_date) hasOverlap = true;
                        if (bookingDTO.check_in_date <= i.check_in_date && i.check_out_date <= bookingDTO.check_out_date) hasOverlap = true;
                        if (bookingDTO.check_in_date < i.check_out_date && i.check_out_date < bookingDTO.check_out_date) hasOverlap = true;
                        if (i.check_in_date < bookingDTO.check_out_date && bookingDTO.check_out_date < i.check_out_date) hasOverlap = true;
                    }
                }
                if (hasOverlap)
                {
                    throw new Exception($"Номер {r.name} уже забронирован на указанные даты!");
                }
                booking b = new booking
                {
                    id = bookingDTO.id,
                    booking_date = bookingDTO.booking_date == default ? DateTime.UtcNow.AddHours(3) : bookingDTO.booking_date,
                    check_in_date = bookingDTO.check_in_date.ToUniversalTime().AddHours(3),
                    check_out_date = bookingDTO.check_out_date.ToUniversalTime().AddHours(3),
                    room_id = rId,
                    guest_name = bookingDTO.customer,
                    guest_number = bookingDTO.phoneNumber,
                    total_price = bookingDTO.price == 0
                        ? (bookingDTO.check_out_date - bookingDTO.check_in_date).Days * db.RoomTypes.GetItem(r.room_type_id).price
                        : bookingDTO.price,
                    status_id = bookingDTO.status_id == 0 ? 1 : bookingDTO.status_id
                };
                db.Bookings.Update(b);
            }
            db.Save();
            return true;
        }
        public void UpdateBookingStatus(int id, int statusId)
        {
            booking b = db.Bookings.GetItem(id);
            if (b == null) throw new Exception("Бронь не найдена!");
            b.status_id = statusId;
            db.Bookings.Update(b);
            db.Save();
        }
        public void DeleteBooking(int id)
        {
            booking b = db.Bookings.GetItem(id);
            if (b != null)
            {
                db.Bookings.Delete(id);
                db.Save();
            }
        }

        public List<StatusDTO> GetStatuses()
        {
            return db.Statuses.GetList().Select(i => new StatusDTO(i)).ToList();
        }

        public List<AddServiceDTO> GetAddServices()
        {
            return db.AddServices.GetList().Select(i => new AddServiceDTO(i)).ToList();
        }

        public List<BookingAddServiceDTO> GetBookingAddServices(int bookingId)
        {
            return db.BookingAddServices.GetList()
                .Where(i => i.BookingId == bookingId)
                .Select(i => new BookingAddServiceDTO(i))
                .ToList();
        }

        public void AddServiceToBooking(int bookingId, int addServiceId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше нуля!");
            booking b = db.Bookings.GetItem(bookingId);
            if (b == null) throw new ArgumentException("Бронь не найдена!");
            addservice service = db.AddServices.GetItem(addServiceId);
            if (service == null) throw new ArgumentException("Услуга не найдена!");

            bookingaddservice existing = db.BookingAddServices.GetList()
                .FirstOrDefault(i => i.BookingId == bookingId && i.AddServiceId == addServiceId);

            if (existing != null)
            {
                existing.Quantity += quantity;
                db.BookingAddServices.Update(existing);
            }
            else
            {
                db.BookingAddServices.Create(new bookingaddservice
                {
                    BookingId = bookingId,
                    AddServiceId = addServiceId,
                    Quantity = quantity
                });
            }

            db.Save();
        }
    }
}
