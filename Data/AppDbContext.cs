using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Hero> Heros { get; set; }
        public DbSet<Additionaloffers> Additionaloffers { get; set; }
        public DbSet<BestSellers> BestSellers { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Offers> Offers { get; set; }
        public DbSet<ProductOffers> ProductOffers { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Sliders> Sliders { get; set; }
        public DbSet<Sliders2> Allproducts { get; set; }
        
    }
}

