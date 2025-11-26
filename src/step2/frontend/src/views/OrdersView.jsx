import { useState } from "react";
import { useQuery, useMutation, useSubscription } from "@apollo/client";
import { gql } from "@apollo/client";
import DataGrid from "../components/DataGrid.jsx";
import DetailPanel from "../components/DetailPanel.jsx";
import Pagination from "../components/Pagination.jsx";

const GET_ORDERS = gql`
  query GetOrders($skip: Int, $take: Int) {
    orders(skip: $skip, take: $take) {
      items {
        orderId
        customerId
        customer {
          customerId
          name
        }
        orderDate
        status
        totalAmount
        shippingAddress
        notes
      }
      pageInfo {
        hasNextPage
        hasPreviousPage
      }
      totalCount
    }
  }
`;

const GET_CUSTOMERS_LIST = gql`
  query GetCustomersList {
    customers {
      items {
        customerId
        name
      }
    }
  }
`;

const GET_PRODUCTS_LIST = gql`
  query GetProductsList {
    products {
      items {
        productId
        name
        unitPrice
      }
    }
  }
`;

const GET_ORDER_LINES = gql`
  query GetOrderLines($orderId: Int!) {
    orderLinesByOrder(orderId: $orderId) {
      items {
        orderLineId
        orderId
        productId
        product {
          productId
          name
        }
        quantity
        unitPrice
        lineTotal
      }
    }
  }
`;

// const CREATE_ORDER = gql`
//   mutation CreateOrder($input: OrderInput!) {
//     createOrder(input: $input) {
//       data {
//         orderId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const UPDATE_ORDER = gql`
//   mutation UpdateOrder($input: OrderInput!) {
//     updateOrder(input: $input) {
//       data {
//         orderId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const DELETE_ORDER = gql`
//   mutation DeleteOrder($orderId: Int!) {
//     deleteOrder(orderId: $orderId) {
//       data {
//         orderId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const CREATE_ORDER_LINE = gql`
//   mutation CreateOrderLine($input: OrderLineInput!) {
//     createOrderLine(input: $input) {
//       data {
//         orderLineId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const UPDATE_ORDER_LINE = gql`
//   mutation UpdateOrderLine($input: OrderLineInput!) {
//     updateOrderLine(input: $input) {
//       data {
//         orderLineId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const DELETE_ORDER_LINE = gql`
//   mutation DeleteOrderLine($orderLineId: Int!) {
//     deleteOrderLine(orderLineId: $orderLineId) {
//       data {
//         orderLineId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const ORDER_CHANGED = gql`
//   subscription OrderChanged {
//     orderChanged {
//       orderId
//       customerId
//       customer {
//         customerId
//         name
//       }
//       orderDate
//       status
//       totalAmount
//       shippingAddress
//       notes
//     }
//   }
// `;
//
// const ORDER_LINE_CHANGED = gql`
//   subscription OrderLineChanged {
//     orderLineChanged {
//       orderLineId
//       orderId
//       productId
//       product {
//         productId
//         name
//       }
//       quantity
//       unitPrice
//       lineTotal
//     }
//   }
// `;

