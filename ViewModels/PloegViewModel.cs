namespace ITC2Wedstrijd.ViewModels
{
    public partial class PloegViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Ploeg> ploeg;

        [ObservableProperty]
        public ObservableCollection<Sport> sport;

        [ObservableProperty]
        public ObservableCollection<Club> club;

        [ObservableProperty]
        public ObservableCollection<Categorie> categorie;

        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijd;

        [ObservableProperty]
        public int gelijk;

        [ObservableProperty]
        public int gewonnen;

        [ObservableProperty]
        public int verloren;

        [ObservableProperty]
        public string ploegZoekterm;

        [ObservableProperty]
        public Ploeg selectedPloeg;

        [ObservableProperty]
        public bool enabled;

        [ObservableProperty]
        public string actieLabel = "Nieuwe ploeg toevoegen";

        [ObservableProperty]
        public string validatieOutput;

        private PloegRepository _ploegRepository;
        private ClubRepository _clubRepository;
        private SportRepository _sportRepository;
        private CategorieRepository _categorieRepository;
        private WedstrijdRepository _wedstrijdRepository;

        public PloegViewModel(PloegRepository ploegRepository, ClubRepository clubRepository, SportRepository sportRepository, CategorieRepository categorieRepository, WedstrijdRepository wedstrijdRepository)
        {
            _ploegRepository = ploegRepository;
            _clubRepository = clubRepository;
            _sportRepository = sportRepository;
            _categorieRepository = categorieRepository;
            _wedstrijdRepository = wedstrijdRepository;
            Wedstrijd = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.WedstrijdOphalen());
            RefreshPloeg();
            Club = new ObservableCollection<Club>(_clubRepository.ClubOphalen());
            Sport = new ObservableCollection<Sport>(_sportRepository.SportOphalen());
            Categorie = new ObservableCollection<Categorie>(_categorieRepository.CategorieOphalen());
            PloegZoekterm = string.Empty;
            SelectedPloeg = new Ploeg();
            Title = "Ploeg";
            Gewonnen = 0;
            Gelijk = 0;
            Verloren = 0;
            Enabled = false;
            ValidatieOutput = string.Empty;
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _ploegRepository.ToevoegenPloeg(SelectedPloeg);

            if (result)
            {
                RefreshPloeg();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _ploegRepository.WijzigenPloeg(SelectedPloeg);

            if (result)
            {
                RefreshPloeg();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _ploegRepository.VerwijderenPloeg(SelectedPloeg.Id);

            if (result)
            {
                RefreshPloeg();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedPloeg = new Ploeg();
            PloegZoekterm = string.Empty;
            Gewonnen = 0;
            Gelijk = 0;
            Verloren = 0;
            Enabled = false;
            ValidatieOutput = string.Empty;
        }

        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedPloeg.Id == 0)
                {
                    ValidatieOutput += "Je moet een ploeg selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (string.IsNullOrEmpty(SelectedPloeg.Naam))
                {
                    ValidatieOutput += "Naam mag niet leeg zijn!\n";
                }
                if (SelectedPloeg.Categorie == null)
                {
                    ValidatieOutput += "Categorie mag niet leeg zijn!\n";
                }
                if (SelectedPloeg.Club == null)
                {
                    ValidatieOutput += "Club mag niet leeg zijn!\n";
                }
                if (SelectedPloeg.Sport == null)
                {
                    ValidatieOutput += "Sport mag niet leeg zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }

        [RelayCommand]
        public async Task GoToToewijzen()
        {
            if (SelectedPloeg.Id == 0)
            {
                await Shell.Current.DisplayAlert("Fout", "Je moet eerst een ploeg selecteren!", "OK");
            }
            else
            {
                await Shell.Current.GoToAsync(nameof(ToewijzenPage), true, new Dictionary<string, object>
                {
                    {"Ploeg", SelectedPloeg }
                });
            }
        }

        [RelayCommand]
        public async Task GoToTrainer()
        {
            if (SelectedPloeg.Id == 0)
            {
                await Shell.Current.DisplayAlert("Fout", "Je moet eerst een ploeg selecteren!", "OK");
            }
            else
            {
                await Shell.Current.GoToAsync(nameof(TrainerPage), true, new Dictionary<string, object>
                {
                    {"Ploeg", SelectedPloeg }
                });
            }
        }

        partial void OnSelectedPloegChanged(Ploeg value)
        {
            if (value == null) return;

            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe ploeg toevoegen";
            }
            else
            {
                ActieLabel = "Ploeg wijzigen";
                Gewonnen = 0;
                Gelijk = 0;
                Verloren = 0;
                PloegZoekterm = value.Naam;
                Zoeken();
            }
            ValidatieOutput = string.Empty;
        }

        private void RefreshPloeg()
        {
            Ploeg = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());
            foreach (var item in Ploeg)
            {
                List<Wedstrijd> wds = new List<Wedstrijd>();
                foreach (var wedstrijd in Wedstrijd)
                {
                    if (wedstrijd.PloegId2 == item.Id || wedstrijd.PloegId1 == item.Id)
                    {
                        wds.Add(wedstrijd);
                    }
                }
                item.Wedstrijden = wds;
            }
        }

        [RelayCommand]
        public void Zoeken()
        {
            Enabled = true;
            foreach (var item in Ploeg)
            {
                if (PloegZoekterm == item.Naam)
                {
                    WedstrijdResult(item);
                }
            }
        }

        private void WedstrijdResult(Ploeg ploeg)
        {
            foreach (var item in ploeg.Wedstrijden)
            {
                if (item.UitslagPloeg1 == item.UitslagPloeg2)
                {
                    Gelijk++;
                }
                else if (item.UitslagPloeg1 > item.UitslagPloeg2)
                {
                    if (item.PloegId1 == ploeg.Id)
                    {
                        Gewonnen++;
                    }
                    else
                    {
                        Verloren++;
                    }

                }
                else
                {
                    if (item.PloegId2 == ploeg.Id)
                    {
                        Gewonnen++;
                    }
                    else
                    {
                        Verloren++;
                    }
                }
            }


        }
    }
}