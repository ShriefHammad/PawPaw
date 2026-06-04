using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DAL.Data
{
    public class PawPawDbContext : IdentityDbContext<User>
    {
        public PawPawDbContext(DbContextOptions<PawPawDbContext> options)
            : base(options)
        {
        }

        // Identity subtypes (TPT)
        public DbSet<Pet_Owner> Pet_Owners => Set<Pet_Owner>();
        public DbSet<Vet> Vets => Set<Vet>();

        // Doctor feature
        public DbSet<Vet_Availability> Vet_Availabilities => Set<Vet_Availability>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Vet_Rating> Vet_Ratings => Set<Vet_Rating>();

        // Pets
        public DbSet<Pet> Pets => Set<Pet>();

        // Marketplace
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Animal_Type> Animal_Types => Set<Animal_Type>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Product_Like> Product_Likes => Set<Product_Like>();
        public DbSet<Product_Save> Product_Saves => Set<Product_Save>();
        public DbSet<Basket> Baskets => Set<Basket>();
        public DbSet<Order> Orders => Set<Order>();

        // Social Media
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Post_Like> Post_Likes => Set<Post_Like>();
        public DbSet<Comment_Like> Comment_Likes => Set<Comment_Like>();
        public DbSet<Post_Save> Post_Saves => Set<Post_Save>();
        public DbSet<StrayPet> StrayPets { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
