using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Cnt_state_city_1523.Models;
using Cnt_state_city_1523.Data;
using System.Linq;

namespace Cnt_state_city.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // Ab yahan se data aa sakta hai
            return View();
        }

        //api for country dropdown(ajax call)
        public IActionResult loadallcountries()
        {
            var countries = _context.Countries
                .Select(c => new
                {
                    c.Id,
                    c.Name
                })
                .ToList();

            return Json(countries);
        }
        public IActionResult LoadStateByCountryId(int countryId)
        {
            var states = _context.States
                .Where(s => s.CountryId == countryId)
                .Select(s => new
                {
                    s.Id,
                    s.Name
                }).ToList();

            return Json(states);
        }

        public IActionResult LoadCityByStateId(int stateId)
        {
            var cities = _context.Cities
                .Where(c => c.StateId == stateId)
                .Select(c => new
                {
                    c.Id,
                    c.Name
                }).ToList();

            return Json(cities);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}

