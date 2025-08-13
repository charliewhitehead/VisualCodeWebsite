using System.Text.Json.Serialization;
using System.Text.Json;


//added folder and class
//wrote the code to match the products.json file
namespace firstLab.WebSite.Models
{
    public class Product
    {
        public string? Id { get; set; }
        public string? Maker { get; set; }

        [JsonPropertyName("img")]
        public string? Image { get; set; }
        public string? Url { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int[]? Ratings { get; set; }

        public override string ToString() => JsonSerializer.Serialize<Product>(this);
    }
}
