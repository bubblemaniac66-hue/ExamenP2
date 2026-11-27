using System.Threading.Tasks;
using System.Web.Mvc;
using ExamenP2.Models;
using ExamenP2.Services;

namespace ExamenP2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClimaService _climaService = new ClimaService();

        // GET: /Home/Index?lat=51.5&lon=-0.1
        public async Task<ActionResult> Index(double lat = 51.5, double lon = -0.1)
        {
            RespuestaClima clima = await _climaService.GetCurrentAsync(lat, lon);
            return View(clima);
        }
    }
}