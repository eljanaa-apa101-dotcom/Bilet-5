using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Steak_House.Areas.Admin.ViewModels.CategoryVM;
using Steak_House.Data;
using Steak_House.Models;

namespace Steak_House.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChefController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ChefController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var chefs = await _context.Chefs
                .Select(p => new GetAllChefsVM
                {
                    ID = p.Id,
                    Name = p.Name,
                    Image = p.Image
                })
                .ToListAsync();

            return View(chefs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateChefsVM request)
        {
            if (!ModelState.IsValid)
                return View(request);

            if (request.Image == null || !request.Image.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("Image", "Invalid image format");
                return View(request);
            }

            if (request.Image.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Image", "Maximum 2MB allowed");
                return View(request);
            }

            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid() + Path.GetExtension(request.Image.FileName);
            string path = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream);
            }

            Chefs chef = new()
            {
                Name = request.Name,
                Description = request.Description,
                Image = fileName
            };

            await _context.Chefs.AddAsync(chef);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();

            var chef = await _context.Chefs.FindAsync(id);
            if (chef == null) return NotFound();

            var vm = new UpdateChefsVM
            {
                ID = chef.Id,
                Name = chef.Name,
                Description = chef.Description,
                ExistingImage = chef.Image
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateChefsVM request)
        {
            if (id != request.ID) return BadRequest();

            var chef = await _context.Chefs.FindAsync(request.ID);
            if (chef == null) return NotFound();

            if (!ModelState.IsValid)
            {
                request.ExistingImage = chef.Image;
                return View(request);
            }

            if (request.Image != null)
            {
                if (!request.Image.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("Image", "Invalid image format");
                    request.ExistingImage = chef.Image;
                    return View(request);
                }

                if (request.Image.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("Image", "Maximum 2MB allowed");
                    request.ExistingImage = chef.Image;
                    return View(request);
                }

                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                if (!string.IsNullOrEmpty(chef.Image))
                {
                    string oldPath = Path.Combine(uploadsFolder, chef.Image);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string fileName = Guid.NewGuid() + Path.GetExtension(request.Image.FileName);
                string newPath = Path.Combine(uploadsFolder, fileName);
                using (var fs = new FileStream(newPath, FileMode.Create))
                {
                    await request.Image.CopyToAsync(fs);
                }

                chef.Image = fileName;
            }

            chef.Name = request.Name;
            chef.Description = request.Description;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var chef = await _context.Chefs.FindAsync(id);
            if (chef == null) return NotFound();

            var vm = new DetailChefsVM
            {
                ID = chef.Id,
                Name = chef.Name,
                Description = chef.Description,
                Image = chef.Image
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var chef = await _context.Chefs.FindAsync(id);
            if (chef == null) return NotFound();

            if (!string.IsNullOrEmpty(chef.Image))
            {
                string path = Path.Combine(_env.WebRootPath, "uploads", chef.Image);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Chefs.Remove(chef);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
