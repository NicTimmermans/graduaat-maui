
using System.Collections.Generic;
using Microsoft.Maui.Controls.Shapes;

namespace ITC2Wedstrijd.Data
{
    public class PloegRepository : BaseRepository, IPloegRepository
    {
        public IEnumerable<Ploeg> PloegOphalen()
        {
            
            string sql = @"SELECT P.*, C.*, CL.*, S.* 
                            FROM Ploeg P
                            INNER JOIN Categorie C ON P.categorieid = C.id
                            INNER JOIN Club CL ON P.clubid = CL.id
                            INNER JOIN Sport S ON P.sportid = S.id
                            Order by P.naam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Ploegen = db.Query<Ploeg, Categorie, Club, Sport, Ploeg>(
                sql,
                (Ploeg, Categorie, Club, Sport) =>
                {
                    Ploeg.Categorie = Categorie;
                    Ploeg.Club = Club;
                    Ploeg.Sport = Sport;
                    return Ploeg;
                }, splitOn: "id");
                
                return Ploegen;

            }
        }

        public bool ToevoegenPloeg(Ploeg ploeg)
        {
               string sql = @"INSERT INTO Ploeg (naam, categorieid, clubid, sportid)
                  VALUES (@naam, @categorieid, @clubid, @sportid)";

               var parameters = new
               {
                   naam = ploeg.Naam,
                   categorieid = ploeg.Categorie.Id,
                   clubid = ploeg.Club.Id,
                   sportid = ploeg.Sport.Id
               };

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql, parameters);

               return affectedRows == 1;
            }

        public bool VerwijderenPloeg(int id)
        {
                string sql = @"DELETE FROM SpelerPloeg WHERE ploegid = @id;
                                DELETE FROM Ploeg WHERE id = @id";

                 using IDbConnection db = new SqlConnection(ConnectionString);
                 var affectedRows = db.Execute(sql, new { id });

                 return affectedRows >= 1;

        }

        public bool WijzigenPloeg(Ploeg ploeg)
        {
               string sql = @"UPDATE Ploeg
                              SET naam = @naam,
                                  categorieid = @categorieid,
                                  clubid = @clubid,
                                  sportid = @sportid
                              WHERE id = @id";

               var parameters = new
               {
                   id = ploeg.Id,
                   naam = ploeg.Naam,
                   categorieid = ploeg.CategorieId,
                   clubid = ploeg.ClubId,
                   sportid = ploeg.SportId
               };

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql, parameters);

               return affectedRows == 1;

        }
    }
}