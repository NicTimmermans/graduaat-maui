namespace ITC2Wedstrijd.Data
{
    public class TrainerRepository : BaseRepository, ITrainerRepository
    {
        public IEnumerable<Trainer> TrainerOphalen()
        {
            string sql = @"SELECT * FROM Trainer Order by naam, voornaam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Trainer = db.Query<Trainer>(sql).ToList();
                return Trainer;
            }
        }
    }
}
