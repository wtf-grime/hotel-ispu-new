using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Services
{
    public interface IRoomService
    {
        List<RoomDTO> GetRooms();
        List<RoomTypeDTO> GetRoomTypes();
        decimal GetRoomPrice(int id);
        void CreateRoom(RoomDTO r);
        void UpdateRoom(RoomDTO r);
        void DeleteRoom(int id);
    }
}
