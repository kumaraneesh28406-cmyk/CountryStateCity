using Cnt_state_city_1523.Data;
using Cnt_state_city_1523.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cnt_state_city.Controllers
{
    [Authorize(Roles = "Employee")]
    public class StateController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: State Index
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.States
                .Include(s => s.Country)
                .Select(s => new
                {
                    name = s.Name,
                    country = s.Country.Name
                })
                .ToList();

            return Json(new { data = data }); // DataTables format
        }




        // GET: State Create page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create State via form or AJAX
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public IActionResult Create(State obj)
        {
            if (!ModelState.IsValid)
                return View(obj);

            _context.States.Add(obj);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }




        // GET: For AJAX cascading dropdown
        //public IActionResult GetAll(int countryId)
        //{
        //    var data = _context.States
        //        .Where(x => x.CountryId == countryId)
        //        .ToList();
        //    return Json(data);
        //}

    }
}

