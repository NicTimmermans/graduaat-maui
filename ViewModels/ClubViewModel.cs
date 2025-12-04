
namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Club> club;

        private IClubRepository _clubRepository;

        [ObservableProperty]
        public Club selectedClub;

        [ObservableProperty]
        public string validatieOutput;
        public ClubViewModel(ClubRepository clubRepository)
        {
            _clubRepository = clubRepository;
            RefreshClub();
            SelectedClub = new Club();
            Title = "Club";
            ValidatieOutput = string.Empty;
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe club toevoegen";

        partial void OnSelectedClubChanged(Club value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe club toevoegen";
            }
            else
            {
                ActieLabel = "Club wijzigen";
            }
            ValidatieOutput = string.Empty;
        }


        private void RefreshClub()
        {
            Club = new ObservableCollection<Club>(_clubRepository.ClubOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _clubRepository.ToevoegenClub(SelectedClub);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de club", "OK");
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _clubRepository.WijzigenClub(selectedClub);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de club", "OK");
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _clubRepository.VerwijderenClub(SelectedClub.Id);

            if (result)
            {
                RefreshClub();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de club", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedClub = new Club();
            ValidatieOutput = string.Empty;
        }

        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedClub.Id == 0)
                {
                    ValidatieOutput += "Je moet een club selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (string.IsNullOrEmpty(SelectedClub.Naam))
                {
                    ValidatieOutput += "Naam mag niet leeg zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }
    }
}