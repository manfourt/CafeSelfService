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
        public DbSet<tabledishingredient> DishIngredients { get; set; }
        public DbSet<tableingredient> Ingredients { get; set; }
        public DbSet<tablecoupon> Coupons { get; set; }
        public DbSet<tablecoupondish> CouponDishes { get; set; }
        public DbSet<tableuser> Users { get; set; }
        public DbSet<tablediscount> Discounts { get; set; }
        public DbSet<tableorderitemingredient> OrderItemIngredients { get; set; }

        protected override void OnModelCreating(DbModelBuilder builder)
        {
            builder.HasDefaultSchema("public");

            var order = builder.Entity<tableorder>();
            order.ToTable("tableorder", "public");
            order.HasKey(o => o.id);
            order.Property(o => o.totalamount).HasPrecision(10, 2);
            order.Property(o => o.discountamount).HasPrecision(10, 2);
            order.HasRequired(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => new { o.customer, o.customer_type })
                .WillCascadeOnDelete(false);
            order.HasOptional(o => o.Coupon)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.id_coupon)
                .WillCascadeOnDelete(false);

            var orderItem = builder.Entity<tableorderitem>();
            orderItem.ToTable("tableorderitem", "public");
            orderItem.HasKey(i => i.id);
            orderItem.Property(i => i.price).HasPrecision(10, 2);
            orderItem.HasRequired(i => i.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.id_order)
                .WillCascadeOnDelete(true);
            orderItem.HasRequired(i => i.Dish)
                .WithMany(d => d.OrderItems)
                .HasForeignKey(i => i.id_dish)
                .WillCascadeOnDelete(false);

            var payment = builder.Entity<tablepayment>();
            payment.ToTable("tablepayment", "public");
            payment.HasKey(p => p.id);
            payment.Property(p => p.amount).HasPrecision(10, 2);
            payment.HasRequired(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.id_order)
                .WillCascadeOnDelete(true);

            var user = builder.Entity<tableuser>();
            user.ToTable("tableuser", "public");
            user.HasKey(u => new { u.login, u.type });
            user.Property(u => u.login).HasColumnName("login").HasMaxLength(50).IsRequired();
            user.Property(u => u.name).HasColumnName("name").HasMaxLength(100);
            user.Property(u => u.phone1).HasColumnName("phone1");
            user.Property(u => u.phone2).HasColumnName("phone2");
            user.Property(u => u.type).HasColumnName("type");
            user.Property(u => u.bonusbalance).HasColumnName("bonusbalance").HasPrecision(10, 2);

            var discount = builder.Entity<tablediscount>();
            discount.ToTable("tablediscount", "public");
            discount.HasKey(d => d.customer);
            discount.Property(d => d.customer).HasColumnName("customer").HasMaxLength(50).IsRequired();
            discount.Property(d => d.customer_type).HasColumnName("customer_type");
            discount.Property(d => d.percent).HasColumnName("percent").HasPrecision(5, 2);
            discount.HasRequired(d => d.User)
                .WithMany(u => u.Discounts)
                .HasForeignKey(d => new { d.customer, d.customer_type })
                .WillCascadeOnDelete(false);

            var dish = builder.Entity<tabledish>();
            dish.ToTable("tabledish", "public");
            dish.HasKey(d => d.id);
            dish.Property(d => d.id).HasColumnName("id");
            dish.Property(d => d.name).HasColumnName("name").IsRequired().HasMaxLength(100);
            dish.Property(d => d.price).HasColumnName("price").HasPrecision(10, 2);
            dish.Property(d => d.description).HasColumnName("description");
            dish.Property(d => d.category).HasColumnName("category").IsRequired().HasMaxLength(50);

            var dishIngredient = builder.Entity<tabledishingredient>();
            dishIngredient.ToTable("tabledishingredient", "public");
            dishIngredient.HasKey(i => new { i.id_dish, i.name_ingredient });
            dishIngredient.Property(i => i.id_dish).HasColumnName("id_dish");
            dishIngredient.Property(i => i.name_ingredient).HasColumnName("name_ingredient").IsRequired();
            dishIngredient.Property(i => i.quantity).HasColumnName("quantity").HasPrecision(10, 3);
            dishIngredient.HasRequired(i => i.Dish)
                .WithMany(d => d.Ingredients)
                .HasForeignKey(i => i.id_dish)
                .WillCascadeOnDelete(true);
            dishIngredient.HasRequired(i => i.Ingredient)
                .WithMany(i => i.Dishes)
                .HasForeignKey(i => i.name_ingredient)
                .WillCascadeOnDelete(false);

            var ingredient = builder.Entity<tableingredient>();
            ingredient.ToTable("tableingredient", "public");
            ingredient.HasKey(i => i.name);
            ingredient.Property(i => i.name).HasColumnName("name").IsRequired();
            ingredient.Property(i => i.unit).HasColumnName("unit").IsRequired().HasMaxLength(10);
            ingredient.Property(i => i.priceperunit).HasColumnName("priceperunit").HasPrecision(10, 2);

            var coupon = builder.Entity<tablecoupon>();
            coupon.ToTable("tablecoupon", "public");
            coupon.HasKey(c => c.id);
            coupon.Property(c => c.fixedprice).HasColumnName("fixedprice").HasPrecision(10, 2);
            coupon.Property(c => c.validuntil).HasColumnName("validuntil");

            var couponDish = builder.Entity<tablecoupondish>();
            couponDish.ToTable("tablecoupondish", "public");
            couponDish.HasKey(item => new { item.id_coupon, item.id_dish });
            couponDish.Property(item => item.id_coupon).HasColumnName("id_coupon");
            couponDish.Property(item => item.id_dish).HasColumnName("id_dish");
            couponDish.HasRequired(item => item.Coupon)
                .WithMany(c => c.Dishes)
                .HasForeignKey(item => item.id_coupon)
                .WillCascadeOnDelete(true);
            couponDish.HasRequired(item => item.Dish)
                .WithMany(d => d.CouponItems)
                .HasForeignKey(item => item.id_dish)
                .WillCascadeOnDelete(false);

            var snapshot = builder.Entity<tableorderitemingredient>();
            snapshot.ToTable("tableorderitemingredient", "public");
            snapshot.HasKey(item => new { item.id_order_item, item.name_ingredient });
            snapshot.Property(item => item.id_order_item).HasColumnName("id_order_item");
            snapshot.Property(item => item.name_ingredient).HasColumnName("name_ingredient").IsRequired();
            snapshot.Property(item => item.quantity).HasColumnName("quantity").HasPrecision(10, 3);
            snapshot.HasRequired(item => item.OrderItem)
                .WithMany(i => i.Ingredients)
                .HasForeignKey(item => item.id_order_item)
                .WillCascadeOnDelete(true);
            snapshot.HasRequired(item => item.Ingredient)
                .WithMany(i => i.OrderItemIngredients)
                .HasForeignKey(item => item.name_ingredient)
                .WillCascadeOnDelete(false);
        }
    }
}
