using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Admin
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AdminUsers User { get; set; }

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/admin/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/admin/Index");
            }

            /* User.AddDate = DateTime.Now;
              _context.AdminUsers.Add(User);
              _context.SaveChanges();*/
            User.PasswordHash = User.Password;
            User.AddDate = DateTime.Now;     // FIX
            User.IsEmailVerified = false;    // default
            User.Status = 1;                 // active
            User.AddedBy = 1;                // example admin user


            // OPTIONAL: Prevent duplicate Username
            if (!string.IsNullOrEmpty(User.Username))
            {
                if (_context.AdminUsers.Any(x => x.Username == User.Username))
                {
                    ModelState.AddModelError("User.Username", "Username already exists.");
                    return Page();
                }
            }

            _context.AdminUsers.Add(User);

            await _context.SaveChangesAsync();
            return RedirectToPage("/admin/Users");
        }
    }
}
