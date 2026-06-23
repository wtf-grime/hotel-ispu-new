using System.Windows;

namespace ispu_hotel_new.Services;

public sealed class MessageService : IMessageService
{
    public void ShowInfo(string message)
    {
        MessageBox.Show(message, "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ShowError(string message)
    {
        MessageBox.Show(message, "ISPU Hotel", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public bool Confirm(string message)
    {
        return MessageBox.Show(message, "ISPU Hotel", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