const OrdersView = () => {
  const [currentPage, setCurrentPage] = useState(0);
  const [selectedOrder, setSelectedOrder] = useState(null);
  const [editOrder, setEditOrder] = useState(null);
  const [selectedLine, setSelectedLine] = useState(null);
  const [editLine, setEditLine] = useState(null);
  const pageSize = 6;

  const { loading, data: ordersData } = useQuery(GET_ORDERS, {
    variables: { skip: currentPage * pageSize, take: pageSize },
  });

  const { data: customersData } = useQuery(GET_CUSTOMERS_LIST);
  const { data: productsData } = useQuery(GET_PRODUCTS_LIST);

  const { data: linesData, loading: linesLoading } = useQuery(GET_ORDER_LINES, {
    variables: { orderId: selectedOrder?.orderId || 0 },
    skip: !selectedOrder?.orderId,
  });

  // // Subscribe to order and order line changes - Apollo will automatically update the cache
  // useSubscription(ORDER_CHANGED);
  // useSubscription(ORDER_LINE_CHANGED);

  // const [createOrder] = useMutation(CREATE_ORDER);
  // const [updateOrder] = useMutation(UPDATE_ORDER);
  // const [deleteOrder] = useMutation(DELETE_ORDER, {
  //   onCompleted: () => {
  //     setSelectedOrder(null);
  //     setEditOrder(null);
  //     setSelectedLine(null);
  //     setEditLine(null);
  //   },
  // });
  //
  // const [createOrderLine] = useMutation(CREATE_ORDER_LINE);
  // const [updateOrderLine] = useMutation(UPDATE_ORDER_LINE);
  // const [deleteOrderLine] = useMutation(DELETE_ORDER_LINE, {
  //   onCompleted: () => {
  //     setSelectedLine(null);
  //     setEditLine(null);
  //   },
  // });

  const orderColumns = [
    { key: "orderId", label: "Order ID" },
    { key: "customer", label: "Customer", render: (val) => val?.name || "" },
    {
      key: "orderDate",
      label: "Date",
      render: (val) => (val ? new Date(val).toLocaleDateString() : ""),
    },
    { key: "status", label: "Status" },
    {
      key: "totalAmount",
      label: "Total",
      render: (val) => (val != null ? `$${val.toFixed(2)}` : ""),
    },
  ];

  const lineColumns = [
    { key: "orderLineId", label: "Line ID" },
    { key: "product", label: "Product", render: (val) => val?.name },
    { key: "quantity", label: "Quantity" },
    { key: "unitPrice", label: "Price", render: (val) => `$${val.toFixed(2)}` },
    { key: "lineTotal", label: "Total", render: (val) => `$${val.toFixed(2)}` },
  ];

  const customers = customersData?.customers?.items || [];
  const customerOptions = customers.map((c) => ({
    value: c.customerId,
    label: c.name,
  }));

  const products = productsData?.products?.items || [];
  const productOptions = products.map((p) => ({
    value: p.productId,
    label: p.name,
  }));

  const orderFields = [
    { key: "orderId", label: "Order ID", readOnly: true },
    {
      key: "customerId",
      label: "Customer",
      type: "select",
      options: customerOptions,
    },
    { key: "orderDate", label: "Order Date", type: "text" },
    {
      key: "status",
      label: "Status",
      type: "select",
      options: [
        { value: "Pending", label: "Pending" },
        { value: "Processing", label: "Processing" },
        { value: "Shipped", label: "Shipped" },
        { value: "Completed", label: "Completed" },
        { value: "Cancelled", label: "Cancelled" },
      ],
    },
    { key: "totalAmount", label: "Total Amount", readOnly: true },
    { key: "shippingAddress", label: "Shipping Address", type: "textarea" },
    { key: "notes", label: "Notes", type: "textarea" },
  ];

  const lineFields = [
    { key: "orderLineId", label: "Line ID", readOnly: true },
    {
      key: "productId",
      label: "Product",
      type: "select",
      options: productOptions,
    },
    { key: "quantity", label: "Quantity", type: "number" },
    { key: "unitPrice", label: "Unit Price", type: "number", step: "0.01" },
    { key: "lineTotal", label: "Line Total", readOnly: true },
  ];

  const handleSelectOrder = (row) => {
    setSelectedOrder(row);
    setEditOrder({ ...row });
    setSelectedLine(null);
    setEditLine(null);
  };

  const handleOrderChange = (key, value) => {
    setEditOrder({ ...editOrder, [key]: value });
  };

  // const handleNewOrder = () => {
  //   setSelectedOrder(null);
  //   setEditOrder({
  //     customerId: "",
  //     orderDate: new Date().toISOString(),
  //     status: "Pending",
  //     shippingAddress: "",
  //     notes: "",
  //   });
  //   setSelectedLine(null);
  //   setEditLine(null);
  // };
  //
  // const handleSaveOrder = () => {
  //   if (!editOrder) return;
  //
  //   if (editOrder.orderId) {
  //     updateOrder({
  //       variables: {
  //         input: {
  //           orderId: editOrder.orderId,
  //           customerId: parseInt(editOrder.customerId),
  //           orderDate: editOrder.orderDate,
  //           status: editOrder.status,
  //           shippingAddress: editOrder.shippingAddress,
  //           notes: editOrder.notes,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   } else {
  //     createOrder({
  //       variables: {
  //         input: {
  //           customerId: parseInt(editOrder.customerId),
  //           orderDate: editOrder.orderDate,
  //           status: editOrder.status,
  //           shippingAddress: editOrder.shippingAddress,
  //           notes: editOrder.notes,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   }
  // };
  //
  // const handleDeleteOrder = () => {
  //   if (!editOrder?.orderId) return;
  //   if (
  //     confirm("Are you sure you want to delete this order and all its lines?")
  //   ) {
  //     deleteOrder({
  //       variables: { orderId: editOrder.orderId },
  //     }).catch((err) => console.error(err));
  //   }
  // };

  const handleSelectLine = (row) => {
    setSelectedLine(row);
    setEditLine({ ...row });
  };

  const handleLineChange = (key, value) => {
    const updated = { ...editLine, [key]: value };
    if (key === "productId") {
      const product = products.find((p) => p.productId === parseInt(value));
      if (product) {
        updated.unitPrice = product.unitPrice;
      }
    }
    setEditLine(updated);
  };

  // const handleNewLine = () => {
  //   if (!selectedOrder?.orderId) {
  //     alert("Please select an order first");
  //     return;
  //   }
  //   setSelectedLine(null);
  //   setEditLine({
  //     orderId: selectedOrder.orderId,
  //     productId: "",
  //     quantity: 1,
  //     unitPrice: 0,
  //   });
  // };
  //
  // const handleSaveLine = () => {
  //   if (!editLine) return;
  //
  //   if (editLine.orderLineId) {
  //     updateOrderLine({
  //       variables: {
  //         input: {
  //           orderLineId: editLine.orderLineId,
  //           productId: parseInt(editLine.productId),
  //           quantity: parseInt(editLine.quantity),
  //           unitPrice: parseFloat(editLine.unitPrice),
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   } else {
  //     createOrderLine({
  //       variables: {
  //         input: {
  //           orderId: editLine.orderId,
  //           productId: parseInt(editLine.productId),
  //           quantity: parseInt(editLine.quantity),
  //           unitPrice: parseFloat(editLine.unitPrice),
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   }
  // };
  //
  // const handleDeleteLine = () => {
  //   if (!editLine?.orderLineId) return;
  //   if (confirm("Are you sure you want to delete this order line?")) {
  //     deleteOrderLine({
  //       variables: { orderLineId: editLine.orderLineId },
  //     }).catch((err) => console.error(err));
  //   }
  // };

  const orders = ordersData?.orders?.items || [];
  const totalCount = ordersData?.orders?.totalCount || 0;
  const orderLines = linesData?.orderLinesByOrder?.items || [];

  return (
    <div className="px-4 sm:px-0 space-y-6">
      <h2 className="text-2xl font-bold text-gray-900">Orders</h2>

      {/* Orders Section */}
      <div className="grid grid-cols-1 lg:grid-cols-2 xl:grid-cols-4 gap-6">
        <div className="lg:col-span-2 xl:col-span-2">
          <DataGrid
            data={orders}
            columns={orderColumns}
            selectedId={selectedOrder?.orderId}
            onSelect={handleSelectOrder}
            loading={loading}
          />
          <Pagination
            currentPage={currentPage}
            totalCount={totalCount}
            pageSize={pageSize}
            onPageChange={setCurrentPage}
          />
        </div>
        <div>
          <DetailPanel
            title="Order Details"
            fields={orderFields}
            data={editOrder}
            onChange={handleOrderChange}
            // onSave={handleSaveOrder}
            // onNew={handleNewOrder}
            // onDelete={editOrder?.orderId ? handleDeleteOrder : null}
          />
        </div>
      </div>

      {/* Order Lines Section */}
      {selectedOrder && (
        <div>
          <h3 className="text-xl font-bold text-gray-900 mb-4">
            Order Lines for Order #{selectedOrder.orderId}
          </h3>
          <div className="grid grid-cols-1 lg:grid-cols-2 xl:grid-cols-4 gap-6">
            <div className="lg:col-span-2 xl:col-span-2">
              <DataGrid
                data={orderLines}
                columns={lineColumns}
                selectedId={selectedLine?.orderLineId}
                onSelect={handleSelectLine}
                loading={linesLoading}
              />
            </div>
            <div>
              <DetailPanel
                title="Line Details"
                fields={lineFields}
                data={editLine}
                onChange={handleLineChange}
                // onSave={handleSaveLine}
                // onNew={handleNewLine}
                // onDelete={editLine?.orderLineId ? handleDeleteLine : null}
              />
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default OrdersView;
