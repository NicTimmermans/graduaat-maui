namespace ITC2Wedstrijd.ViewModels
{
    public partial class TeamsViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Team> teamsDisplayList;
        [ObservableProperty]
        public string filterInput;

        private TeamsRepository _teamsRepository;

        private string _defaultURL = "https://www.thesportsdb.com/api/v1/json/3/search_all_teams.php?s=Soccer&c=Belgium";
        private string _filterURLBase = "https://www.thesportsdb.com/api/v1/json/3/searchteams.php?t=";

        public TeamsViewModel(TeamsRepository teamsRepository)
        {
            Title = "Teams API";
            _teamsRepository = teamsRepository;
            Reset();
        }

        private void Reset()
        {
            TeamsDisplayList = new ObservableCollection<Team>();
            FilterInput = string.Empty;
        }
        private async void GetTeams(string url)
        {
            IsBusy = true;
            TeamsDisplayList = new ObservableCollection<Team>(await _teamsRepository.TeamsOphalen(url));
            FilterInput = string.Empty;
            IsBusy = false;
        }
        private string BuildURL()
        {
            if (string.IsNullOrEmpty(FilterInput))
            {
                return _defaultURL;
            }
            else
            {
                return _filterURLBase + FilterInput;
            }
        }

        [RelayCommand]
        public void TeamsOphalen()
        {
            if (!IsBusy)
            {
                GetTeams(BuildURL());
            }
        }
    }
}
