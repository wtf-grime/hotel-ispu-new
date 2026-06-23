using System.Windows;
using DTO;

namespace ispu_hotel_new.Views;

public partial class RoomEditDialog : Window
{
    private readonly int roomId;
    private readonly decimal roomPrice;

    public RoomEditDialog(IEnumerable<RoomTypeDTO> roomTypes, RoomDTO? room = null)
    {
        InitializeComponent();
        RoomTypeComboBox.ItemsSource = roomTypes;

        roomId = room?.id ?? 0;
        roomPrice = room?.price ?? 0;
        RoomNameTextBox.Text = room?.name ?? string.Empty;
        RoomTypeComboBox.SelectedValue = room?.room_type_id;

        if (RoomTypeComboBox.SelectedIndex < 0)
        {
            RoomTypeComboBox.SelectedIndex = 0;
        }
    }

    public RoomDTO Room { get; private set; } = new();

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(RoomNameTextBox.Text))
        {
            MessageBox.Show("Введите название номера.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (RoomTypeComboBox.SelectedValue is not int roomTypeId)
        {
            MessageBox.Show("Выберите тип номера.", "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Room = new RoomDTO
        {
            id = roomId,
            name = RoomNameTextBox.Text.Trim(),
            room_type_id = roomTypeId,
            price = roomPrice
        };

        DialogResult = true;
    }
}
