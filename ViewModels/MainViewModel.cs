using System.Collections.ObjectModel;
using System.Windows;
using DTO;
using Interfaces.Services;
using ispu_hotel_new.Services;
using ispu_hotel_new.Views;
using Microsoft.Win32;

namespace ispu_hotel_new.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IBookingService bookingService;
    private readonly IRoomService roomService;
    private readonly IReportService reportService;
    private readonly IMessageService messageService;

    private RoomDTO? selectedRoom;
    private BookingDTO? selectedBooking;
    private RoomTypeDTO? selectedReportRoomType;
    private DateTime reportStartDate = new(2025, 12, 3);
    private DateTime reportEndDate = new(2025, 12, 9);

    public MainViewModel(
        IBookingService bookingService,
        IRoomService roomService,
        IReportService reportService,
        IMessageService messageService)
    {
        this.bookingService = bookingService;
        this.roomService = roomService;
        this.reportService = reportService;
        this.messageService = messageService;

        AddRoomCommand = new RelayCommand(_ => AddRoom());
        UpdateRoomCommand = new RelayCommand(_ => UpdateRoom(), _ => SelectedRoom != null);
        DeleteRoomCommand = new RelayCommand(_ => DeleteRoom(), _ => SelectedRoom != null);
        AddBookingCommand = new RelayCommand(_ => AddBooking());
        UpdateBookingCommand = new RelayCommand(_ => UpdateBooking(), _ => SelectedBooking != null);
        DeleteBookingCommand = new RelayCommand(_ => DeleteBooking(), _ => SelectedBooking != null);
        AddServiceCommand = new RelayCommand(AddService, item => item is BookingDTO);
        LoadPriceReportCommand = new RelayCommand(_ => LoadPriceReport(), _ => SelectedReportRoomType != null);
        LoadBookingsReportCommand = new RelayCommand(_ => LoadBookingsReport());
        ExportBookingsReportCommand = new RelayCommand(_ => ExportBookingsReport(), _ => BookingsReport.Count > 0);

        LoadData();
    }

    public ObservableCollection<RoomDTO> Rooms { get; } = [];
    public ObservableCollection<BookingDTO> Bookings { get; } = [];
    public ObservableCollection<RoomTypeDTO> RoomTypes { get; } = [];
    public ObservableCollection<StatusDTO> Statuses { get; } = [];
    public ObservableCollection<AddServiceDTO> AddServices { get; } = [];
    public ObservableCollection<ReportData> PriceReport { get; } = [];
    public ObservableCollection<BookingsByPeriod> BookingsReport { get; } = [];

    public RelayCommand AddRoomCommand { get; }
    public RelayCommand UpdateRoomCommand { get; }
    public RelayCommand DeleteRoomCommand { get; }
    public RelayCommand AddBookingCommand { get; }
    public RelayCommand UpdateBookingCommand { get; }
    public RelayCommand DeleteBookingCommand { get; }
    public RelayCommand AddServiceCommand { get; }
    public RelayCommand LoadPriceReportCommand { get; }
    public RelayCommand LoadBookingsReportCommand { get; }
    public RelayCommand ExportBookingsReportCommand { get; }

    public RoomDTO? SelectedRoom
    {
        get => selectedRoom;
        set
        {
            if (SetProperty(ref selectedRoom, value))
            {
                UpdateRoomCommand.RaiseCanExecuteChanged();
                DeleteRoomCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public BookingDTO? SelectedBooking
    {
        get => selectedBooking;
        set
        {
            if (SetProperty(ref selectedBooking, value))
            {
                UpdateBookingCommand.RaiseCanExecuteChanged();
                DeleteBookingCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RoomTypeDTO? SelectedReportRoomType
    {
        get => selectedReportRoomType;
        set
        {
            if (SetProperty(ref selectedReportRoomType, value))
            {
                LoadPriceReportCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DateTime ReportStartDate
    {
        get => reportStartDate;
        set => SetProperty(ref reportStartDate, value);
    }

    public DateTime ReportEndDate
    {
        get => reportEndDate;
        set => SetProperty(ref reportEndDate, value);
    }

    public void UpdateBookingStatus(BookingDTO? booking)
    {
        if (booking == null)
        {
            return;
        }

        TryRun(() =>
        {
            bookingService.UpdateBookingStatus(booking.id, booking.status_id);
            RefreshBookings();
        });
    }

    public void UpdateRoomType(RoomDTO? room)
    {
        if (room == null)
        {
            return;
        }

        TryRun(() =>
        {
            roomService.UpdateRoom(room);
            RefreshRooms();
        });
    }

    private void LoadData()
    {
        TryRun(() =>
        {
            RefreshRooms();
            Replace(RoomTypes, roomService.GetRoomTypes());
            SelectedReportRoomType = RoomTypes.FirstOrDefault();
            RefreshBookings();
            Replace(Statuses, bookingService.GetStatuses());

            try
            {
                Replace(AddServices, bookingService.GetAddServices());
            }
            catch
            {
                AddServices.Clear();
            }
        });
    }

    private void AddRoom()
    {
        RoomEditDialog dialog = new(RoomTypes) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            roomService.CreateRoom(dialog.Room);
            RefreshRooms();
            messageService.ShowInfo("Новый объект добавлен");
        });
    }

    private void UpdateRoom()
    {
        if (SelectedRoom == null)
        {
            messageService.ShowInfo("Ни один объект не выбран!");
            return;
        }

        RoomEditDialog dialog = new(RoomTypes, SelectedRoom) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            roomService.UpdateRoom(dialog.Room);
            RefreshRooms();
            messageService.ShowInfo("Объект обновлен");
        });
    }

    private void DeleteRoom()
    {
        if (SelectedRoom == null)
        {
            messageService.ShowInfo("Ни один объект не выбран!");
            return;
        }

        if (!messageService.Confirm("Удалить выбранный номер?"))
        {
            return;
        }

        TryRun(() =>
        {
            roomService.DeleteRoom(SelectedRoom.id);
            RefreshRooms();
        });
    }

    private void AddBooking()
    {
        BookingEditDialog dialog = new(Rooms, Statuses) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            bookingService.MakeBooking(dialog.Booking);
            RefreshBookings();
            messageService.ShowInfo("Бронь успешно создана!");
        });
    }

    private void UpdateBooking()
    {
        if (SelectedBooking == null)
        {
            messageService.ShowInfo("Ни один объект не выбран!");
            return;
        }

        BookingEditDialog dialog = new(Rooms, Statuses, SelectedBooking) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            bookingService.UpdateBooking(dialog.Booking);
            RefreshBookings();
            messageService.ShowInfo("Объект обновлен");
        });
    }

    private void DeleteBooking()
    {
        if (SelectedBooking == null)
        {
            messageService.ShowInfo("Ни один объект не выбран!");
            return;
        }

        if (!messageService.Confirm("Удалить выбранную бронь?"))
        {
            return;
        }

        TryRun(() =>
        {
            bookingService.DeleteBooking(SelectedBooking.id);
            RefreshBookings();
        });
    }

    private void AddService(object? parameter)
    {
        if (parameter is not BookingDTO booking)
        {
            return;
        }

        if (AddServices.Count == 0)
        {
            messageService.ShowInfo("Справочник услуг пуст или недоступен.");
            return;
        }

        List<BookingAddServiceDTO> bookingServices = [];
        TryRun(() => bookingServices = bookingService.GetBookingAddServices(booking.id), false);

        AddBookingServiceDialog dialog = new(AddServices, bookingServices) { Owner = Application.Current.MainWindow };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            bookingService.AddServiceToBooking(booking.id, dialog.SelectedServiceId, dialog.Quantity);
            RefreshBookings();
            messageService.ShowInfo("Услуга добавлена");
        });
    }

    private void LoadPriceReport()
    {
        if (SelectedReportRoomType == null)
        {
            return;
        }

        TryRun(() => Replace(PriceReport, reportService.ReportRoomsByType(SelectedReportRoomType.id)));
    }

    private void LoadBookingsReport()
    {
        TryRun(() =>
        {
            Replace(BookingsReport, reportService.ExecuteSP(ReportStartDate, ReportEndDate));
            ExportBookingsReportCommand.RaiseCanExecuteChanged();
        });
    }

    private void ExportBookingsReport()
    {
        SaveFileDialog dialog = new()
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"Отчет броней {DateTime.Now:yyyy-MM-dd}.xlsx",
            DefaultExt = ".xlsx",
            AddExtension = true
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        TryRun(() =>
        {
            ReportExcelExporter.ExportBookingsByPeriod(BookingsReport, dialog.FileName);
            messageService.ShowInfo("Отчет выгружен в .xlsx");
        });
    }

    private void RefreshRooms()
    {
        Replace(Rooms, roomService.GetRooms());
    }

    private void RefreshBookings()
    {
        Replace(Bookings, bookingService.GetBookings());
    }

    private void TryRun(Action action, bool showErrors = true)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            if (showErrors)
            {
                messageService.ShowError(ex.Message);
            }
        }
    }

    private static void Replace<T>(ObservableCollection<T> collection, IEnumerable<T> items)
    {
        collection.Clear();
        foreach (T item in items)
        {
            collection.Add(item);
        }
    }
}
