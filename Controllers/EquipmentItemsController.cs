using EquipmentRental.Attributes;
using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using EquipmentRental.Models.EquipmentItem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Controllers
{
    [RoleAuthorize("Admin", "User")] 
    public class EquipmentItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EquipmentItems
        public async Task<IActionResult> Index()
        {
            var model = await _context.EquipmentItems
                .Select(e => new EquipmentItemFormIndexViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Condition = e.Condition,
                    AvailableQuantity = e.AvailableQuantity,
                    ImageUrl = e.ImageUrl
                })
                .ToListAsync();

            return View(model);
        }

        // GET: EquipmentItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.EquipmentItems
                .Where(e => e.Id == id)
                .Select(e => new EquipmentItemFormDetailsViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    Condition = e.Condition,
                    AvailableQuantity = e.AvailableQuantity,
                    ImageUrl = e.ImageUrl
                })
                .FirstOrDefaultAsync();

            if (item == null) return NotFound();

            return View(item);
        }

        // GET: EquipmentItems/Create
        [RoleAuthorize("Admin")]
        public IActionResult Create()
        {
            return View(new EquipmentItemFormCreateViewModel());
        }

        // POST: EquipmentItems/Create
        [RoleAuthorize("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EquipmentItemFormCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var item = new EquipmentItem
            {
                Name = model.Name,
                Description = model.Description,
                AvailableQuantity = model.AvailableQuantity,
                ImageUrl = model.ImageUrl,
                Condition = model.Condition
            };

            _context.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: EquipmentItems/Edit/5
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();

            var model = new EquipmentItemFormEditViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                AvailableQuantity = item.AvailableQuantity,
                ImageUrl = item.ImageUrl,
                Condition = item.Condition
            };

            return View(model);
        }

        // POST: EquipmentItems/Edit/5
        [RoleAuthorize("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EquipmentItemFormEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var item = await _context.EquipmentItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Name = model.Name;
            item.Description = model.Description;
            item.AvailableQuantity = model.AvailableQuantity;
            item.ImageUrl = model.ImageUrl;
            item.Condition = model.Condition;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: EquipmentItems/Delete/5
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.EquipmentItems
                .Where(e => e.Id == id)
                .Select(e => new EquipmentItemFormDeleteViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Condition = e.Condition,
                    AvailableQuantity = e.AvailableQuantity
                })
                .FirstOrDefaultAsync();

            if (item == null) return NotFound();

            return View(item);
        }

        // POST: EquipmentItems/Delete/5
        [RoleAuthorize("Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.EquipmentItems.FindAsync(id);

            if (item != null)
            {
                _context.EquipmentItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
