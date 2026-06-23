using System.Windows;
using DTO;

namespace ispu_hotel_new.Views;

public partial class BookingEditDialog : Window
{
    private readonly BookingDTO? sourceBooking;

    public BookingEditDialog(IEnumerable<RoomDTO> rooms, IEnumerable<StatusDTO> statuses, BookingDTO? booking = null)
    {
        InitializeComponent();
        sourceBooking = booking;

        RoomsListBox.ItemsSource = rooms;
        StatusComboBox.ItemsSource = statuses;

        CustomerTextBox.Text = booking?.customer ?? string.Empty;
        PhoneTextBox.Text = booking?.phoneNumber ?? string.Empty;
        StatusComboBox.SelectedValue = booking?.status_id;
        CheckInDatePicker.SelectedDate = booking?.check_in_date.Date ?? DateTime.Today;
        CheckOutDatePicker.SelectedDate = booking?.check_out_date.Date ?? DateTime.Today.AddDays(1);

        if (StatusComboBox.SelectedIndex < 0)
        {
            StatusComboBox.SelectedIndex = 0;
        }

        if (booking != null)
        {
            foreach (RoomDTO room in RoomsListBox.Items)
            {
                if (room.id == booking.room_id || room.name == booking.room_name)
                {
                    RoomsListBox.SelectedItems.Add(room);
                }
            }
        }
    }

    public BookingDTO Booking { get; private set; } = new();

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (RoomsListBox.SelectedItems.Count == 0)
        {
            MessageBox.Show("Не выбран ни один номер!", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (CheckInDatePicker.SelectedDate == null || CheckOutDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Выберите даты брони.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (StatusComboBox.SelectedValue is not int statusId)
        {
            MessageBox.Show("Выберите статус.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Booking = new BookingDTO
        {
            id = sourceBooking?.id ?? 0,
            booking_date = sourceBooking?.booking_date ?? default,
            check_in_date = CheckInDatePicker.SelectedDate.Value,
            check_out_date = CheckOutDatePicker.SelectedDate.Value,
            customer = CustomerTextBox.Text.Trim(),
            phoneNumber = PhoneTextBox.Text.Trim(),
            status_id = statusId,
            price = sourceBooking?.price ?? 0,
            bookingRoomsIds = RoomsListBox.SelectedItems.Cast<RoomDTO>().Select(room => room.id).ToList()
        };

        DialogResult = true;
    }
}
