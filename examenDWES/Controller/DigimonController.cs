using examenDWES.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;
using Formatting = Newtonsoft.Json.Formatting;

namespace examenDWES.Controller
{
    public class DigimonController
    {

        HttpClient client = new HttpClient();
        public async Task<Digimon?> GetDigimonAsync(string name)
        {
            try
            {
                var url = $"https://digi-api.com/api/v1/digimon/{name.ToLower()}";
                var response = await client.GetAsync(url);

                string stringJson = await response.Content.ReadAsStringAsync();

                var objectJson = JsonConvert.SerializeObject(JObject.Parse(stringJson), Formatting.Indented);

                Digimon json = JsonConvert.DeserializeObject<Digimon>(stringJson);
                Console.WriteLine(json);
               
                return json;
            }
            catch
            {
                return null;
            }
        }
    }
}
