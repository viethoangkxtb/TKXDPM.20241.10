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

// Adjusted price ranges to match actual product prices
const PRICE_RANGES: FilterOption[] = [
  { id: '0-30000', name: 'Dưới 30.000đ', value: '0-30000' },
  { id: '30000-35000', name: '30.000đ - 35.000đ', value: '30000-35000' },
  { id: '35000-40000', name: '35.000đ - 40.000đ', value: '35000-40000' }
]

// Publishers from the API data
const PUBLISHERS: FilterOption[] = [
  { id: 'addison-wesley', name: 'Addison-Wesley', value: 'Addison-Wesley' },
  { id: 'prentice-hall', name: 'Prentice Hall', value: 'Prentice Hall' },
  { id: 'oreilly-media', name: "O'Reilly Media", value: "O'Reilly Media" },
  { id: 'microsoft-press', name: 'Microsoft Press', value: 'Microsoft Press' }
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