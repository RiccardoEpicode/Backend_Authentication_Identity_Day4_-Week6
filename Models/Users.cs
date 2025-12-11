using Microsoft.AspNetCore.Identity;

namespace Day_3___Authentication.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
