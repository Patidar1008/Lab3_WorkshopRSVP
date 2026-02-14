using Microsoft.AspNetCore.Mvc;
using Lab3_WorkshopRSVP.Models;

namespace Lab3_WorkshopRSVP.Controllers
{
    public class WorkshopsController : Controller
    {
        private static readonly List<Rsvp> _registrations = new();

        // GET: /Workshops
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Workshops/RsvpForm
        [HttpGet]
        public IActionResult RsvpForm()
        {
            var model = new Rsvp
            {
                WorkshopTitle = "Routing Basics"
            };
            return View(model);
        }

        // POST: /Workshops/Confirm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirm(Rsvp model)
        {
            if (!ModelState.IsValid)
            {
                return View("RsvpForm", model);
            }

            _registrations.Add(model);

            ViewData["Message"] = $"Thanks for registering, {model.FullName}!";

            return View(model);
        }

        // GET: /Workshops/Registrations
        public IActionResult Registrations()
        {
            return View(_registrations);
        }
    }
}
