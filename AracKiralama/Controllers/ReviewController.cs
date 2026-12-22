using AracKiralama.Models;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Controllers
{
    [Authorize(Roles = "Admin,Calisan")]
    public class ReviewController : Controller
    {
        private readonly AppDbContext _context;
        private readonly INotyfService _notyf;

        public ReviewController(AppDbContext context, INotyfService notyf)
        {
            _context = context;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _context.Reviews.ToListAsync();
            await _context.Brands.LoadAsync();
            await _context.Cars.LoadAsync();
            await _context.Users.LoadAsync();
            await _context.Rentals.LoadAsync();
            reviews = reviews.OrderByDescending(v => v.Created).ToList();
            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            review.IsActive = !review.IsActive;
            review.Updated = DateTime.Now;
            await _context.SaveChangesAsync();
            _notyf.Success(review.IsActive ? "Yorum yayına alındı." : "Yorum gizlendi.");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            _notyf.Success("Yorum silindi.");
            return RedirectToAction("Index");
        }
    }
}
