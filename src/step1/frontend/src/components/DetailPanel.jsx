const DetailPanel = ({
  title,
  fields,
  data,
  onChange,
  // onSave,
  // onNew,
  // onDelete,
}) => {
  // if (!data) {
  //   return (
  //     <div className="bg-white shadow rounded-lg p-6">
  //       <h3 className="text-lg font-medium text-gray-900 mb-4">{title}</h3>
  //       <div className="text-gray-500 mb-4">Select a row to view details</div>
  //       <button
  //         onClick={onNew}
  //         className="px-4 py-2 bg-green-600 text-white text-sm font-medium rounded-md hover:bg-green-700"
  //       >
  //         New
  //       </button>
  //     </div>
  //   );
  // }

  return (
    <div className="bg-white shadow rounded-lg p-6">
      <h3 className="text-lg font-medium text-gray-900 mb-4">{title}</h3>
      <div className="space-y-4">
        {fields.map((field) => (
          <div key={field.key}>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              {field.label}
            </label>
            {field.readOnly ? (
              <div className="text-sm text-gray-900 py-2">
                {data[field.key]}
              </div>
            ) : field.type === "textarea" ? (
              <textarea
                value={data[field.key] || ""}
                onChange={(e) => onChange(field.key, e.target.value)}
                className="w-full border border-gray-300 rounded-md shadow-sm px-3 py-2 text-sm"
                rows={field.rows || 3}
              />
            ) : field.type === "checkbox" ? (
              <input
                type="checkbox"
                checked={data[field.key] || false}
                onChange={(e) => onChange(field.key, e.target.checked)}
                className="h-4 w-4 text-blue-600 border-gray-300 rounded"
              />
            ) : field.type === "number" ? (
              <input
                type="number"
                value={data[field.key] || ""}
                onChange={(e) =>
                  onChange(field.key, parseFloat(e.target.value))
                }
                step={field.step || "1"}
                className="w-full border border-gray-300 rounded-md shadow-sm px-3 py-2 text-sm"
              />
            ) : field.type === "select" ? (
              <select
                value={data[field.key] || ""}
                onChange={(e) => onChange(field.key, e.target.value)}
                className="w-full border border-gray-300 rounded-md shadow-sm px-3 py-2 text-sm"
              >
                {field.options?.map((opt) => (
                  <option key={opt.value} value={opt.value}>
                    {opt.label}
                  </option>
                ))}
              </select>
            ) : (
              <input
                type="text"
                value={data[field.key] || ""}
                onChange={(e) => onChange(field.key, e.target.value)}
                className="w-full border border-gray-300 rounded-md shadow-sm px-3 py-2 text-sm"
              />
            )}
          </div>
        ))}
      </div>
      {/*<div className="mt-6 flex space-x-3">*/}
      {/*  <button*/}
      {/*    onClick={onNew}*/}
      {/*    className="px-4 py-2 bg-green-600 text-white text-sm font-medium rounded-md hover:bg-green-700"*/}
      {/*  >*/}
      {/*    New*/}
      {/*  </button>*/}
      {/*  <button*/}
      {/*    onClick={onSave}*/}
      {/*    className="px-4 py-2 bg-blue-600 text-white text-sm font-medium rounded-md hover:bg-blue-700"*/}
      {/*  >*/}
      {/*    Save*/}
      {/*  </button>*/}
      {/*  {onDelete && (*/}
      {/*    <button*/}
      {/*      onClick={onDelete}*/}
      {/*      className="px-4 py-2 bg-red-600 text-white text-sm font-medium rounded-md hover:bg-red-700"*/}
      {/*    >*/}
      {/*      Delete*/}
      {/*    </button>*/}
      {/*  )}*/}
      {/*</div>*/}
    </div>
  );
};

export default DetailPanel;
