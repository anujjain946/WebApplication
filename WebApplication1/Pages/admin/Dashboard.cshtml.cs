using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        public string? Username { get; set; }

        public IActionResult OnGet()
        {
            
            //HttpContext.Session.Clear();
            Username = HttpContext.Session.GetString("AdminUsername");

            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/admin/Index");
            }

            return Page();
        }
    }
}
