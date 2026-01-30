using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DbAppdata_controls.Data;
using DbAppdata_controls.Models;

namespace DbAppdata_controls.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        public IndexModel(AppDbContext context) => _context = context;

        [BindProperty]
        public Product ProductObj { get; set; } = new();
        public List<Product> ProductList { get; set; } = new();

        public async Task OnGetAsync() => ProductList = await _context.Products.ToListAsync();

        // INSERT & UPDATE (Edit) Logic
        public async Task<IActionResult> OnPostSaveAsync()
        {
            if (ProductObj.Id == 0) _context.Products.Add(ProductObj); // New Insert
            else _context.Entry(ProductObj).State = EntityState.Modified; // Edit/Update

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        // DELETE Logic
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null) { _context.Products.Remove(p); await _context.SaveChangesAsync(); }
            return RedirectToPage();
        }
    }
}