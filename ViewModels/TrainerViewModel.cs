namespace ITC2Wedstrijd.ViewModels
{
    [QueryProperty(nameof(Ploeg), "Ploeg")]
    public partial class TrainerViewModel : BaseViewModel
    {
        [ObservableProperty]
        Ploeg ploeg;

        [ObservableProperty]
        public ObservableCollection<Trainer> beschikbareTrainer;


        [ObservableProperty]
        public ObservableCollection<Trainer> trainerInPloeg;

        private TrainerPloegRepository _trainerPloegRepository;

        public Trainer ItemBeingDragged;

        public TrainerViewModel(TrainerPloegRepository trainerPloegRepository)
        {
            _trainerPloegRepository = trainerPloegRepository;
        }

        partial void OnPloegChanged(Ploeg value)
        {
            Title = "Trainer toewijzen aan " + value.Naam;
            BeschikbareTrainerOphalen();
            TrainerInPloegOphalen();
        }

        [RelayCommand]
        private void DragStarted(Trainer trainer)
        {
            ItemBeingDragged = trainer;
        }

        public void BeschikbareTrainerOphalen()
        {
            BeschikbareTrainer = new ObservableCollection<Trainer>(_trainerPloegRepository.BeschikbareTrainerOphalen(Ploeg));
        }
        public void TrainerInPloegOphalen()
        {
            TrainerInPloeg = new ObservableCollection<Trainer>(_trainerPloegRepository.TrainerInPloegOphalen(Ploeg));
        }

        [RelayCommand]
        public void TrainerInPloegPlaatsen()
        {
            var result = _trainerPloegRepository.TrainerInPloegPlaatsen(ItemBeingDragged, Ploeg);

            if (result)
            {
                BeschikbareTrainerOphalen();
                TrainerInPloegOphalen();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de speler aan de ploeg", "OK");
            }
        }

        [RelayCommand]
        public async Task TrainerUitPloegHalen()
        {
            var result = _trainerPloegRepository.TrainerUitPloegHalen(ItemBeingDragged, Ploeg);

            if (result)
            {
                BeschikbareTrainerOphalen();
                TrainerInPloegOphalen();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de speler uit de ploeg", "OK");
            }
        }
    }
}
