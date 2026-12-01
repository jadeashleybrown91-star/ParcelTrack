using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParcelTrack.Data;
using ParcelTrack.Models;
using ParcelTrack.Services;

namespace ParcelTrack.Controllers
{
    public class ParcelsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly DeliveryFeeCalculator _calculator;

        public ParcelsController(AppDbContext context, DeliveryFeeCalculator calculator)
        {
            _context = context;
            _calculator = calculator;
        }

        // GET: Parcels
        public async Task<IActionResult> Index()
        {
            var parcels = await _context.Parcels
                .Include(p => p.Branch)
                .ToListAsync();
            return View(parcels);
        }

        // GET: Parcels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var parcel = await _context.Parcels
                .Include(p => p.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (parcel == null) return NotFound();
            return View(parcel);
        }

        // GET: Parcels/Create
        public IActionResult Create()
        {
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name");
            return View();
        }

        // POST: Parcels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Parcel parcel)
        {
            if (ModelState.IsValid)
            {
                // FIX: Status must be In Transit, not empty
                if (string.IsNullOrEmpty(parcel.Status))
                    parcel.Status = "In Transit";

                // FIX: Fixes the double to decimal error
                parcel.DeliveryFee = _calculator.CalculateFee((decimal)parcel.WeightKg, parcel.Branch != null ? parcel.Branch.Parish : "");

                _context.Add(parcel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", parcel.BranchId);
            return View(parcel);
        }

        // GET: Parcels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var parcel = await _context.Parcels.FindAsync(id);
            if (parcel == null) return NotFound();

            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", parcel.BranchId);
            return View(parcel);
        }

        // POST: Parcels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Parcel parcel)
        {
            if (id != parcel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Recalculate fee when weight or distance change
                    parcel.DeliveryFee = _calculator.CalculateFee((decimal)parcel.WeightKg,parcel.Branch!=null? parcel.Branch.Parish : "" );

                    _context.Update(parcel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Parcels.Any(e => e.Id == parcel.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BranchId"] = new SelectList(_context.Branches, "Id", "Name", parcel.BranchId);
            return View(parcel);
        }

        // GET: Parcels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var parcel = await _context.Parcels
                .Include(p => p.Branch)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (parcel == null) return NotFound();
            return View(parcel);
        }

        // POST: Parcels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var parcel = await _context.Parcels.FindAsync(id);
            if (parcel != null)
            {
                _context.Parcels.Remove(parcel);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}






