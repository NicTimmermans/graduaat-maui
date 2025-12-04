namespace ITC2Wedstrijd.ViewModels
{
    public partial class OverzichtSpelerViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Ploeg> ploeg;

        private IOverzichtSpelerRepository _overzichtSpelerRepository;

        public OverzichtSpelerViewModel(OverzichtSpelerRepository overzichtSpelerRepository) 
        {
            _overzichtSpelerRepository = overzichtSpelerRepository;
            RefreshPloegen();
            Title = "Overzicht Spelers per ploeg";
        }

        private void RefreshPloegen()
        {
            Ploeg = new ObservableCollection<Ploeg>(_overzichtSpelerRepository.SpelerPerPloeg());
        }
    }
}
