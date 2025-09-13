using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.ApplicationModel.Communication;
using System.Text.RegularExpressions;

namespace MAUIApp3;

public partial class MainPage : ContentPage
{
    private const string DialCode = "+63";

    public MainPage()
    {
        InitializeComponent();
    }

    private void PhoneNum_TextChanged(object sender, TextChangedEventArgs e)
    {
        string input = e.NewTextValue ?? "";
        string digitsOnly = Regex.Replace(input, @"\D", "");

        if (string.IsNullOrEmpty(digitsOnly))
        {
            FormattedPreview.IsVisible = false;
            return;
        }

        string normalizedForPreview;
        if (digitsOnly.StartsWith("0"))
            normalizedForPreview = DialCode + digitsOnly.Substring(1);
        else if (digitsOnly.StartsWith("63"))
            normalizedForPreview = DialCode + digitsOnly.Substring(2);
        else if (digitsOnly.StartsWith("9"))
            normalizedForPreview = DialCode + digitsOnly;
        else
            normalizedForPreview = DialCode + digitsOnly;

        FormattedPreview.Text = FormatPhilippinesReadable(normalizedForPreview);
        FormattedPreview.IsVisible = true;
    }

    private async void OnDialAsync(object sender, EventArgs e)
    {
        string raw = PhoneNum.Text?.Trim() ?? "";

        string digitsOnly = Regex.Replace(raw, @"\D", "");

        if (string.IsNullOrEmpty(digitsOnly))
        {
            var invalidPopup = new CustomPopup("Invalid input", "Please enter a valid phone number");
            EventHandler handler = async (_, __) => await this.ClosePopupAsync();
            invalidPopup.RequestClose += handler;
            await this.ShowPopupAsync(invalidPopup);
            invalidPopup.RequestClose -= handler;
            return;
        }

        string localNumber;
        if (digitsOnly.StartsWith("0"))
            localNumber = digitsOnly;
        else if (digitsOnly.StartsWith("63"))
            localNumber = "0" + digitsOnly.Substring(2);
        else if (digitsOnly.Length == 10 && digitsOnly.StartsWith("9"))
            localNumber = "0" + digitsOnly;
        else
            localNumber = "0" + digitsOnly;

        var localPattern = @"^0\d{10}$";
        if (!Regex.IsMatch(localNumber, localPattern))
        {
            var invalidPopup = new CustomPopup("Invalid input", "Please enter a valid phone number");
            EventHandler handler2 = async (_, __) => await this.ClosePopupAsync();
            invalidPopup.RequestClose += handler2;
            await this.ShowPopupAsync(invalidPopup);
            invalidPopup.RequestClose -= handler2;
            return;
        }

        ValidationLabel.IsVisible = false;

        try
        {
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(localNumber);
            }
            else
            {
                var popup = new CustomPopup("Not supported", "This device cannot make calls.");
                EventHandler handler3 = async (_, __) => await this.ClosePopupAsync();
                popup.RequestClose += handler3;
                await this.ShowPopupAsync(popup);
                popup.RequestClose -= handler3;
            }
        }
        catch (Exception)
        {
            var popup = new CustomPopup("Error", "Unable to dial the number.");
            EventHandler handler4 = async (_, __) => await this.ClosePopupAsync();
            popup.RequestClose += handler4;
            await this.ShowPopupAsync(popup);
            popup.RequestClose -= handler4;
        }
    }

    private string FormatPhilippinesReadable(string normalizedNumber)
    {
        string digits = Regex.Replace(normalizedNumber, @"\D", "");
        if (!digits.StartsWith("63"))
            digits = "63" + digits;

        string rest = digits.Substring(2);

        if (rest.Length <= 3)
            return $"{DialCode} {rest}";
        if (rest.Length <= 6)
            return $"{DialCode} {rest.Substring(0, 3)}-{rest.Substring(3)}";

        string p1 = rest.Substring(0, Math.Min(3, rest.Length));
        string p2 = rest.Length > 3 ? rest.Substring(3, Math.Min(3, rest.Length - 3)) : "";
        string p3 = rest.Length > 6 ? rest.Substring(6) : "";

        string res = $"{DialCode} {p1}";
        if (!string.IsNullOrEmpty(p2)) res += $"-{p2}";
        if (!string.IsNullOrEmpty(p3)) res += $"-{p3}";
        return res;
    }
}
