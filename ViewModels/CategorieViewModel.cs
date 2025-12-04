namespace ITC2Wedstrijd.ViewModels
{
    public partial class CategorieViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Categorie> categorie;

        private ICategorieRepository _categorieRepository;

        [ObservableProperty]
        private Array categorieType;

        [ObservableProperty]
        public Categorie selectedCategorie;

        [ObservableProperty]
        public string validatieOutput;
        public CategorieViewModel(CategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
            RefreshCategorie();
            CategorieType = typeof(CategorieType).GetEnumValues();
            selectedCategorie = new Categorie();
            Title = "Categorie";
            ValidatieOutput = string.Empty;
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe categorie toevoegen";

        partial void OnSelectedCategorieChanged(Categorie value)
        {
            if (value.Id == 0)
            {
                ActieLabel = "Nieuwe categorie toevoegen";
            }
            else
            {
                ActieLabel = "Categorie wijzigen";
            }
            ValidatieOutput = string.Empty;
        }


        private void RefreshCategorie()
        {
            Categorie = new ObservableCollection<Categorie>(_categorieRepository.CategorieOphalen());
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!ValidateInput(false, true))
            {
                return;
            }

            var result = _categorieRepository.ToevoegenCategorie(SelectedCategorie);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de categorie", "OK");
            }
        }


        [RelayCommand]
        public void Wijzigen()
        {
            if (!ValidateInput(true, true))
            {
                return;
            }

            var result = _categorieRepository.WijzigenCategorie(SelectedCategorie);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de categorie", "OK");
            }
        }


        [RelayCommand]
        public void Verwijderen()
        {
            if (!ValidateInput(true, false))
            {
                return;
            }

            var result = _categorieRepository.VerwijderenCategorie(SelectedCategorie.Id);

            if (result)
            {
                RefreshCategorie();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de categorie", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedCategorie = new Categorie();
            ValidatieOutput = string.Empty;
        }

        private bool ValidateInput(bool selectedItemRequired, bool inputFieldsRequired)
        {
            ValidatieOutput = string.Empty;
            if (selectedItemRequired)
            {
                if (SelectedCategorie.Id == 0)
                {
                    ValidatieOutput += "Je moet een categorie selecteren!\n";
                }
            }
            if (inputFieldsRequired)
            {
                if (string.IsNullOrEmpty(SelectedCategorie.Naam))
                {
                    ValidatieOutput += "Naam mag niet leeg zijn!\n";
                }
                if (SelectedCategorie.MinLeeftijd < 0)
                {
                    ValidatieOutput += "Minimum leeftijd mag niet kleiner dan 0 zijn!\n";
                }
                if (SelectedCategorie.MaxLeeftijd < 0)
                {
                    ValidatieOutput += "Maximum leeftijd mag niet kleiner dan 0 zijn!\n";
                }
                else if (SelectedCategorie.MaxLeeftijd < SelectedCategorie.MinLeeftijd)
                {
                    ValidatieOutput += "Maximum leeftijd mag niet kleiner dan Maximum leeftijd zijn!\n";
                }
            }
            return ValidatieOutput == string.Empty;
        }
    }
}