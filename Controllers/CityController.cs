//using Cnt_state_city.Data;
//using Cnt_state_city.Models;
//using Microsoft.AspNetCore.Mvc;

//namespace Cnt_state_city.Controllers
//{

//        public class CityController : Controller
//        {
//            private readonly ApplicationDbContext _context;
//            public CityController(ApplicationDbContext context)
//            {
//                _context = context;
//            }

//            public IActionResult GetAll(int stateId)
//            {
//                var data = _context.Cities
//                    .Where(x => x.StateId == stateId)
//                    .ToList();
//                return Json(data);
//            }

//            [HttpPost]
//            public IActionResult Create(City obj)
//            {
//                _context.Cities.Add(obj);
//                _context.SaveChanges();
//                return Json("success");
//            }
//        }


//    }
using Cnt_state_city_1523.Data;
using Cnt_state_city_1523.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cnt_state_city.Controllers
{
    [Authorize(Roles = "Employee")]
    public class CityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CityController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: City list
        //public IActionResult Index()
        //{
        //    var data = _context.Cities
        //        .Include(c => c.State)
        //        .ThenInclude(s => s.Country)
        //        .ToList();

        //    return View(data);
        //}

        // GET: Create page
        public IActionResult Index()
        {
            return View();
        }

        // GET: For State → City dropdown
        [HttpGet]
        public IActionResult GetAll()
        {
            var cities = _context.Cities
                .Include(c => c.State)
                .ThenInclude(s => s.Country)
                .ToList();

            return Json(new { data = cities });
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create city (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(City obj)
        {
            if (!ModelState.IsValid)
                return Json("error");

            _context.Cities.Add(obj);
            _context.SaveChanges();
            return Json("success");
        }


    }
}



