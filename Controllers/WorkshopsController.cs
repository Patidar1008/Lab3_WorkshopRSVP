using Microsoft.AspNetCore.Mvc;
using Lab3_WorkshopRSVP.Data;
using Lab3_WorkshopRSVP.Models;
using System.Linq;

namespace Lab3_WorkshopRSVP.Controllers
{
    public class WorkshopsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkshopsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Rsvp rsvp)
        {
            if (ModelState.IsValid)
            {
                return View("Thanks", rsvp);
            }

            return View(rsvp);
        }

        public IActionResult Registrations()
        {
            var registrations = _context.Rsvps.ToList();
            return View(registrations);
        }
    }
}
