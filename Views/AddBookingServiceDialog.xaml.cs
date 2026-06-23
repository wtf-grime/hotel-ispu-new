using System.Windows;
using DTO;

namespace ispu_hotel_new.Views;

public partial class AddBookingServiceDialog : Window
{
    public AddBookingServiceDialog(IEnumerable<AddServiceDTO> addServices, IEnumerable<BookingAddServiceDTO> bookingServices)
    {
        InitializeComponent();
        ServiceComboBox.ItemsSource = addServices;
        ServiceComboBox.SelectedIndex = 0;
        ServicesDataGrid.ItemsSource = bookingServices;
    }

    public int SelectedServiceId { get; private set; }
    public int Quantity { get; private set; }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (ServiceComboBox.SelectedValue is not int serviceId)
        {
            MessageBox.Show("Выберите услугу.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
        {
            MessageBox.Show("Количество должно быть больше нуля.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        SelectedServiceId = serviceId;
        Quantity = quantity;
        DialogResult = true;
    }
}
