using DTO;
using System;
using System.Collections.Generic;

namespace Interfaces.Services
{
    public interface IReportService
    {
        List<ReportData> ReportRoomsByType(int typeId);
        List<BookingsByPeriod> ExecuteSP(DateTime startDate, DateTime endDate);
    }
}
