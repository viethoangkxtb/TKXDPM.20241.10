// src/components/product/ProductFilter.tsx
import { useState, useEffect } from "react"
import { useSearchParams } from "react-router-dom"
import { Disclosure } from "@headlessui/react"
import { ChevronDownIcon } from "@heroicons/react/20/solid"

interface FilterOption {
  id: string
  name: string
  value: string
}

const PRICE_RANGES: FilterOption[] = [
  { id: '0-50000', name: 'Dưới 50.000đ', value: '0-50000' },
  { id: '50000-100000', name: '50.000đ - 100.000đ', value: '50000-100000' },
  { id: '100000-200000', name: '100.000đ - 200.000đ', value: '100000-200000' },
  { id: '200000-500000', name: '200.000đ - 500.000đ', value: '200000-500000' },
  { id: '500000', name: 'Trên 500.000đ', value: '500000-999999999' }
]

const PUBLISHERS = [
  { id: 'nha-nam', name: 'Nhã Nam', value: 'nha-nam' },
  { id: 'kim-dong', name: 'Kim Đồng', value: 'kim-dong' },
  { id: 'tre', name: 'NXB Trẻ', value: 'tre' },
]

const ProductFilter = () => {
  const [searchParams, setSearchParams] = useSearchParams()
  const [selectedPrices, setSelectedPrices] = useState<string[]>([])
  const [selectedPublishers, setSelectedPublishers] = useState<string[]>([])
  const [showClearAll, setShowClearAll] = useState(false)

  // Initialize filters from URL params
  useEffect(() => {
    const priceRanges = searchParams.getAll('price')
    const publishers = searchParams.getAll('publisher')
    
    setSelectedPrices(priceRanges)
    setSelectedPublishers(publishers)
    setShowClearAll(priceRanges.length > 0 || publishers.length > 0)
  }, [searchParams])

  // Update URL when filters change
  const updateFilters = (type: 'price' | 'publisher', value: string, checked: boolean) => {
    const newSearchParams = new URLSearchParams(searchParams)
    
    if (checked) {
      newSearchParams.append(type, value)
    } else {
      const values = newSearchParams.getAll(type)
      newSearchParams.delete(type)
      values.filter(v => v !== value).forEach(v => newSearchParams.append(type, v))
    }

    setSearchParams(newSearchParams)
  }

  // Clear all filters
  const clearAllFilters = () => {
    const newSearchParams = new URLSearchParams(searchParams)
    newSearchParams.delete('price')
    newSearchParams.delete('publisher')
    setSearchParams(newSearchParams)
    setSelectedPrices([])
    setSelectedPublishers([])
    setShowClearAll(false)
  }

  return (
    <div className="bg-white rounded-xl shadow-sm">
      {/* Filter header */}
      <div className="p-4 border-b">
        <div className="flex items-center justify-between">
          <h3 className="text-lg font-semibold">Bộ lọc</h3>
          {showClearAll && (
            <button
              onClick={clearAllFilters}
              className="text-sm text-blue-600 hover:text-blue-700"
            >
              Xóa tất cả
            </button>
          )}
        </div>
      </div>

      {/* Price range filter */}
      <Disclosure defaultOpen>
        {({ open }) => (
          <>
            <Disclosure.Button className="flex w-full items-center justify-between px-4 py-3 hover:bg-gray-50">
              <span className="font-medium">Khoảng giá</span>
              <ChevronDownIcon
                className={`${
                  open ? 'rotate-180 transform' : ''
                } h-5 w-5 text-gray-500`}
              />
            </Disclosure.Button>
            <Disclosure.Panel className="px-4 pb-4">
              <div className="space-y-2">
                {PRICE_RANGES.map((range) => (
                  <label key={range.id} className="flex items-center">
                    <input
                      type="checkbox"
                      className="h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                      checked={selectedPrices.includes(range.value)}
                      onChange={(e) => updateFilters('price', range.value, e.target.checked)}
                    />
                    <span className="ml-2 text-sm text-gray-600">{range.name}</span>
                  </label>
                ))}
              </div>
            </Disclosure.Panel>
          </>
        )}
      </Disclosure>

      {/* Publisher filter */}
      <Disclosure defaultOpen>
        {({ open }) => (
          <>
            <Disclosure.Button className="flex w-full items-center justify-between px-4 py-3 hover:bg-gray-50">
              <span className="font-medium">Nhà xuất bản</span>
              <ChevronDownIcon
                className={`${
                  open ? 'rotate-180 transform' : ''
                } h-5 w-5 text-gray-500`}
              />
            </Disclosure.Button>
            <Disclosure.Panel className="px-4 pb-4">
              <div className="space-y-2">
                {PUBLISHERS.map((publisher) => (
                  <label key={publisher.id} className="flex items-center">
                    <input
                      type="checkbox"
                      className="h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                      checked={selectedPublishers.includes(publisher.value)}
                      onChange={(e) => updateFilters('publisher', publisher.value, e.target.checked)}
                    />
                    <span className="ml-2 text-sm text-gray-600">
                      {publisher.name}
                    </span>
                  </label>
                ))}
              </div>
            </Disclosure.Panel>
          </>
        )}
      </Disclosure>
    </div>
  )
}

export default ProductFilter