using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Villa_Project.Models;

namespace Villa_Project.ViewComponents.Index
{
    public class _SelectFeaturedViewComponentPartial:ViewComponent
    {
        private readonly HttpClient client = new HttpClient();

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await client.GetAsync("http://localhost:5018/api/Featured");

            var models = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var featureds = JsonSerializer.Deserialize<List<Featured>>(models, options);
            var featured = featureds.FirstOrDefault();
            return View(featured); 

            
        }
    }
}
