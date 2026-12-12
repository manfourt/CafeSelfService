using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CafeSelfService.DomainModel;
using CafeSelfService.DTO;
using CafeSelfService.Interfaces.Repository;
using Npgsql;

namespace CafeSelfService.DAL.Repository
{
    // Репозиторий для работы с таблицей tableorder.
    public class OrderRepositoryPgs : IOrderRepository
    {
        private readonly CafeDbContext db;

        public OrderRepositoryPgs(CafeDbContext context)
        {
            db = context;
        }

        public List<tableorder> GetList()
        {
            return db.Orders.OrderBy(o => o.id).ToList();
        }

        public tableorder GetItem(int id)
        {
            return db.Orders.Find(id);
        }

        public void Create(tableorder item)
        {
            db.Orders.Add(item);
        }

        public void Update(tableorder item)
        {
            db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            tableorder item = db.Orders.Find(id);
            if (item != null)
            {
                db.Orders.Remove(item);
            }
        }

        public CustomerBenefitsDto GetCustomerBenefits(string login)
        {
            decimal bonus = db.Database.SqlQuery<decimal>(
                "SELECT coalesce(bonusbalance, 0) FROM public.tableuser WHERE login = @login",
                new NpgsqlParameter("login", login)).Single();
            decimal percent = db.Database.SqlQuery<decimal>(
                "SELECT percent FROM public.tablediscount WHERE customer = @login",
                new NpgsqlParameter("login", login)).SingleOrDefault();
            return new CustomerBenefitsDto { DiscountPercent = percent, BonusBalance = bonus };
        }

        public DateTime GetDatabaseTime()
        {
            return db.Database.SqlQuery<DateTime>("SELECT LOCALTIMESTAMP").Single();
        }

        public List<tableorder> GetPaidOrdersForAdministrator(string administratorLogin)
        {
            return db.Database.SqlQuery<tableorder>(
                @"SELECT o.id, o.customer, o.customer_type, o.id_coupon, o.datetime, o.status, o.totalamount, o.discountamount
                  FROM public.tableorder o
                  WHERE o.status IN (1, 3, 4, 5)
                    AND EXISTS (SELECT 1 FROM public.tableuser WHERE login = @login AND type = 1)
                  ORDER BY o.id DESC",
                new NpgsqlParameter("login", administratorLogin)).ToList();
        }

        public bool TryChangeOrderStatus(string administratorLogin, int id, OrderStatusDto expected, OrderStatusDto next)
        {
            return db.Database.ExecuteSqlCommand(
                @"UPDATE public.tableorder SET status = @next
                  WHERE id = @id AND status = @expected
                    AND EXISTS (SELECT 1 FROM public.tableuser WHERE login = @login AND type = 1)",
                new NpgsqlParameter("next", (short)next),
                new NpgsqlParameter("id", id),
                new NpgsqlParameter("expected", (short)expected),
                new NpgsqlParameter("login", administratorLogin)) == 1;
        }

        public void SaveOrderItemIngredients(int orderItemId, IEnumerable<OrderIngredientDto> ingredients)
        {
            if (ingredients == null)
            {
                return;
            }

            foreach (OrderIngredientDto ingredient in ingredients)
            {
                db.Database.ExecuteSqlCommand(
                    @"INSERT INTO public.tableorderitemingredient (id_order_item, name_ingredient, quantity)
                      VALUES (@item, @name, @quantity)",
                    new NpgsqlParameter("item", orderItemId),
                    new NpgsqlParameter("name", ingredient.Name),
                    new NpgsqlParameter("quantity", ingredient.Quantity));
            }
        }
    }
}
