using DomainModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.HotelDbContext
{
    public class MongoDb
    {
        string connectionString;
        MongoClient client;
        IMongoDatabase database;
        public IMongoCollection<booking> BookingCollection
        {
            get
            {
                return database.GetCollection<booking>("booking");
            }
        }
        public IMongoCollection<bookingaddservice> BookingAddServiceCollection
        {
            get
            {
                return database.GetCollection<bookingaddservice>("bookingaddservice");
            }
        }
        public IMongoCollection<addservice> AddServiceCollection
        {
            get
            {
                return database.GetCollection<addservice>("addservice");
            }
        }
        public IMongoCollection<status> StatusCollection
        {
            get
            {
                return database.GetCollection<status>("status");
            }
        }
        public IMongoCollection<room> RoomCollection
        {
            get
            {
                return database.GetCollection<room>("room");
            }
        }
        public IMongoCollection<room_type> RoomTypeCollection
        {
            get
            {
                return database.GetCollection<room_type>("room_type");
            }
        }
        public MongoDb(string connectionString)
        {
            this.connectionString = connectionString;
            var connection = new MongoUrlBuilder(connectionString);
            client = new MongoClient(connectionString);
            database = client.GetDatabase(connection.DatabaseName);
            if (RoomTypeCollection.CountDocuments(FilterDefinition<room_type>.Empty) == 0) Seed();
        }
        private void Seed()
        {
            RoomTypeCollection.InsertMany(InitialData.RoomTypeList);
        }
    }
}
