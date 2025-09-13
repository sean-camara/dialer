using CommunityToolkit.Maui.Views;

namespace MAUIApp3;

public partial class CustomPopup : Popup
{
    public event EventHandler? RequestClose;

    public CustomPopup(string title, string message)
    {
        InitializeComponent();
        TitleLabel.Text = title;
        MessageLabel.Text = message;
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        RequestClose?.Invoke(this, EventArgs.Empty);
    }
}
