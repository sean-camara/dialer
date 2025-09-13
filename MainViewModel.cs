using System.Text.RegularExpressions;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel.Communication;

namespace MAUIApp3;

public class MainViewModel : BindableObject
{
    private string _phoneNumber;
    private string _validationMessage;
    private bool _hasError;

    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (_phoneNumber != value)
            {
                _phoneNumber = value;
                OnPropertyChanged();
            }
        }
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set
        {
            if (_validationMessage != value)
            {
                _validationMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasError
    {
        get => _hasError;
        set
        {
            if (_hasError != value)
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand DialCommand { get; }

    public MainViewModel()
    {
        DialCommand = new Command(async () => await OnDialAsync());
    }

    private async Task OnDialAsync()
    {
        string pattern = @"^\+?\d{7,15}$";

        if (string.IsNullOrWhiteSpace(PhoneNumber) || !Regex.IsMatch(PhoneNumber, pattern))
        {
            ValidationMessage = "⚠ Please enter a valid phone number";
            HasError = true;
            return;
        }

        HasError = false;

        try
        {
            if (PhoneDialer.Default.IsSupported)
            {
                PhoneDialer.Default.Open(PhoneNumber);
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Not Supported",
                    "This device cannot make calls.", "OK");
            }
        }
        catch (Exception)
        {
            await Application.Current.MainPage.DisplayAlert("Error",
                "Unable to dial the number.", "OK");
        }
    }
}
