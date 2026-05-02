using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProjecteMP09.Models;

namespace ProjecteMP09.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClient;

        public HomeController(IHttpClientFactory httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClient.CreateClient();
            var response = await client.GetStringAsync("https://official-joke-api.appspot.com/random_joke");
            var joke = JsonConvert.DeserializeObject<JokeModel>(response);
            return View(joke);
        }
    }
}