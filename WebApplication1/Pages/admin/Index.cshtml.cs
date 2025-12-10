using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace WebApplication1.Pages.Admin
{
    //public class LoginModel : PageModel
	public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet() { }

        public IActionResult OnPost()
        {
            var user = _context.AdminUsers
                .FirstOrDefault(u => u.Username == Username && u.Password == Password);

            if (user != null)
            {
                // Store in session
                HttpContext.Session.SetInt32("Id", user.Id);
                HttpContext.Session.SetString("AdminUsername", user.Username);

                return RedirectToPage("/admin/Dashboard");
            }

            ErrorMessage = "Invalid username or password";
            return Page();
        }
    }
}