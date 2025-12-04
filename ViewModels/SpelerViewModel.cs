

namespace ITC2Wedstrijd.ViewModels
{
    public partial class SpelerViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Speler> speler;

        private SpelerRepository _spelerRepository;

        [ObservableProperty]
        private Array geslacht;

        [ObservableProperty]
        public Speler selectedSpeler;

        [ObservableProperty]
        public string validatieOutput;
        public SpelerViewModel(SpelerRepository spelerRepository)
        {
            _spelerRepository = spelerRepository;
            RefreshCategorie();
            Geslacht = typeof(Geslacht).GetEnumValues();
            selectedSpeler = new Speler();
            Title = "Speler";
            ValidatieOutput = string.Empty;
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe speler toevoegen";

        partial void OnSelectedSpelerChanged(Speler value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe speler toevoegen";
            }
            else
            {
                ActieLabel = "Speler wijzigen";
            }
            ValidatieOutput = string.Empty;
        }


        private void RefreshCategorie()
        {
            Speler = new ObservableCollection<Speler>(_spelerRepository.SpelerOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _spelerRepository.ToevoegenSpeler(SelectedSpeler);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de speler", "OK");
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _spelerRepository.WijzigenSpeler(SelectedSpeler);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de speler", "OK");
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _spelerRepository.VerwijderenSpeler(SelectedSpeler.Id);

            if (result)
            {
                RefreshCategorie();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de speler", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSpeler = new Speler();
            ValidatieOutput = string.Empty;
        }

        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedSpeler.Id == 0)
                {
                    ValidatieOutput += "Je moet een speler selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (string.IsNullOrEmpty(SelectedSpeler.Voornaam))
                {
                    ValidatieOutput += "Voornaam mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Naam))
                {
                    ValidatieOutput += "Naam mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Straat))
                {
                    ValidatieOutput += "Straat mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Huisnummer))
                {
                    ValidatieOutput += "Huisnummer mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Gemeente))
                {
                    ValidatieOutput += "Gemeente mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Postcode))
                {
                    ValidatieOutput += "Postcode mag niet leeg zijn!\n";
                }
                if (string.IsNullOrEmpty(SelectedSpeler.Land))
                {
                    ValidatieOutput += "Land mag niet leeg zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }
    }
}