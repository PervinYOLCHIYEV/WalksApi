using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TestWalks.Data
{
    public class TestWalksAuthDbContext : IdentityDbContext
    {
        public TestWalksAuthDbContext(DbContextOptions<TestWalksAuthDbContext> options) : base(options) //Because we have 2 different DbContext we need to pass  as generic DbContextOptions<T> options for not getting error
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var readerId = "fdb5e081-85cf-48d8-bc0b-5ad9b1b7e6de";
            var writerId = "8b710566-78a6-4912-bbf2-bb898d5cb6a9";
            var roles = new List<IdentityRole>()
            {
                new IdentityRole()
                {
                    Id = readerId,
                    ConcurrencyStamp = readerId,   
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper()
                },
                new IdentityRole()
                {
                   Id = writerId,
                    ConcurrencyStamp = writerId,
                   Name = "Writer",
                   NormalizedName = "Writer".ToUpper(),
               }
            };

           modelBuilder.Entity<IdentityRole>().HasData(roles);
        }

    }

}
