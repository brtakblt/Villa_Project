using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Villa_Project.Models;

namespace Villa_Project.ViewComponents.Index
{
    public class _SelectVideoViewViewComponentPartial : ViewComponent
    {
        private readonly HttpClient client = new HttpClient();

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var response = await client.GetAsync("http://localhost:5018/api/VideoView");
            var models = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

           
            var videoViews = JsonSerializer.Deserialize<List<VideoView>>(models, options);

           
            var videoView = videoViews?.FirstOrDefault();

            return View(videoView);
        }
    }
}
