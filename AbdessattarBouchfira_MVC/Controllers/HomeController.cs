using AbdessattarBouchfira_MVC.Models;
using AbdessattarBouchfira_MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AbdessattarBouchfira_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStatistiquesService _statistiquesService;

        public HomeController(IStatistiquesService statistiquesService)
        {
            _statistiquesService = statistiquesService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
                return View();

            return View(await _statistiquesService.ObtenirStatistiquesAsync());
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
