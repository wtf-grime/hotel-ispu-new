using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;
using BLL.Services;
using DAL.HotelDbContext;
using DTO;
using Interfaces.Repository;
using Interfaces.Services;
using ispu_hotel_new.Services;
using ispu_hotel_new.ViewModels;
using Microsoft.EntityFrameworkCore;
using RepositoryPgs;

namespace ispu_hotel_new;

public partial class MainWindow : Window
{
    private const string DefaultConnectionString = "Host=localhost;Port=5432;Database=hotel;Username=postgres;Password=P@ssw0rd";

    public MainWindow()
    {
        InitializeComponent();
        DataContext = CreateViewModel();
    }

    private static MainViewModel CreateViewModel()
    {
        string connectionString = GetConnectionString();
        DbContextOptions<HotelDb> options = new DbContextOptionsBuilder<HotelDb>()
            .UseNpgsql(connectionString)
            .UseCamelCaseNamingConvention()
            .Options;

        HotelDb context = new(options);
        IDbRepos repos = new DbRepos(context);
        IBookingService bookingService = new BookingService(repos);
        IRoomService roomService = new RoomService(repos);
        IReportService reportService = new ReportService(repos);

        return new MainViewModel(bookingService, roomService, reportService, new MessageService());
    }

    private static string GetConnectionString()
    {
        try
        {
            string? configFile = Directory
                .EnumerateFiles(AppContext.BaseDirectory, "*.config")
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(configFile) && File.Exists(configFile))
            {
                XDocument config = XDocument.Load(configFile);
                string? value = config.Root?
                    .Element("connectionStrings")?
                    .Elements("add")
                    .FirstOrDefault(element => (string?)element.Attribute("name") == "hotelDb")?
                    .Attribute("connectionString")?
                    .Value;

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }
        catch
        {
            return DefaultConnectionString;
        }

        return DefaultConnectionString;
    }

    private void BookingStatus_DropDownClosed(object sender, EventArgs e)
    {
        if (DataContext is MainViewModel viewModel && sender is ComboBox { DataContext: BookingDTO booking })
        {
            viewModel.UpdateBookingStatus(booking);
        }
    }

    private void RoomType_DropDownClosed(object sender, EventArgs e)
    {
        if (DataContext is MainViewModel viewModel && sender is ComboBox { DataContext: RoomDTO room })
        {
            viewModel.UpdateRoomType(room);
        }
    }
}
