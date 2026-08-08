using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConferenceCheckInApp.Models;
using ConferenceCheckInApp.Repositories;

namespace ConferenceCheckInApp.Controllers
{
    [Authorize]
    public class AttendeeController : Controller
    {
        private readonly IAttendeeVisitRepository _repository;

        public AttendeeController(IAttendeeVisitRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            var list = string.IsNullOrEmpty(searchString)
                ? _repository.GetAll()
                : _repository.Search(searchString);

            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AttendeeVisit attendee)
        {
            if (!ModelState.IsValid) return View(attendee);

            _repository.Add(attendee);
            TempData["Success"] = "Attendee checked in successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var attendee = _repository.GetById(id);
            if (attendee == null) return NotFound();
            return View(attendee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(AttendeeVisit attendee)
        {
            if (!ModelState.IsValid) return View(attendee);

            _repository.Update(attendee);
            TempData["Success"] = "Attendee details updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var attendee = _repository.GetById(id);
            if (attendee == null) return NotFound();
            return View(attendee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut(int id)
        {
            _repository.CheckOut(id);
            TempData["Success"] = "Attendee checked out.";
            return RedirectToAction(nameof(Index));
        }
    }
}