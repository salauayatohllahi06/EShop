
using EShop.Data;
using EShop.Models;
using EShop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EShop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class FlashSaleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FlashSaleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // NIGERIA TIME ZONE
        private static TimeZoneInfo LagosTimeZone =>
            TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows()
                    ? "W. Central Africa Standard Time"
                    : "Africa/Lagos"
            );

        // Convert Nigeria local time to UTC before saving to PostgreSQL.
        private static DateTime LagosLocalToUtc(DateTime value)
        {
            var localTime = DateTime.SpecifyKind(
                value,
                DateTimeKind.Unspecified
            );

            return TimeZoneInfo.ConvertTimeToUtc(
                localTime,
                LagosTimeZone
            );
        }

        // Convert UTC from PostgreSQL to Nigeria local time for forms.
        private static DateTime UtcToLagos(DateTime value)
        {
            var utcTime = DateTime.SpecifyKind(
                value,
                DateTimeKind.Utc
            );

            return TimeZoneInfo.ConvertTimeFromUtc(
                utcTime,
                LagosTimeZone
            );
        }

        // ADMIN DASHBOARD
        public async Task<IActionResult> Index()
        {
            var sale = await _context.FlashSales
                .Include(f => f.Items)
                .ThenInclude(i => i.Product)
                .OrderByDescending(f => f.Id)
                .FirstOrDefaultAsync();

            return View(sale);
        }

        // CREATE SALE - GET
        public async Task<IActionResult> Create()
        {
            await LoadProductsAsync();

            return View(new FlashSaleViewModel
            {
                StartDate = UtcToLagos(DateTime.UtcNow),
                EndDate = UtcToLagos(DateTime.UtcNow.AddDays(7))
            });
        }

        // CREATE SALE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FlashSaleViewModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError(
                    nameof(model.EndDate),
                    "End date must be after the start date."
                );
            }

            var productIds = new[]
            {
                model.Product1Id,
                model.Product2Id,
                model.Product3Id,
                model.Product4Id
            }
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .ToList();

            if (productIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.Product1Id),
                    "Select at least one product."
                );
            }

            if (productIds.Distinct().Count() != productIds.Count)
            {
                ModelState.AddModelError(
                    "",
                    "You cannot select the same product more than once."
                );
            }

            var existingIds = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync();

            if (existingIds.Count != productIds.Count)
            {
                ModelState.AddModelError(
                    "",
                    "One or more selected products are invalid."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                return View(model);
            }

            // Deactivate previous active sales.
            var previousSales = await _context.FlashSales
                .Where(f => f.IsActive)
                .ToListAsync();

            foreach (var previousSale in previousSales)
            {
                previousSale.IsActive = false;
            }

            var sale = new FlashSale
            {
                Title = model.Title,

                // Convert Nigeria time to UTC before saving.
                StartDate = LagosLocalToUtc(model.StartDate),
                EndDate = LagosLocalToUtc(model.EndDate),

                IsActive = true
            };

            var selectedProducts = new[]
            {
                (model.Product1Id, model.Discount1),
                (model.Product2Id, model.Discount2),
                (model.Product3Id, model.Discount3),
                (model.Product4Id, model.Discount4)
            };

            foreach (var item in selectedProducts)
            {
                if (item.Item1.HasValue)
                {
                    sale.Items.Add(new FlashSaleItem
                    {
                        ProductId = item.Item1.Value,
                        DiscountPercentage = item.Item2
                    });
                }
            }

            _context.FlashSales.Add(sale);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Flash sale created successfully!";

            return RedirectToAction(nameof(Index));
        }

        // EDIT SALE - GET
        public async Task<IActionResult> Edit(int id)
        {
            var sale = await _context.FlashSales
                .Include(f => f.Items)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (sale == null)
                return NotFound();

            await LoadProductsAsync();

            var model = new FlashSaleViewModel
            {
                Title = sale.Title,

                // Display stored UTC dates as Nigeria local time.
                StartDate = UtcToLagos(sale.StartDate),
                EndDate = UtcToLagos(sale.EndDate)
            };

            var items = sale.Items.ToList();

            if (items.Count > 0)
            {
                model.Product1Id = items[0].ProductId;
                model.Discount1 = items[0].DiscountPercentage;
            }

            if (items.Count > 1)
            {
                model.Product2Id = items[1].ProductId;
                model.Discount2 = items[1].DiscountPercentage;
            }

            if (items.Count > 2)
            {
                model.Product3Id = items[2].ProductId;
                model.Discount3 = items[2].DiscountPercentage;
            }

            if (items.Count > 3)
            {
                model.Product4Id = items[3].ProductId;
                model.Discount4 = items[3].DiscountPercentage;
            }

            return View(model);
        }

        // EDIT SALE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FlashSaleViewModel model)
        {
            var sale = await _context.FlashSales
                .Include(f => f.Items)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (sale == null)
                return NotFound();

            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError(
                    nameof(model.EndDate),
                    "End date must be after the start date."
                );
            }

            var selectedProducts = new[]
            {
                (model.Product1Id, model.Discount1),
                (model.Product2Id, model.Discount2),
                (model.Product3Id, model.Discount3),
                (model.Product4Id, model.Discount4)
            };

            var productIds = selectedProducts
                .Where(x => x.Item1.HasValue)
                .Select(x => x.Item1!.Value)
                .ToList();

            if (productIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(model.Product1Id),
                    "Select at least one product."
                );
            }

            if (productIds.Distinct().Count() != productIds.Count)
            {
                ModelState.AddModelError(
                    "",
                    "You cannot select the same product more than once."
                );
            }

            var existingIds = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToListAsync();

            if (existingIds.Count != productIds.Count)
            {
                ModelState.AddModelError(
                    "",
                    "One or more selected products are invalid."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                return View(model);
            }

            sale.Title = model.Title;

            // Convert Nigeria time to UTC before saving.
            sale.StartDate = LagosLocalToUtc(model.StartDate);
            sale.EndDate = LagosLocalToUtc(model.EndDate);

            _context.FlashSaleItems.RemoveRange(sale.Items);

            foreach (var item in selectedProducts)
            {
                if (item.Item1.HasValue)
                {
                    sale.Items.Add(new FlashSaleItem
                    {
                        ProductId = item.Item1.Value,
                        DiscountPercentage = item.Item2
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Flash sale updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // ACTIVATE / DEACTIVATE SALE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var sale = await _context.FlashSales
                .FirstOrDefaultAsync(f => f.Id == id);

            if (sale == null)
                return NotFound();

            sale.IsActive = !sale.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = sale.IsActive
                ? "Flash sale activated successfully!"
                : "Flash sale deactivated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // DELETE SALE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await _context.FlashSales
                .Include(f => f.Items)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (sale == null)
                return NotFound();

            _context.FlashSales.Remove(sale);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Flash sale deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // LOAD PRODUCTS FOR DROPDOWNS
        private async Task LoadProductsAsync()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

            ViewBag.Products = new SelectList(
                products,
                "Id",
                "Name"
            );
        }
    }
}
