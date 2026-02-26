using Cnt_state_city_1523.Data;
using Cnt_state_city_1523.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cnt_state_city.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAll()
        {
            var list = _context.Employees
                .Include(e => e.City)
                .ThenInclude(c => c.State)
                .ThenInclude(s => s.Country)
                .ToList();

            return Json(new { data = list });
        }

        // ================= CREATE / EDIT (UPSERT - GET) =================
        public IActionResult Upsert(int? id)
        {
            // Country dropdown
            ViewBag.CountryList = _context.Countries.ToList();

            Employee emp = new Employee();

            // ===== CREATE =====
            if (id == null || id == 0)
            {
                return View(emp);
            }

            // ===== EDIT =====
            var e = _context.Employees
      .Include(e => e.City)
          .ThenInclude(c => c.State)
              .ThenInclude(s => s.Country)
      .FirstOrDefault(e => e.Id == id);


            // ===== SAFE DROPDOWN PRE-SELECT =====
            if (e!.City != null)
            {
                e.StateId = e.City!.StateId;

                if (e.City.State != null)
                {
                    e.CountryId = e.City.State.CountryId;
                }
            }

            return View(e);
        }


        // ================= CREATE / EDIT (UPSERT - POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CountryList = _context.Countries.ToList();
                return View(emp);
            }

            if (emp.Id == 0)
            {
                _context.Employees.Add(emp); // CREATE
            }
            else
            {
                var empDb = _context.Employees.Find(emp.Id);
                if (empDb == null)
                    return NotFound();

                empDb.Name = emp.Name;
                empDb.Address = emp.Address;
                empDb.Email = emp.Email;
                empDb.PhoneNumber = emp.PhoneNumber;
                empDb.Issubscribe = emp.Issubscribe;
                empDb.Gender = emp.Gender;
                empDb.CityId = emp.CityId; // IMPORTANT
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ================= DETAILS =================
        public IActionResult Details(int id)
        {
            var emp = _context.Employees
                .Include(e => e.City)
                .ThenInclude(c => c.State)
                .ThenInclude(s => s.Country)
                .FirstOrDefault(e => e.Id == id);

            if (emp == null)
                return NotFound();

            return View(emp);
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null)
                return NotFound();

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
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
    }
}

