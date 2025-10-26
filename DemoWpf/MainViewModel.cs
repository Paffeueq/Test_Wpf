using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private bool isBusy = false;
    public bool IsNotBusy => !IsBusy;

    [ObservableProperty]
    private string validationMessage = "";

    [ObservableProperty]
    private string firstName = "";

    [ObservableProperty]
    private string lastName = ""; 

    public string FullName => $"{FirstName} {LastName}";

    [RelayCommand(CanExecute = nameof(IsNotBusy))]
    public async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
        {
            ValidationMessage = "Imię jest wymagane";
            return;
        }

        ValidationMessage = ""; 
        IsBusy = true;
        await Task.Delay(500); 
        IsBusy = false;
        OnPropertyChanged(nameof(FullName));
    }

}
