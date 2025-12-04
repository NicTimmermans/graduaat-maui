

namespace ITC2Wedstrijd.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        public bool IsNotBusy => !isBusy;

        [RelayCommand]
        public static async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
        [RelayCommand]
        public static async Task GoToClubAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Club");
        }
        [RelayCommand]
        public static async Task GoToCategorieAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Categorie");
        }
        [RelayCommand]
        public static async Task GoToSportAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Sport");
        }
        [RelayCommand]
        public static async Task GoToSpelerAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Speler");
        }
        [RelayCommand]
        public static async Task GoToPloegAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Ploeg");
        }
        [RelayCommand]
        public static async Task GoToWedstrijdAsync()
        {
            await Shell.Current.GoToAsync("//Beheer/Wedstrijden");
        }
    }
}