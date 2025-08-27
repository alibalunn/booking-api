using BookingManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Persistence.Contexts
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
        {

        }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingCustomer> BookingsCustomers { get; set; }
        public DbSet<BookingEmployee> BookingsEmployees { get; set; }
        public DbSet<BookingProduct> BookingsProducts { get; set; }
        public DbSet<BookingService> BookingsServices { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SaledProduct> SaledProducts { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<SystemUser> SystemUsers { get; set; }
        public DbSet<PurchasedProduct> PurchasedProducts { get; set; }
    }
}
