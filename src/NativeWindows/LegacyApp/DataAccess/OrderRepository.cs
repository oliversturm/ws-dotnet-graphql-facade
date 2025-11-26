using System;
using System.Data;
using System.Data.SqlClient;

namespace LegacyApp.DataAccess
{
    public static class OrderRepository
    {
        public static DataTable GetAll()
        {
            const string sql =
                @"SELECT o.OrderId, o.CustomerId, c.Name AS CustomerName,
                         o.OrderDate, o.Status, o.TotalAmount, o.ShippingAddress, o.Notes
                  FROM [Order] o
                  INNER JOIN Customer c ON o.CustomerId = c.CustomerId
                  ORDER BY o.OrderDate DESC";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataTable GetByCustomer(int customerId)
        {
            const string sql =
                @"SELECT o.OrderId, o.CustomerId, c.Name AS CustomerName,
                         o.OrderDate, o.Status, o.TotalAmount, o.ShippingAddress, o.Notes
                  FROM [Order] o
                  INNER JOIN Customer c ON o.CustomerId = c.CustomerId
                  WHERE o.CustomerId = @CustomerId
                  ORDER BY o.OrderDate DESC";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@CustomerId", customerId));
        }

        public static DataRow GetById(int orderId)
        {
            const string sql =
                @"SELECT o.OrderId, o.CustomerId, c.Name AS CustomerName,
                         o.OrderDate, o.Status, o.TotalAmount, o.ShippingAddress, o.Notes
                  FROM [Order] o
                  INNER JOIN Customer c ON o.CustomerId = c.CustomerId
                  WHERE o.OrderId = @OrderId";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@OrderId", orderId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int Insert(
            int customerId,
            DateTime orderDate,
            string status,
            string shippingAddress,
            string notes
        )
        {
            const string sql =
                @"INSERT INTO [Order] (CustomerId, OrderDate, Status, TotalAmount, ShippingAddress, Notes)
                  VALUES (@CustomerId, @OrderDate, @Status, 0, @ShippingAddress, @Notes);
                  SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@OrderDate", orderDate),
                new SqlParameter("@Status", status),
                new SqlParameter("@ShippingAddress", (object)shippingAddress ?? DBNull.Value),
                new SqlParameter("@Notes", (object)notes ?? DBNull.Value)
            );

            return Convert.ToInt32(result);
        }

        public static void Update(
            int orderId,
            int customerId,
            DateTime orderDate,
            string status,
            string shippingAddress,
            string notes
        )
        {
            const string sql =
                @"UPDATE [Order]
                  SET CustomerId = @CustomerId, OrderDate = @OrderDate, Status = @Status,
                      ShippingAddress = @ShippingAddress, Notes = @Notes
                  WHERE OrderId = @OrderId";

            DatabaseHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@OrderId", orderId),
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@OrderDate", orderDate),
                new SqlParameter("@Status", status),
                new SqlParameter("@ShippingAddress", (object)shippingAddress ?? DBNull.Value),
                new SqlParameter("@Notes", (object)notes ?? DBNull.Value)
            );
        }

        public static void UpdateTotalAmount(int orderId)
        {
            const string sql =
                @"UPDATE [Order]
                  SET TotalAmount = (SELECT ISNULL(SUM(LineTotal), 0) FROM OrderLine WHERE OrderId = @OrderId)
                  WHERE OrderId = @OrderId";

            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@OrderId", orderId));
        }

        public static void Delete(int orderId)
        {
            const string sql = "DELETE FROM [Order] WHERE OrderId = @OrderId";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@OrderId", orderId));
        }

        // OrderLine operations
        public static DataTable GetOrderLines(int orderId)
        {
            const string sql =
                @"SELECT ol.OrderLineId, ol.OrderId, ol.ProductId, p.Name AS ProductName,
                         ol.Quantity, ol.UnitPrice, ol.LineTotal
                  FROM OrderLine ol
                  INNER JOIN Product p ON ol.ProductId = p.ProductId
                  WHERE ol.OrderId = @OrderId
                  ORDER BY ol.OrderLineId";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@OrderId", orderId));
        }

        public static int InsertOrderLine(
            int orderId,
            int productId,
            int quantity,
            decimal unitPrice
        )
        {
            const string sql =
                @"INSERT INTO OrderLine (OrderId, ProductId, Quantity, UnitPrice)
                  VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice);
                  SELECT SCOPE_IDENTITY();";

            var result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter("@OrderId", orderId),
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@UnitPrice", unitPrice)
            );

            UpdateTotalAmount(orderId);

            return Convert.ToInt32(result);
        }

        public static void UpdateOrderLine(
            int orderLineId,
            int productId,
            int quantity,
            decimal unitPrice
        )
        {
            const string sql =
                @"UPDATE OrderLine
                  SET ProductId = @ProductId, Quantity = @Quantity, UnitPrice = @UnitPrice
                  WHERE OrderLineId = @OrderLineId";

            DatabaseHelper.ExecuteNonQuery(
                sql,
                new SqlParameter("@OrderLineId", orderLineId),
                new SqlParameter("@ProductId", productId),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@UnitPrice", unitPrice)
            );

            // Get OrderId to update total
            var orderId = DatabaseHelper.ExecuteScalar(
                "SELECT OrderId FROM OrderLine WHERE OrderLineId = @OrderLineId",
                new SqlParameter("@OrderLineId", orderLineId)
            );

            if (orderId != null)
            {
                UpdateTotalAmount(Convert.ToInt32(orderId));
            }
        }

        public static void DeleteOrderLine(int orderLineId)
        {
            // Get OrderId before deletion
            var orderId = DatabaseHelper.ExecuteScalar(
                "SELECT OrderId FROM OrderLine WHERE OrderLineId = @OrderLineId",
                new SqlParameter("@OrderLineId", orderLineId)
            );

            const string sql = "DELETE FROM OrderLine WHERE OrderLineId = @OrderLineId";
            DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@OrderLineId", orderLineId));

            if (orderId != null)
            {
                UpdateTotalAmount(Convert.ToInt32(orderId));
            }
        }
    }
}
