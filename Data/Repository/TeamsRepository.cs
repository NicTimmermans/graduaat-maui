using System.Diagnostics;
using System.Text.Json;

namespace ITC2Wedstrijd.Data
{
    public class TeamsRepository : BaseRepository, ITeamsRepository
    {
        public async Task<IEnumerable<Team>> TeamsOphalen(string url)
        {
            IEnumerable<Team> result = new List<Team>();

            HttpClient client = new HttpClient();
            JsonSerializerOptions serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            Uri uri = new Uri(url);
            try
            {
                HttpResponseMessage response = await client.GetAsync(uri);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(content);
                    var root = doc.RootElement;
                    var teamsElement = root.GetProperty("teams");

                    result = JsonSerializer.Deserialize<List<Team>>(teamsElement.GetRawText(), serializerOptions);

                    if (result == null)
                    {
                        result = new List<Team>();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(@"\tERROR {0}", ex.Message);
            }

            return result;
        }
    }
}
