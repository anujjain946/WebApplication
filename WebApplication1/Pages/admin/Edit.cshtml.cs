using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;



namespace WebApplication1.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AdminUsers User { get; set; }

        // Load user data in form
        public IActionResult OnGet(int id)
        {
            var username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/admin/Index");
            }

            User = _context.AdminUsers.Find(id);

            if (User == null)
                return RedirectToPage("/admin/Users");

            return Page();
        }

        // Update user data
        public IActionResult OnPost()
        {
            var username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/admin/Index");
            }

            if (!ModelState.IsValid)
                return Page();

            //User.AddDate = DateTime.Now;
            User.UpdateDate = DateTime.Now;
            User.IsEmailVerified = false;    // default
            User.Status = 1;                 // active
            User.AddedBy = 1;
            _context.AdminUsers.Update(User);
            //_context.SaveChanges();
            return RedirectToPage("/admin/Users");
        }
    }
}
