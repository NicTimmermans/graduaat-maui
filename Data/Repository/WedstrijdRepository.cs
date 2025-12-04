namespace ITC2Wedstrijd.Data
{
    public class WedstrijdRepository : BaseRepository, IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> WedstrijdOphalen()
        {
            string sql = @"SELECT W.*, P1.*, P2.*
                            FROM Wedstrijd W
                            INNER JOIN Ploeg P1 ON P1.id = W.Ploeg1Id
                            INNER JOIN Ploeg P2 ON P2.id = W.Ploeg2Id
                            ORDER BY w.datum DESC";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Wedstrijd = db.Query<Wedstrijd, Ploeg, Ploeg, Wedstrijd>(
                sql,
                (Wedstrijd, Ploeg1, Ploeg2) =>
                {
                    Wedstrijd.Ploeg1 = Ploeg1;
                    Wedstrijd.Ploeg2 = Ploeg2;
                    Wedstrijd.PloegId1 = Ploeg1.Id;
                    Wedstrijd.PloegId2 = Ploeg2.Id;
                    return Wedstrijd;
                }, splitOn: "id");
                return Wedstrijd;

            }
        }
        public bool ToevoegenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"INSERT INTO Wedstrijd (datum, ploeg1id, ploeg2id, uitslagploeg1, uitslagploeg2)
                      VALUES (@datum, @ploeg1id, @ploeg2id, @uitslagploeg1, @uitslagploeg2)";

            var parameters = new
            {
                datum = wedstrijd.Datum,
                ploeg1id = wedstrijd.Ploeg1.Id,
                ploeg2id = wedstrijd.Ploeg2.Id,
                uitslagploeg1 = wedstrijd.UitslagPloeg1,
                uitslagploeg2 = wedstrijd.UitslagPloeg2
            };

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, parameters);

            return affectedRows == 1;
        }

        public bool VerwijderenWedstrijd(int id)
        {
            string sql = @"DELETE FROM Wedstrijd WHERE id = @id";

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, new { id });

            return affectedRows >= 1;
        }

        public bool WijzigenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"UPDATE Wedstrijd
                        SET datum = @datum,
                            ploeg1id = @ploeg1id,
                            ploeg2id = @ploeg2id,
                            uitslagploeg1 = @uitslagploeg1,
                            uitslagploeg2 = @uitslagploeg2
                        WHERE id = @wedstrijdid";

            var parameters = new
            {
                wedstrijdid = wedstrijd.Id,
                datum = wedstrijd.Datum,
                ploeg1id = wedstrijd.Ploeg1.Id,
                ploeg2id = wedstrijd.Ploeg2.Id,
                uitslagploeg1 = wedstrijd.UitslagPloeg1,
                uitslagploeg2 = wedstrijd.UitslagPloeg2
            };

            using IDbConnection db = new SqlConnection(ConnectionString);
            var affectedRows = db.Execute(sql, parameters);

            return affectedRows == 1;

        }
    }
}
