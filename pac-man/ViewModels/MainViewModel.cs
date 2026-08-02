using CommunityToolkit.Mvvm.ComponentModel;

namespace capstone_Progra.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcomsadsae to Avalonia!";
}
