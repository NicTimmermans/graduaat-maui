namespace ITC2Wedstrijd.ViewModels
{
    public partial class OverzichtPloegenViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Club> club;

        private IOverzichtPloegenRepository _overzichtPloegenRepository;

        public OverzichtPloegenViewModel(OverzichtPloegenRepository overzichtPloegenRepository)
        {
            _overzichtPloegenRepository = overzichtPloegenRepository;
            RefreshClubs();
            Title = "Overzicht Ploegen per club";
        }

        private void RefreshClubs()
        {
            Club = new ObservableCollection<Club>(_overzichtPloegenRepository.PloegenPerClub());
        }
    }
}
