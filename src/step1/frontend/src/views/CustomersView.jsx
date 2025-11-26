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

const CustomersView = () => {
  const [currentPage, setCurrentPage] = useState(0);
  const [selected, setSelected] = useState(null);
  const [editData, setEditData] = useState(null);
  const pageSize = 6;

  const { loading, data, refetch } = useQuery(GET_CUSTOMERS, {
    variables: { skip: currentPage * pageSize, take: pageSize },
  });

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
          />
        </div>
      </div>
    </div>
  );
};

export default CustomersView;
