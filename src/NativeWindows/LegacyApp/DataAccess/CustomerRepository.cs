using System.Data;
using System.Data.SqlClient;

namespace LegacyApp.DataAccess
{
    public static class CustomerRepository
    {
        public static DataTable GetAll()
        {
            const string sql =
                @"SELECT CustomerId, Name, Email, Phone, Address, City, Country, CreatedDate
                  FROM Customer
                  ORDER BY Name";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataRow GetById(int customerId)
        {
            const string sql =
                @"SELECT CustomerId, Name, Email, Phone, Address, City, Country, CreatedDate
                  FROM Customer
                  WHERE CustomerId = @CustomerId";
            var dt = DatabaseHelper.ExecuteQuery(
                sql,
                new SqlParameter("@CustomerId", customerId)
            );
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int Insert(
            string name,
            string email,
            string phone,
            string address,
            string city,
            string country
        )
        {
            const string sql =
                @"INSERT INTO Customer (Name, Email, Phone, Address, City, Country)
                  VALUES (@Name, @Email, @Phone, @Address, @City, @Country);
                  SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", (object)phone ?? System.DBNull.Value),
                new SqlParameter("@Address", (object)address ?? System.DBNull.Value),
                new SqlParameter("@City", (object)city ?? System.DBNull.Value),
                new SqlParameter("@Country", (object)country ?? System.DBNull.Value)
            );

            return System.Convert.ToInt32(result);
        }

        public static void Update(
            int customerId,
            string name,
            string email,
            string phone,
            string address,
            string city,
            string country
        )
        {
            const string sql =
                @"UPDATE Customer
                  SET Name = @Name, Email = @Email, Phone = @Phone,
                      Address = @Address, City = @City, Country = @Country
                  WHERE CustomerId = @CustomerId";

            DatabaseHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@Name", name),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", (object)phone ?? System.DBNull.Value),
                new SqlParameter("@Address", (object)address ?? System.DBNull.Value),
                new SqlParameter("@City", (object)city ?? System.DBNull.Value),
                new SqlParameter("@Country", (object)country ?? System.DBNull.Value)
            );
        }

        public static void Delete(int customerId)
        {
            const string sql = "DELETE FROM Customer WHERE CustomerId = @CustomerId";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@CustomerId", customerId));
        }
    }
}
