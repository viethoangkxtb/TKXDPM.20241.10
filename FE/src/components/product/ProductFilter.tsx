// src/components/product/ProductFilter.tsx
import { useState } from "react";
import { Dialog, Disclosure } from "@headlessui/react";
import { XMarkIcon } from "@heroicons/react/24/outline";
import { ChevronDownIcon } from "@heroicons/react/20/solid";

const filters = {
  categories: [
    { id: "business", name: "Kinh doanh" },
    { id: "literature", name: "Văn học" },
    { id: "children", name: "Thiếu nhi" },
    { id: "education", name: "Giáo dục" },
  ],
  publishers: [
    { id: "thai-ha", name: "Thái Hà Books" },
    { id: "nha-nam", name: "Nhã Nam" },
    { id: "kim-dong", name: "Kim Đồng" },
  ],
  priceRanges: [
    { id: "0-100000", name: "Dưới 100.000đ" },
    { id: "100000-200000", name: "100.000đ - 200.000đ" },
    { id: "200000-500000", name: "200.000đ - 500.000đ" },
    { id: "500000", name: "Trên 500.000đ" },
  ],
};

const ProductFilter = () => {
  const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);

  return (
    <div className="bg-white">
      {/* Mobile filter dialog */}
      <Dialog
        as="div"
        className="relative z-40 lg:hidden"
        open={mobileFiltersOpen}
        onClose={setMobileFiltersOpen}
      >
        <div className="fixed inset-0 bg-black bg-opacity-25" />

        <div className="fixed inset-0 z-40 flex">
          <Dialog.Panel className="relative ml-auto flex h-full w-full max-w-xs flex-col overflow-y-auto bg-white py-4 pb-6 shadow-xl">
            <div className="flex items-center justify-between px-4">
              <h2 className="text-lg font-medium text-gray-900">Bộ lọc</h2>
              <button
                type="button"
                className="text-gray-400 hover:text-gray-500"
                onClick={() => setMobileFiltersOpen(false)}
              >
                <XMarkIcon className="h-6 w-6" />
              </button>
            </div>

            {/* Filters */}
            <div className="mt-4">
              {Object.entries(filters).map(([filterKey, filterOptions]) => (
                <Disclosure
                  as="div"
                  key={filterKey}
                  className="border-t px-4 py-6"
                >
                  {({ open }) => (
                    <>
                      <h3 className="-mx-2 -my-3 flow-root">
                        <Disclosure.Button className="flex w-full items-center justify-between px-2 py-3 text-sm text-gray-400">
                          <span className="font-medium text-gray-900">
                            {filterKey === "categories" && "Danh mục"}
                            {filterKey === "publishers" && "Nhà xuất bản"}
                            {filterKey === "priceRanges" && "Giá"}
                          </span>
                          <span className="ml-6 flex items-center">
                            <ChevronDownIcon
                              className={`h-5 w-5 ${
                                open ? "-rotate-180" : "rotate-0"
                              }`}
                            />
                          </span>
                        </Disclosure.Button>
                      </h3>
                      <Disclosure.Panel className="pt-6">
                        <div className="space-y-4">
                          {filterOptions.map((option) => (
                            <div key={option.id} className="flex items-center">
                              <input
                                id={option.id}
                                type="checkbox"
                                className="h-4 w-4 rounded border-gray-300 text-blue-600"
                              />
                              <label
                                htmlFor={option.id}
                                className="ml-3 text-sm text-gray-600"
                              >
                                {option.name}
                              </label>
                            </div>
                          ))}
                        </div>
                      </Disclosure.Panel>
                    </>
                  )}
                </Disclosure>
              ))}
            </div>
          </Dialog.Panel>
        </div>
      </Dialog>

      {/* Desktop filter */}
      <div className="hidden lg:block">
        <div className="space-y-6">
          {Object.entries(filters).map(([filterKey, filterOptions]) => (
            <div key={filterKey}>
              <h3 className="text-lg font-medium text-gray-900 mb-4">
                {filterKey === "categories" && "Danh mục"}
                {filterKey === "publishers" && "Nhà xuất bản"}
                {filterKey === "priceRanges" && "Giá"}
              </h3>
              <div className="space-y-4">
                {filterOptions.map((option) => (
                  <div key={option.id} className="flex items-center">
                    <input
                      id={`desktop-${option.id}`}
                      type="checkbox"
                      className="h-4 w-4 rounded border-gray-300 text-blue-600"
                    />
                    <label
                      htmlFor={`desktop-${option.id}`}
                      className="ml-3 text-sm text-gray-600"
                    >
                      {option.name}
                    </label>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default ProductFilter;
