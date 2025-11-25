using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace examenDWES.Model
{
    public class Digimon
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("types")]
        public List<DigimonType> Types { get; set; } = new();
        [JsonPropertyName("levels")]
        public List<Digimonlevel> Levels { get; set; } = new();

    }
    public class DigimonType
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("type")]
       public string Type { get; set; }

    }
    public class Digimonlevel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("level")]
        public string Level { get; set; }

    }
    public class SavedItem
    {
        public string Name { get; set; } = "";
        public int Id { get; set; }
        public string Type { get; set; } = "";
        public int Level { get; set; }
    }
}
