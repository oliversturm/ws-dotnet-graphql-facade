import { useState } from "react";
import { useQuery, useMutation, useSubscription } from "@apollo/client";
import { gql } from "@apollo/client";
import DataGrid from "../components/DataGrid.jsx";
import DetailPanel from "../components/DetailPanel.jsx";
import Pagination from "../components/Pagination.jsx";

const GET_CUSTOMERS = gql`
  query GetCustomers($skip: Int, $take: Int) {
    customers(skip: $skip, take: $take) {
      items {
        customerId
        name
        email
        phone
        address
        city
        country
        createdDate
      }
      pageInfo {
        hasNextPage
        hasPreviousPage
      }
      totalCount
    }
  }
`;

// const CREATE_CUSTOMER = gql`
//   mutation CreateCustomer($input: CustomerInput!) {
//     createCustomer(input: $input) {
//       data {
//         customerId
//         name
//         email
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const UPDATE_CUSTOMER = gql`
//   mutation UpdateCustomer($input: CustomerInput!) {
//     updateCustomer(input: $input) {
//       data {
//         customerId
//         name
//         email
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const DELETE_CUSTOMER = gql`
//   mutation DeleteCustomer($customerId: Int!) {
//     deleteCustomer(customerId: $customerId) {
//       data {
//         customerId
//       }
//       errors {
//         message
//       }
//     }
//   }
// `;
//
// const CUSTOMER_CHANGED = gql`
//   subscription CustomerChanged {
//     customerChanged {
//       customerId
//       name
//       email
//       phone
//       address
//       city
//       country
//       createdDate
//     }
//   }
// `;

const CustomersView = () => {
  const [currentPage, setCurrentPage] = useState(0);
  const [selected, setSelected] = useState(null);
  const [editData, setEditData] = useState(null);
  const pageSize = 6;

  const { loading, data, refetch } = useQuery(GET_CUSTOMERS, {
    variables: { skip: currentPage * pageSize, take: pageSize },
  });

  // // Subscribe to customer changes - Apollo will automatically update the cache
  // useSubscription(CUSTOMER_CHANGED);

  // const [createCustomer] = useMutation(CREATE_CUSTOMER);
  // const [updateCustomer] = useMutation(UPDATE_CUSTOMER);
  // const [deleteCustomer] = useMutation(DELETE_CUSTOMER, {
  //   onCompleted: () => {
  //     setSelected(null);
  //     setEditData(null);
  //   },
  // });

  const columns = [
    { key: "customerId", label: "ID" },
    { key: "name", label: "Name" },
    { key: "email", label: "Email" },
    { key: "city", label: "City" },
    { key: "country", label: "Country" },
  ];

  const fields = [
    { key: "customerId", label: "Customer ID", readOnly: true },
    { key: "name", label: "Name" },
    { key: "email", label: "Email" },
    { key: "phone", label: "Phone" },
    { key: "address", label: "Address", type: "textarea" },
    { key: "city", label: "City" },
    { key: "country", label: "Country" },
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
  //     email: "",
  //     phone: "",
  //     address: "",
  //     city: "",
  //     country: "",
  //   });
  // };
  //
  // const handleSave = () => {
  //   if (!editData) return;
  //
  //   if (editData.customerId) {
  //     updateCustomer({
  //       variables: {
  //         input: {
  //           customerId: editData.customerId,
  //           name: editData.name,
  //           email: editData.email,
  //           phone: editData.phone,
  //           address: editData.address,
  //           city: editData.city,
  //           country: editData.country,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   } else {
  //     createCustomer({
  //       variables: {
  //         input: {
  //           name: editData.name,
  //           email: editData.email,
  //           phone: editData.phone,
  //           address: editData.address,
  //           city: editData.city,
  //           country: editData.country,
  //         },
  //       },
  //     }).catch((err) => console.error(err));
  //   }
  // };
  //
  // const handleDelete = () => {
  //   if (!editData?.customerId) return;
  //   if (confirm("Are you sure you want to delete this customer?")) {
  //     deleteCustomer({
  //       variables: { customerId: editData.customerId },
  //     }).catch((err) => console.error(err));
  //   }
  // };

  const customers = data?.customers?.items || [];
  const totalCount = data?.customers?.totalCount || 0;

  return (
    <div className="px-4 sm:px-0">
      <h2 className="text-2xl font-bold text-gray-900 mb-6">Customers</h2>
      <div className="grid grid-cols-1 lg:grid-cols-2 xl:grid-cols-4 gap-6">
        <div className="lg:col-span-2 xl:col-span-2">
          <DataGrid
            data={customers}
            columns={columns}
            selectedId={selected?.customerId}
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
            title="Customer Details"
            fields={fields}
            data={editData}
            onChange={handleChange}
            //            onSave={handleSave}
            //            onNew={handleNew}
            //            onDelete={editData?.customerId ? handleDelete : null}
          />
        </div>
      </div>
    </div>
  );
};

export default CustomersView;
