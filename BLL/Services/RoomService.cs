using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces.Repository;
using DTO;
using DomainModel;
using Interfaces.Services;

namespace BLL.Services
{
    public class RoomService : IRoomService
    {
        private IDbRepos db;
        public RoomService(IDbRepos db)
        {
            this.db = db;
        }
        public List<RoomDTO> GetRooms()
        {
            List<RoomDTO> roomList = db.Rooms.GetList().Select(i => new RoomDTO(i)).ToList();
            foreach (var room in roomList)
            {
                if (room.price == 0)
                {
                    room.price = GetRoomPrice(room.room_type_id);
                }
            }
            return roomList;
        }
        public List<RoomTypeDTO> GetRoomTypes()
        {
            return db.RoomTypes.GetList().Select(i => new RoomTypeDTO(i)).ToList();
        }
        public decimal GetRoomPrice(int id)
        {
            return db.RoomTypes.GetItem(id).price;
        }
        public void CreateRoom(RoomDTO r)
        {
            db.Rooms.Create(new room()
            {
                name = r.name,
                room_type_id = r.room_type_id,
                price = r.price == 0 ? 2500m : r.price,
            });
            db.Save();
        }
        public void UpdateRoom(RoomDTO r)
        {
            room room = db.Rooms.GetItem(r.id);
            room.name = r.name;
            room.room_type_id = r.room_type_id;
            room.price = r.price == 0 ? 2500m : r.price;
            db.Rooms.Update(room);
            db.Save();
        }
        public void DeleteRoom(int id)
        {
            room r = db.Rooms.GetItem(id);
            if (r != null)
            {
                db.Rooms.Delete(id);
                db.Save();
            }
        }
    }
}
