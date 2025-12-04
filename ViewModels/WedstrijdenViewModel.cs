namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdenViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;
        [ObservableProperty]
        public ObservableCollection<Ploeg> ploegen;
        [ObservableProperty]
        public string actieLabel = "Nieuwe wedstrijd toevoegen";

        private WedstrijdRepository _wedstrijdRepository;
        private PloegRepository _ploegRepository;


        [ObservableProperty]
        public Wedstrijd selectedWedstrijd;

        [ObservableProperty]
        public string validatieOutput;
        public WedstrijdenViewModel(WedstrijdRepository wedstrijdRepository, PloegRepository ploegRepository)
        {
            Title = "Wedstrijden";
            _wedstrijdRepository = wedstrijdRepository;
            _ploegRepository = ploegRepository;
            ValidatieOutput = string.Empty;
            Refresh();
        }

        private void Refresh()
        {
            Wedstrijden = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.WedstrijdOphalen());
            Ploegen = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());
            SelectedWedstrijd = new Wedstrijd();
        }

        partial void OnSelectedWedstrijdChanged(Wedstrijd value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe wedstrijd toevoegen";
            }
            else
            {
                ActieLabel = "Wedstrijd wijzigen";
            }
            ValidatieOutput = string.Empty;
        }


        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _wedstrijdRepository.ToevoegenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                Refresh();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de wedstrijd", "OK");
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _wedstrijdRepository.WijzigenWedstrijd(SelectedWedstrijd);

            if (result)
            {
                Refresh();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de wedstrijd", "OK");
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _wedstrijdRepository.VerwijderenWedstrijd(SelectedWedstrijd.Id);

            if (result)
            {
                Refresh();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de wedstrijd", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedWedstrijd = new Wedstrijd();
            ValidatieOutput = string.Empty;
        }
        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedWedstrijd.Id == 0)
                {
                    ValidatieOutput += "Je moet een club selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (SelectedWedstrijd.Ploeg1 == null)
                {
                    ValidatieOutput += "Ploeg 1 mag niet leeg zijn!\n";
                }
                if (SelectedWedstrijd.Ploeg2 == null)
                {
                    ValidatieOutput += "Ploeg 2 mag niet leeg zijn!\n";
                }
                if (SelectedWedstrijd.Ploeg1 == SelectedWedstrijd.Ploeg2)
                {
                    ValidatieOutput += "Ploeg 1 moet verschillend zijn van ploeg 2!\n";
                }
                if (SelectedWedstrijd.UitslagPloeg1 < 0)
                {
                    ValidatieOutput += "De uitslag van ploeg 1 mag niet kleiner dan 0 zijn!\n";
                }
                if (SelectedWedstrijd.UitslagPloeg2 < 0)
                {
                    ValidatieOutput += "De uitslag van ploeg 2 mag niet kleiner dan 0 zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }
    }
}
