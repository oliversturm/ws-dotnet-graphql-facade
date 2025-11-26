using System.Data;
using System.Data.SqlClient;

namespace LegacyApp.DataAccess
{
    public static class ProductRepository
    {
        public static DataTable GetAll()
        {
            const string sql =
                @"SELECT ProductId, Name, Description, SKU, UnitPrice, StockQuantity, Category, IsActive
                  FROM Product
                  ORDER BY Name";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataTable GetActive()
        {
            const string sql =
                @"SELECT ProductId, Name, Description, SKU, UnitPrice, StockQuantity, Category, IsActive
                  FROM Product
                  WHERE IsActive = 1
                  ORDER BY Name";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataRow GetById(int productId)
        {
            const string sql =
                @"SELECT ProductId, Name, Description, SKU, UnitPrice, StockQuantity, Category, IsActive
                  FROM Product
                  WHERE ProductId = @ProductId";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@ProductId", productId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int Insert(
            string name,
            string description,
            string sku,
            decimal unitPrice,
            int stockQuantity,
            string category,
            bool isActive
        )
        {
            const string sql =
                @"INSERT INTO Product (Name, Description, SKU, UnitPrice, StockQuantity, Category, IsActive)
                  VALUES (@Name, @Description, @SKU, @UnitPrice, @StockQuantity, @Category, @IsActive);
                  SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object)description ?? System.DBNull.Value),
                new SqlParameter("@SKU", sku),
                new SqlParameter("@UnitPrice", unitPrice),
                new SqlParameter("@StockQuantity", stockQuantity),
                new SqlParameter("@Category", (object)category ?? System.DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            );

            return System.Convert.ToInt32(result);
        }

        public static void Update(
            int productId,
            string name,
            string description,
            string sku,
            decimal unitPrice,
            int stockQuantity,
            string category,
            bool isActive
        )
        {
            const string sql =
                @"UPDATE Product
                  SET Name = @Name, Description = @Description, SKU = @SKU,
                      UnitPrice = @UnitPrice, StockQuantity = @StockQuantity,
                      Category = @Category, IsActive = @IsActive
                  WHERE ProductId = @ProductId";

            DatabaseHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object)description ?? System.DBNull.Value),
                new SqlParameter("@SKU", sku),
                new SqlParameter("@UnitPrice", unitPrice),
                new SqlParameter("@StockQuantity", stockQuantity),
                new SqlParameter("@Category", (object)category ?? System.DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            );
        }

        public static void Delete(int productId)
        {
            const string sql = "DELETE FROM Product WHERE ProductId = @ProductId";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@ProductId", productId));
        }
    }
}
