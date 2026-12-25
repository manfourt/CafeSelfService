using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CafeSelfService.Interfaces.Repository;
using Npgsql;

namespace CafeSelfService.DAL.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly CafeDbContext db;

        public AccountRepository(CafeDbContext context)
        {
            db = context;
        }

        public bool Register(string login, string name, string password)
        {
            byte[] hash = HashPassword(login, password);
            return db.Database.ExecuteSqlCommand(
                @"INSERT INTO public.tableuser
                  (login, name, passwordhash1, passwordhash2, type, bonusbalance)
                  VALUES (@login, @name, @first, @second, 0, 0)
                  ON CONFLICT (login) DO NOTHING",
                new NpgsqlParameter("login", login),
                new NpgsqlParameter("name", name),
                new NpgsqlParameter("first", BitConverter.ToInt64(hash, 0)),
                new NpgsqlParameter("second", BitConverter.ToInt64(hash, 8))) == 1;
        }

        public short? GetRole(string login)
        {
            return db.Database.SqlQuery<short?>(
                "SELECT type FROM public.tableuser WHERE login = @login",
                new NpgsqlParameter("login", login)).SingleOrDefault();
        }

        public bool TryDebitBonus(string login, decimal amount)
        {
            return db.Database.ExecuteSqlCommand(
                "UPDATE public.tableuser SET bonusbalance = bonusbalance - @bonus WHERE login = @login AND type = 0 AND bonusbalance >= @bonus",
                new NpgsqlParameter("bonus", amount), new NpgsqlParameter("login", login)) == 1;
        }

        public bool TryCreditBonus(string login, decimal amount)
        {
            if (amount <= 0m)
            {
                return false;
            }

            return db.Database.ExecuteSqlCommand(
                "UPDATE public.tableuser SET bonusbalance = COALESCE(bonusbalance, 0) + @bonus WHERE login = @login AND type = 0",
                new NpgsqlParameter("bonus", amount), new NpgsqlParameter("login", login)) == 1;
        }

        public decimal? GetBonusBalance(string login)
        {
            return db.Database.SqlQuery<decimal?>(
                "SELECT COALESCE(bonusbalance, 0) FROM public.tableuser WHERE login = @login AND type = 0",
                new NpgsqlParameter("login", login)).SingleOrDefault();
        }

#if DEBUG
        public short? GetTestAccountRole(string login)
        {
            return db.Database.SqlQuery<short?>(
                "SELECT type FROM public.tableuser WHERE login = @login AND type = 0",
                new NpgsqlParameter("login", login)).SingleOrDefault();
        }
#endif

        public short? SignIn(string login, string password)
        {
            StoredAccount account = db.Database.SqlQuery<StoredAccount>(
                @"SELECT passwordhash1 AS ""Hash1"", passwordhash2 AS ""Hash2"", type AS ""Role""
                  FROM public.tableuser WHERE login = @login",
                new NpgsqlParameter("login", login)).SingleOrDefault();

            byte[] hash = HashPassword(login, password);
            if (account == null || (account.Hash1 == 0 && account.Hash2 == 0))
            {
                return null;
            }

            long difference = (account.Hash1 ^ BitConverter.ToInt64(hash, 0))
                            | (account.Hash2 ^ BitConverter.ToInt64(hash, 8));
            return difference == 0 ? (short?)account.Role : null;
        }

        private static byte[] HashPassword(string login, string password)
        {
            // Соль формируется из логина, хеш хранится в двух BIGINT.
            byte[] salt = Encoding.UTF8.GetBytes("MaKey:password:v1:" + login);
            using (var hash = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
            {
                return hash.GetBytes(16);
            }
        }

        private class StoredAccount
        {
            public long Hash1 { get; set; }
            public long Hash2 { get; set; }
            public short Role { get; set; }
        }
    }
}
