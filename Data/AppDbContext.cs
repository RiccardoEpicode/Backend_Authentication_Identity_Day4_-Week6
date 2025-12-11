using Day_3___Authentication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Day_3___Authentication.Data
{
    public class AppDbContext : IdentityDbContext <Users>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
