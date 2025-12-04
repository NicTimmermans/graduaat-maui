namespace ITC2Wedstrijd.Data
{
    public class OverzichtPloegenRepository : BaseRepository, IOverzichtPloegenRepository
    {
        public IEnumerable<Club> PloegenPerClub()
        {
            var sql = @"Select C.*, P.*
                         FROM Club C
                          JOIN Ploeg P On C.id = P.clubId
                        ORDER BY C.naam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var clubs = db.Query<Club, Ploeg, Club>(
                    sql,
                    (club, ploeg) =>
                    {
                        club.Ploegen = [ploeg];
                        return club;
                    }
                );

                return GroepeerPloegen(clubs);
            }
        }
        private static IEnumerable<Club> GroepeerPloegen(IEnumerable<Club> clubs)
        {
            var gegroepeerd = clubs.GroupBy(club => club.Id);

            List<Club> clubsMetPloegen = new List<Club>();

            foreach (var groep in gegroepeerd)
            {
                var club = groep.First();
                List<Ploeg> allePloegen = new List<Ploeg>();

                foreach (var b in groep)
                {
                    allePloegen.Add(b.Ploegen.First());
                }

                club.Ploegen = allePloegen;
                clubsMetPloegen.Add(club);
            }

            return clubsMetPloegen;
        }
    }
}
