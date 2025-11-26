import { useState } from "react";
import { useQuery, useMutation, useSubscription } from "@apollo/client";
import { gql } from "@apollo/client";
import DataGrid from "../components/DataGrid.jsx";
import DetailPanel from "../components/DetailPanel.jsx";
import Pagination from "../components/Pagination.jsx";

const GET_PRODUCTS = gql`
  query GetProducts($skip: Int, $take: Int) {
    products(skip: $skip, take: $take) {
      items {
        productId
        name
        description
        sku
        unitPrice
        stockQuantity
        category
        isActive
      }
      pageInfo {
        hasNextPage
        hasPreviousPage
      }
      totalCount
    }
  }
`;

// const CREATE_PRODUCT = gql`
//   mutation CreateProduct($input: ProductInput!) {
//     createProduct(input: $input) {
//       data {
//         productId
//         name
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const UPDATE_PRODUCT = gql`
//   mutation UpdateProduct($input: ProductInput!) {
//     updateProduct(input: $input) {
//       data {
//         productId
//         name
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const DELETE_PRODUCT = gql`
//   mutation DeleteProduct($productId: Int!) {
//     deleteProduct(productId: $productId) {
//       data {
//         productId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const PRODUCT_CHANGED = gql`
//   subscription ProductChanged {
//     productChanged {
//       productId
//       name
//       description
//       sku
//       unitPrice
//       stockQuantity
//       category
//       isActive
//     }
//   }
// `;

const ProductsView = () => {
  const [currentPage, setCurrentPage] = useState(0);
  const [selected, setSelected] = useState(null);
  const [editData, setEditData] = useState(null);
  const pageSize = 6;

  const { loading, data } = useQuery(GET_PRODUCTS, {
    variables: { skip: currentPage * pageSize, take: pageSize },
  });

  // // Subscribe to product changes - Apollo will automatically update the cache
  // useSubscription(PRODUCT_CHANGED);

  // const [createProduct] = useMutation(CREATE_PRODUCT);
  // const [updateProduct] = useMutation(UPDATE_PRODUCT);
  // const [deleteProduct] = useMutation(DELETE_PRODUCT, {
  //   onCompleted: () => {
  //     setSelected(null);
  //     setEditData(null);
  //   },
  // });

  const columns = [
    { key: "productId", label: "ID" },
    { key: "name", label: "Name" },
    { key: "sku", label: "SKU" },
    { key: "unitPrice", label: "Price", render: (val) => `$${val.toFixed(2)}` },
    { key: "stockQuantity", label: "Stock" },
    { key: "isActive", label: "Active", render: (val) => (val ? "Yes" : "No") },
  ];

  const fields = [
    { key: "productId", label: "Product ID", readOnly: true },
    { key: "name", label: "Name" },
    { key: "description", label: "Description", type: "textarea" },
    { key: "sku", label: "SKU" },
    { key: "unitPrice", label: "Unit Price", type: "number", step: "0.01" },
    { key: "stockQuantity", label: "Stock Quantity", type: "number" },
    { key: "category", label: "Category" },
    { key: "isActive", label: "Active", type: "checkbox" },
  ];

  const handleSelect = (row) => {
    setSelected(row);
    setEditData({ ...row });
  };

  const handleChange = (key, value) => {
    setEditData({ ...editData, [key]: value });
  };

  // const handleNew = () => {
  //   setSelected(null);
  //   setEditData({
  //     name: "",
  //     description: "",
  //     sku: "",
  //     unitPrice: 0,
  //     stockQuantity: 0,
  //     category: "",
  //     isActive: true,
  //   });
  // };
  //
  // const handleSave = () => {
  //   if (!editData) return;
  //
  //   if (editData.productId) {
  //     updateProduct({
  //       variables: {
  //         input: {
  //           productId: editData.productId,
  //           name: editData.name,
  //           description: editData.description,
  //           sku: editData.sku,
  //           unitPrice: editData.unitPrice,
  //           stockQuantity: editData.stockQuantity,
  //           category: editData.category,
  //           isActive: editData.isActive,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   } else {
  //     createProduct({
  //       variables: {
  //         input: {
  //           name: editData.name,
  //           description: editData.description,
  //           sku: editData.sku,
  //           unitPrice: editData.unitPrice,
  //           stockQuantity: editData.stockQuantity,
  //           category: editData.category,
  //           isActive: editData.isActive,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   }
  // };
  //
  // const handleDelete = () => {
  //   if (!editData?.productId) return;
  //   if (confirm("Are you sure you want to delete this product?")) {
  //     deleteProduct({
  //       variables: { productId: editData.productId },
  //     }).catch((err) => console.error(err));
  //   }
  // };

  const products = data?.products?.items || [];
  const totalCount = data?.products?.totalCount || 0;

  return (
    <div className="px-4 sm:px-0">
      <h2 className="text-2xl font-bold text-gray-900 mb-6">Products</h2>
      <div className="grid grid-cols-1 lg:grid-cols-2 xl:grid-cols-4 gap-6">
        <div className="lg:col-span-2 xl:col-span-2">
          <DataGrid
            data={products}
            columns={columns}
            selectedId={selected?.productId}
            onSelect={handleSelect}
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
            title="Product Details"
            fields={fields}
            data={editData}
            onChange={handleChange}
            // onSave={handleSave}
            // onNew={handleNew}
            // onDelete={editData?.productId ? handleDelete : null}
          />
        </div>
      </div>
    </div>
  );
};

export default ProductsView;
