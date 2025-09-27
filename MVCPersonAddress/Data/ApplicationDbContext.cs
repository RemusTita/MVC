using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCAppLibrary.Models;

namespace MVCPersonAddress.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MVCAppLibrary.Models.PersonModel> PersonModel { get; set; } = default!;
        public DbSet<MVCAppLibrary.Models.AddressModel> AddressModel { get; set; } = default!;
    }
}