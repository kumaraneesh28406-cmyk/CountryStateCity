using Cnt_state_city_1523.Data;
using Cnt_state_city_1523.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cnt_state_city.Controllers
{
    //public class CountryController : Controller
    //{
    //    private readonly ApplicationDbContext _context;
    //    public CountryController(ApplicationDbContext context)
    //    {
    //        _context = context;
    //    }
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }

    //    // GET ALL
    //    public IActionResult GetAll()
    //    {
    //        var data = _context.Countries.ToList();
    //        return Json(data);
    //    }

    //    // CREATE
    //    [HttpPost]
    //    public IActionResult Create(Country obj)
    //    {
    //        _context.Countries.Add(obj);
    //        _context.SaveChanges();
    //        return Json("success");
    //    }
    //    public class CountryController : Controller
    //    {
    //        private readonly ApplicationDbContext _context;
    //        public CountryController(ApplicationDbContext context)
    //        {
    //            _context = context;
    //        }

    //        public IActionResult Index()
    //        {
    //            var data = _context.Countries.ToList();
    //            return View(data);
    //        }

    //        public IActionResult Create()
    //        {
    //            return View();   // ✔ single Country
    //        }

    //        [HttpPost]
    //        public IActionResult Create(Country country)
    //        {
    //            if (!ModelState.IsValid)
    //                return View(country);

    //            _context.Countries.Add(country);
    //            _context.SaveChanges();
    //            return RedirectToAction("Index");
    //        }
    //    }

    //}

    [Authorize(Roles = "Employee")]
    public class CountryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CountryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: List all countries (for dropdown)
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _context.Countries.ToList();
            return Json(new { data = result });
        }

        //GET: Index page
        public IActionResult Index()
        {
            return View();
        }

        // GET: Create page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create country
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Country obj)
        {
            if (!ModelState.IsValid)
                return View(obj);

            _context.Countries.Add(obj);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}



