namespace ITC2Wedstrijd.Data
{
    public class OverzichtSpelerRepository : BaseRepository, IOverzichtSpelerRepository
    {
        public IEnumerable<Ploeg> SpelerPerPloeg()
        {
            var sql = @"Select P.*, S.*
                         FROM Ploeg P
                            JOIN SpelerPloeg SP On P.id = SP.ploegid
                          JOIN Speler S On S.id = SP.spelerId
                        ORDER BY P.naam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var ploegen = db.Query<Ploeg, Speler, Ploeg>(
                    sql,
                    (ploeg, speler) =>
                    {
                        ploeg.Spelers = [speler];
                        return ploeg;
                    }
                );

                return GroepeerSpelers(ploegen);
            }
        }

        private static IEnumerable<Ploeg> GroepeerSpelers(IEnumerable<Ploeg> ploegen)
        {
            var gergroepeerd = ploegen.GroupBy(ploeg => ploeg.Id);

            List<Ploeg> ploegenMetSpeler = new List<Ploeg>();

            foreach (var groep in gergroepeerd)
            {
                var ploeg = groep.First();
                List<Speler> alleSpelers = new List<Speler>();

                foreach (var b in groep)
                {
                    alleSpelers.Add(b.Spelers.First());
                }

                ploeg.Spelers = alleSpelers;
                ploegenMetSpeler.Add(ploeg);
            }


            return ploegen;
        }
    }
}
