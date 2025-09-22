using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using KortenBroeken.Models;

namespace KortenBroeken.Controllers
{
    public class KorteBroekController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KorteBroekController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/KorteBroek")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("/KorteBroek/Weer")]
        public async Task<IActionResult> Weer()
        {
            var client = _httpClientFactory.CreateClient();
            // Replace with your actual API key and city
            var response = await client.GetAsync("http://api.weatherapi.com/v1/current.json?key=8c79b5244f8e499cb49124849251009&q=Eindhoven");
            if (!response.IsSuccessStatusCode)
                return View(model: "Weather data not available.");

            var json = await response.Content.ReadAsStringAsync();
            var weather = JsonDocument.Parse(json);
            var temp = weather.RootElement.GetProperty("current").GetProperty("temp_c").GetDecimal();
            var rainChance = weather.RootElement.GetProperty("current").GetProperty("precip_mm").GetDecimal();

            var model = new WeerViewModel();
            if (rainChance >= 50)
            {
                model.Message = $"Het is nu {temp}°C met {rainChance}% kans op regen. Geen korte broek vandaag te veel regen.";
                model.ImageUrl = "/images/korte_broek_regen.png";
            }
            else if (temp < 20)
            {
                model.Message = $"Het is nu {temp}°C met {rainChance}% kans op regen. Geen korte broek vandaag te koud";
                model.ImageUrl = "/images/korte_broek_koud.webp";
            }
            else
            {
                model.Message = $"Het is nu {temp}°C met {rainChance}% kans op regen. perfect weer voor een korte broek";
                model.ImageUrl = "/images/korte_broek_goed.png";
            }
            return View(model);

        }
    }
}
