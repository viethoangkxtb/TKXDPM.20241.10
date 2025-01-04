// src/components/ui/pagination.tsx
interface PaginationProps {
    currentPage: number
    pageSize: number
    total: number
    onChange: (page: number) => void
  }
  
  export function Pagination({ currentPage, pageSize, total, onChange }: PaginationProps) {
    const totalPages = Math.ceil(total / pageSize)
    
    const pages = Array.from({ length: totalPages }, (_, i) => i + 1)
    
    return (

      <nav className="flex justify-center">
        <ul className="flex space-x-2">
          {pages.map((page) => (
            <li key={page}>
              <button
                onClick={() => onChange(page)}
                className={`px-4 py-2 rounded-lg ${
                  currentPage === page
                    ? 'bg-blue-600 text-white'
                    : 'bg-white text-gray-700 hover:bg-gray-50'
                }`}
              >
                {page}
              </button>
            </li>
          ))}
        </ul>
      </nav>
      
    )
  }