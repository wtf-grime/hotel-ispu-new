using DTO;
using Interfaces.Repository;
using Interfaces.Services;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class ReportService : IReportService
    {
        private IDbRepos db;
        public ReportService(IDbRepos repos)
        {
            db = repos;
        }
        public List<ReportData> ReportRoomsByType(int typeId)
        {
            return db.Reports.RoomsByType(typeId);
        }
        public List<BookingsByPeriod> ExecuteSP(DateTime startDate, DateTime endDate)
        {
            return db.Reports.ExecuteSP(startDate, endDate);
        }
    }
}
