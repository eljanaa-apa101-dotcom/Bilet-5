using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Steak_House.Data;
using Steak_House.Areas.Admin.ViewModels.CategoryVM;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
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

}
