namespace ITC2Wedstrijd.Data
{
    public interface IOverzichtPloegenRepository
    {
        public IEnumerable<Club> PloegenPerClub();
    }
}
