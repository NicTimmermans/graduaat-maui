
namespace ITC2Wedstrijd.ViewModels
{
    public partial class SportViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Sport> sport;

        private ISportRepository _sportRepository;

        [ObservableProperty]
        public Sport selectedSport;

        [ObservableProperty]
        public string validatieOutput;
        public SportViewModel(SportRepository sportRepository)
        {
            _sportRepository = sportRepository;
            RefreshSport();
            SelectedSport = new Sport();
            Title = "Sport";
            ValidatieOutput = string.Empty;
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe sport toevoegen";

        partial void OnSelectedSportChanged(Sport value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe sport toevoegen";
            }
            else
            {
                ActieLabel = "Sport wijzigen";
            }
            ValidatieOutput = string.Empty;
        }


        private void RefreshSport()
        {
            Sport = new ObservableCollection<Sport>(_sportRepository.SportOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _sportRepository.ToevoegenSport(SelectedSport);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de sport", "OK");
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _sportRepository.WijzigenSport(SelectedSport);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de sport", "OK");
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _sportRepository.VerwijderenSport(SelectedSport.Id);

            if (result)
            {
                RefreshSport();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de sport", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSport = new Sport();
            ValidatieOutput = string.Empty;
        }
        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedSport.Id == 0)
                {
                    ValidatieOutput += "Je moet een club selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (string.IsNullOrEmpty(SelectedSport.Naam))
                {
                    ValidatieOutput += "Naam mag niet leeg zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }
    }
}