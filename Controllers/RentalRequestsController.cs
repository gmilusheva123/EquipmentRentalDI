using EquipmentRental.Attributes;
using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using EquipmentRental.Models.RentalRequest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Controllers
{
    public class RentalRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Index()
        {
            var model = await _context.RentalRequests
                .Include(r => r.User)
                .Select(r => new RentalRequestFormIndexViewModel
                {
                    Id = r.Id,
                    UserName = r.User.UserName,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.Status
                })
                .ToListAsync();

            return View(model);
        }
        [RoleAuthorize("User")]
        public async Task<IActionResult> MyRequests()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var model = await _context.RentalRequests
                .Where(r => r.UserId == userId)
                .Select(r => new RentalRequestFormIndexViewModel
                {
                    Id = r.Id,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.Status
                })
                .ToListAsync();

            return View(model);
        }


        [RoleAuthorize("Admin", "User")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.RentalRequests
                .Include(r => r.User)
                .Include(r => r.Items)
                .ThenInclude(i => i.EquipmentItem)
                .Where(r => r.Id == id)
                .Select(r => new RentalRequestFormDetailsViewModel
                {
                    Id = r.Id,
                    UserName = r.User.UserName,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Comment = r.Comment,
                    Status = r.Status,
                    Items = r.Items.Select(i => new RentalRequestItemViewModel
                    {
                        EquipmentName = i.EquipmentItem.Name,
                        Quantity = i.Quantity
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (request == null) return NotFound();

            return View(request);
        }

        [RoleAuthorize("User")]
        public IActionResult Create()
        {
            var model = new RentalRequestFormCreateViewModel
            {
                Equipment = _context.EquipmentItems
                    .Select(e => new EquipmentSelectionViewModel
                    {
                        EquipmentItemId = e.Id,
                        Name = e.Name,
                        AvailableQuantity = e.AvailableQuantity,
                        SelectedQuantity = 0
                    })
                    .ToList()
            };

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "UserName");
            return View(model);
        }

        [RoleAuthorize("User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalRequestFormCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Equipment = _context.EquipmentItems
                    .Select(e => new EquipmentSelectionViewModel
                    {
                        EquipmentItemId = e.Id,
                        Name = e.Name,
                        AvailableQuantity = e.AvailableQuantity
                    })
                    .ToList();

                ViewData["UserId"] = new SelectList(_context.Users, "Id", "UserName", model.UserId);
                return View(model);
            }

            var request = new RentalRequest
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Comment = model.Comment,
                Status = "В изчакване",
                UserId = HttpContext.Session.GetInt32("UserId").Value

            };

            _context.RentalRequests.Add(request);
            await _context.SaveChangesAsync();

            foreach (var item in model.Equipment)
            {
                if (item.SelectedQuantity > 0)
                {
                    _context.RentalRequestItems.Add(new RentalRequestItem
                    {
                        RentalRequestId = request.Id,
                        EquipmentItemId = item.EquipmentItemId,
                        Quantity = item.SelectedQuantity
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests));
        }

        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.RentalRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null) return NotFound();

            var model = new RentalRequestFormEditViewModel
            {
                Id = request.Id,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Comment = request.Comment,
                Status = request.Status,
                UserName = request.User.UserName
            };

            return View(model);
        }

        [RoleAuthorize("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RentalRequestFormEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var request = await _context.RentalRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.StartDate = model.StartDate;
            request.EndDate = model.EndDate;
            request.Comment = model.Comment;
            request.Status = model.Status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests));
        }

        [RoleAuthorize("User")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.RentalRequests
                .Include(r => r.User)
                .Where(r => r.Id == id)
                .Select(r => new RentalRequestFormDeleteViewModel
                {
                    Id = r.Id,
                    UserName = r.User.UserName,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.Status
                })
                .FirstOrDefaultAsync();

            if (request == null) return NotFound();

            return View(request);
        }

        [RoleAuthorize("User")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.RentalRequests.FindAsync(id);

            if (request != null)
            {
                _context.RentalRequests.Remove(request);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(MyRequests));
        }
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.RentalRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = "Одобрена";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.RentalRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = "Отказана";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
