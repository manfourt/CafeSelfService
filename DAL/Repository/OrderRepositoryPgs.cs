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
            return new CustomerBenefitsDto { BonusBalance = bonus };
        }

        public DateTime GetDatabaseTime()
        {
            return db.Database.SqlQuery<DateTime>("SELECT LOCALTIMESTAMP").Single();
        }

        public List<DishPurchaseStatsDto> GetDishPurchaseStats(string login, DateTime from, DateTime to)
        {
            return db.Database.SqlQuery<DishPurchaseStatsDto>(
                @"SELECT oi.id_dish AS ""DishId"",
                         d.name AS ""DishName"",
                         COUNT(DISTINCT o.id)::int AS ""OrderCount"",
                         SUM(oi.quantity)::int AS ""Quantity"",
                         MAX(o.datetime) AS ""LastPurchasedAt""
                  FROM public.tableorder o
                  JOIN public.tableorderitem oi ON oi.id_order = o.id
                  JOIN public.tabledish d ON d.id = oi.id_dish
                  WHERE o.customer = @login
                    AND o.customer_type = 0
                    AND o.status IN (1, 3, 4, 5)
                    AND o.datetime >= @from
                    AND o.datetime <= @to
                  GROUP BY oi.id_dish, d.name
                  ORDER BY COUNT(DISTINCT o.id) DESC, SUM(oi.quantity) DESC, MAX(o.datetime) DESC, oi.id_dish ASC",
                new NpgsqlParameter("login", login),
                new NpgsqlParameter("from", from),
                new NpgsqlParameter("to", to)).ToList();
        }

        public decimal GetRevenue(DateTime from, DateTime toExclusive)
        {
            return db.Database.SqlQuery<decimal>(
                @"SELECT COALESCE(SUM(o.totalamount), 0)
                  FROM public.tableorder o
                  WHERE o.status IN (1, 3, 4, 5)
                    AND o.datetime >= @from
                    AND o.datetime < @toExclusive",
                new NpgsqlParameter("from", from),
                new NpgsqlParameter("toExclusive", toExclusive)).Single();
        }

        public List<DishPopularityDto> GetDishPopularity(DateTime from, DateTime toExclusive, int limit)
        {
            return db.Database.SqlQuery<DishPopularityDto>(
                @"SELECT d.id AS ""DishId"",
                         d.name AS ""DishName"",
                         SUM(oi.quantity)::int AS ""QuantitySold""
                  FROM public.tableorder o
                  JOIN public.tableorderitem oi ON oi.id_order = o.id
                  JOIN public.tabledish d ON d.id = oi.id_dish
                  WHERE o.status IN (1, 3, 4, 5)
                    AND o.datetime >= @from
                    AND o.datetime < @toExclusive
                  GROUP BY d.id, d.name
                  ORDER BY SUM(oi.quantity) DESC, d.name ASC
                  LIMIT @limit",
                new NpgsqlParameter("from", from),
                new NpgsqlParameter("toExclusive", toExclusive),
                new NpgsqlParameter("limit", limit)).ToList();
        }

        public List<WeekdayOrdersDto> GetWeekdayOrders(DateTime from, DateTime toExclusive)
        {
            return db.Database.SqlQuery<WeekdayOrdersDto>(
                @"SELECT EXTRACT(ISODOW FROM o.datetime)::int AS ""DayNumber"",
                         COUNT(*)::int AS ""OrdersCount""
                  FROM public.tableorder o
                  WHERE o.status IN (1, 3, 4, 5)
                    AND o.datetime >= @from
                    AND o.datetime < @toExclusive
                  GROUP BY EXTRACT(ISODOW FROM o.datetime)
                  ORDER BY EXTRACT(ISODOW FROM o.datetime)",
                new NpgsqlParameter("from", from),
                new NpgsqlParameter("toExclusive", toExclusive)).ToList();
        }

        public List<tableorder> GetPaidOrdersForAdministrator()
        {
            return db.Database.SqlQuery<tableorder>(
                @"SELECT o.id, o.customer, o.customer_type, o.id_coupon, o.datetime, o.status, o.totalamount, o.discountamount
                  FROM public.tableorder o
                  WHERE o.status IN (1, 3, 4, 5)
                  ORDER BY o.id DESC").ToList();
        }

        public bool TryChangeOrderStatus(int id, OrderStatusDto expected, OrderStatusDto next)
        {
            return db.Database.ExecuteSqlCommand(
                @"UPDATE public.tableorder SET status = @next
                  WHERE id = @id AND status = @expected",
                new NpgsqlParameter("next", (short)next),
                new NpgsqlParameter("id", id),
                new NpgsqlParameter("expected", (short)expected)) == 1;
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
