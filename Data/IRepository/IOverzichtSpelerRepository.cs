namespace ITC2Wedstrijd.Data
{
    public interface IOverzichtSpelerRepository
    {
        public IEnumerable<Ploeg> SpelerPerPloeg();
    }
}
