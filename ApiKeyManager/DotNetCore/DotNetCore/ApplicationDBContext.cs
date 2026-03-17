using DotNetCore.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetCore
{
    public class ApplicationDBContext: IdentityDbContext<IdentityUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        public DbSet<MUser> MUsers { get; set; }
        public DbSet<Apikey> Apikeys { get; set; }
        public DbSet<LoginViewModel> loginViewModels { get; set; }  
        public DbSet<RegisterViewModel> registerViewModels { get; set; }
        public DbSet<Application> applications { get; set; }

        public DbSet<ValidateApiKeyRequest> validateApiKeyRequests { get; set; }

        public DbSet<ValidateApiKeyResponse> validateApiKeyResponses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Server=VISHAL\\SQLEXPRESS;Database=DotNetCoreDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
