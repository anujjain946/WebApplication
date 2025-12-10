using System.ComponentModel.DataAnnotations;
namespace WebApplication1.Models
{
    /*public class AdminUsers
    {
        public int Id { get; set; }

        public string ?FName { get; set; }
        public string ?LName { get; set; }

        public int RoleId { get; set; }

        public string ?Contact { get; set; }
        public string ?EmailId { get; set; }
        public string ?Address { get; set; }

        public int Status { get; set; }  // 1=Active, 0=Inactive

        public string ?Username { get; set; }
        public string ?Password { get; set; }
        public string ?PasswordHash { get; set; }

        public string ?Token { get; set; }
        public DateTime? ExpireToken { get; set; }

        public DateTime AddDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public int? AddedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsEmailVerified { get; set; }
        public DateTime? LastLogin { get; set; }

        public string ?ProfileImage { get; set; }
    }*/

    public class AdminUsers
    {
        public int Id { get; set; }

        public string? FName { get; set; }
        public string? LName { get; set; }

        public int RoleId { get; set; }

        public string? Contact { get; set; }
        public string? EmailId { get; set; }
        public string? Address { get; set; }

        public int Status { get; set; } = 1;  // Default Active

        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? PasswordHash { get; set; }

        public string? Token { get; set; }
        public DateTime? ExpireToken { get; set; }

        public DateTime AddDate { get; set; }   // Will be set automatically
        public DateTime? UpdateDate { get; set; }

        public int? AddedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public bool IsEmailVerified { get; set; }
        public DateTime? LastLogin { get; set; }

        public string? ProfileImage { get; set; }
    }

}
