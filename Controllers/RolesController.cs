using EquipmentRental.Attributes;
using EquipmentRental.Data;
using EquipmentRental.Data.Models;
using EquipmentRental.Models.Role;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Controllers
{
    [RoleAuthorize("Admin")]
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Roles
        public async Task<IActionResult> Index()
        {
            var model = await _context.Roles
                .Select(r => new RoleFormIndexViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                })
                .ToListAsync();

            return View(model);
        }

        // GET: Roles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var model = await _context.Roles
                .Where(r => r.Id == id)
                .Select(r => new RoleFormDetailsViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                })
                .FirstOrDefaultAsync();

            if (model == null) return NotFound();

            return View(model);
        }

        // GET: Roles/Create
        public IActionResult Create()
        {
            return View(new RoleFormCreateViewModel());
        }

        // POST: Roles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoleFormCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var role = new Role
            {
                Name = model.Name
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Roles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            var model = new RoleFormEditViewModel
            {
                Id = role.Id,
                Name = role.Name
            };

            return View(model);
        }

        // POST: Roles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoleFormEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();

            role.Name = model.Name;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Roles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var model = await _context.Roles
                .Where(r => r.Id == id)
                .Select(r => new RoleFormDeleteViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                })
                .FirstOrDefaultAsync();

            if (model == null) return NotFound();

            return View(model);
        }

        // POST: Roles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role != null)
            {
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
