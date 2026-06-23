using DTO;
using System;
using System.Collections.Generic;

namespace Interfaces.Repository
{
    public interface IReportsRepository
    {
        List<BookingsByPeriod> ExecuteSP(DateTime startDate, DateTime endDate);
        List<ReportData> RoomsByType(int typeId);
    }
}
