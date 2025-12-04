namespace ITC2Wedstrijd.Data
{
    public interface IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> WedstrijdOphalen();
        bool ToevoegenWedstrijd(Wedstrijd wedstrijd);
        bool WijzigenWedstrijd(Wedstrijd wedstrijd);
        bool VerwijderenWedstrijd(int id);
    }
}
