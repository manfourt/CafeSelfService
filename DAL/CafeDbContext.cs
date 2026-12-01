using System.Data.Entity;
using CafeSelfService.DomainModel;

namespace CafeSelfService.DAL
{
    // Контекст EF6 для базы данных MaKey.
    public class CafeDbContext : DbContext
    {
        static CafeDbContext()
        {
            // База уже создана, поэтому отключаем автоматическую инициализацию.
            Database.SetInitializer<CafeDbContext>(null);
        }

        public CafeDbContext(string connectionName) : base("name=" + connectionName)
        {
        }

        public DbSet<tableorder> Orders { get; set; }
        public DbSet<tableorderitem> OrderItems { get; set; }
        public DbSet<tablepayment> Payments { get; set; }
        public DbSet<tabledish> Dishes { get; set; }

        protected override void OnModelCreating(DbModelBuilder builder)
        {
            builder.HasDefaultSchema("public");

            var order = builder.Entity<tableorder>();
            order.ToTable("tableorder", "public");
            order.HasKey(o => o.id);
            order.Property(o => o.totalamount).HasPrecision(10, 2);
            order.Property(o => o.discountamount).HasPrecision(10, 2);

            var orderItem = builder.Entity<tableorderitem>();
            orderItem.ToTable("tableorderitem", "public");
            orderItem.HasKey(i => i.id);
            orderItem.Property(i => i.price).HasPrecision(10, 2);

            var payment = builder.Entity<tablepayment>();
            payment.ToTable("tablepayment", "public");
            payment.HasKey(p => p.id);
            payment.Property(p => p.amount).HasPrecision(10, 2);

            var dish = builder.Entity<tabledish>();
            dish.ToTable("tabledish", "public");
            dish.HasKey(d => d.id);
            dish.Property(d => d.id).HasColumnName("id");
            dish.Property(d => d.name).HasColumnName("name").IsRequired().HasMaxLength(100);
            dish.Property(d => d.price).HasColumnName("price").HasPrecision(10, 2);
            dish.Property(d => d.description).HasColumnName("description");
            dish.Property(d => d.category).HasColumnName("category").IsRequired().HasMaxLength(50);
        }
    }
}
