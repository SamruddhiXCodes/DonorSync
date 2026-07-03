using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BloodDonorFinder.Data;
using BloodDonorFinder.Models;

namespace BloodDonorFinder.Controllers
{
    public class DonorController : Controller
    {
        private readonly AppDbContext _context;

        public DonorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Donors.ToListAsync());
        }

        public IActionResult Search()
        {
            ViewBag.BloodGroups = new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(string bloodGroup, string city)
        {
            ViewBag.BloodGroups = new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            ViewBag.SearchedGroup = bloodGroup;
            ViewBag.SearchedCity = city;

            var exactMatches = await _context.Donors
                .Where(d => d.BloodGroup == bloodGroup
                            && d.City.ToLower() == city.ToLower()
                            && d.IsAvailable)
                .ToListAsync();

            if (exactMatches.Any())
            {
                ViewBag.IsFallback = false;
                return View("SearchResults", exactMatches);
            }

            var compatibleGroups = GetCompatibleDonorGroups(bloodGroup);
            var fallbackMatches = await _context.Donors
                .Where(d => compatibleGroups.Contains(d.BloodGroup)
                            && d.City.ToLower() == city.ToLower()
                            && d.IsAvailable)
                .ToListAsync();

            ViewBag.IsFallback = true;
            return View("SearchResults", fallbackMatches);
        }

        private List<string> GetCompatibleDonorGroups(string requestedGroup)
        {
            var compatibility = new Dictionary<string, List<string>>
            {
                { "A+",  new List<string> { "A+", "A-", "O+", "O-" } },
                { "A-",  new List<string> { "A-", "O-" } },
                { "B+",  new List<string> { "B+", "B-", "O+", "O-" } },
                { "B-",  new List<string> { "B-", "O-" } },
                { "AB+", new List<string> { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" } },
                { "AB-", new List<string> { "A-", "B-", "AB-", "O-" } },
                { "O+",  new List<string> { "O+", "O-" } },
                { "O-",  new List<string> { "O-" } }
            };

            return compatibility.ContainsKey(requestedGroup) ? compatibility[requestedGroup] : new List<string>();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,BloodGroup,City,ContactNumber,IsAvailable,LastDonationDate")] Donor donor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(donor);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FindAsync(id);
            if (donor == null) return NotFound();

            return View(donor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BloodGroup,City,ContactNumber,IsAvailable,LastDonationDate")] Donor donor)
        {
            if (id != donor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(donor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(donor);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FirstOrDefaultAsync(m => m.Id == id);
            if (donor == null) return NotFound();

            return View(donor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor != null)
            {
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FirstOrDefaultAsync(m => m.Id == id);
            if (donor == null) return NotFound();

            return View(donor);
        }
    }
}
