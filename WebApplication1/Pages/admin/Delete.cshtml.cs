using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        public AdminUsers User { get; set; }

        public void OnGet(int id)
        {
            User = _context.AdminUsers.Find(id);
        }

        public IActionResult OnPost(int id)
        {
            var user = _context.AdminUsers.Find(id);
            _context.AdminUsers.Remove(user);
            _context.SaveChanges();

            return RedirectToPage("/admin/Users");
        }
    }
}
