namespace ITC2Wedstrijd.Data
{
    public interface ITeamsRepository
    {
        public Task<IEnumerable<Team>> TeamsOphalen(string url);
    }
}
