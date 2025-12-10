using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;


namespace WebApplication1.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _context;

        public UsersModel(AppDbContext context)
        {
            _context = context;  // Database connect
        }


        public List<AdminUsers> UsersList { get; set; } = new();


        /// <summary>
        /// public string? Username { get; set; }
        /// </summary>
        /// <returns></returns>

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/admin/Index");
            }
            // 👉 Fetch all rows from AdminUsers table
            //UsersList = _context.AdminUsers.ToList();
            UsersList = _context.AdminUsers.OrderByDescending(x => x.Id).ToList();
            return Page();
        }
    }
}
