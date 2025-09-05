using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Villa_Project.Models;

namespace Villa_Project.ViewComponents.Index
{
    public class _SelectPropertiesViewComponentPartial:ViewComponent
    {

        private readonly HttpClient client = new HttpClient();

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await client.GetAsync("http://localhost:5018/api/BestDeal");

            var models = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            List<Properties> properties = JsonSerializer.Deserialize<List<Properties>>(models, options);

            

            return View(properties);
        }
    }
}
