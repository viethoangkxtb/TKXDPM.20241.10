import { useEffect, useState, useRef } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { AppDispatch } from "@/store";
import { searchProducts } from "@/store/productSlice";
import { addToCart } from "@/store/cartSlice";
import { Media } from "@/types/api";
import {
  ArrowRight,
  ShoppingCart,
  ChevronLeft,
  ChevronRight,
  Eye,
} from "lucide-react";
import { toast } from "react-toastify";

const BookSkeleton = () => (
  <div className="animate-pulse">
    <div className="aspect-[2/3] bg-gray-200 rounded-lg mb-4"></div>
    <div className="h-4 bg-gray-200 rounded w-3/4 mb-2"></div>
    <div className="h-4 bg-gray-200 rounded w-1/2"></div>
  </div>
);

interface BookCardProps {
  book: Media;
  onAddToCart: (id: string) => Promise<void>;
}

const BookCard = ({ book, onAddToCart }: BookCardProps) => {
  const [showDetails, setShowDetails] = useState(false);

  const handleAddToCart = async (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    try {
      await onAddToCart(book.id);
      toast.success("Đã thêm vào giỏ hàng!", {
        autoClose: 2000,
      });
      // if (viewCart) {
      //   navigate('/cart')
      // }
    } catch (error) {
      console.error("Error adding to cart:", error);
    }
  };

  return (
    <div className="group relative">
      <div className="aspect-[2/3] relative rounded-lg overflow-hidden bg-gray-100">
        <img
          src={book.imageUrl}
          alt={book.name}
          className="w-full h-full object-cover object-center transition duration-300 group-hover:scale-105"
          style={{ objectFit: "cover" }}
        />
        <div
          className={`absolute inset-0 bg-black/70 transition-opacity duration-300 flex items-center justify-center
            ${showDetails ? "opacity-100" : "opacity-0"}`}
          onMouseEnter={() => setShowDetails(true)}
          onMouseLeave={() => setShowDetails(false)}
        >
          <div className="text-white p-4 text-center">
            <h4 className="font-bold mb-2">{book.name}</h4>
            <p className="text-sm mb-2">{book.author}</p>
            <p className="text-sm mb-4">{book.publisherName}</p>
            <div className="flex gap-2 justify-center">
              <Link
                to={`/product/${book.id}`}
                className="p-2 rounded-full bg-white/20 hover:bg-white/40 transition"
                onClick={(e) => e.stopPropagation()}
              >
                <Eye className="w-5 h-5" />
              </Link>
              <button
                onClick={handleAddToCart}
                className="p-2 rounded-full bg-white/20 hover:bg-white/40 transition"
              >
                <ShoppingCart className="w-5 h-5" />
              </button>
            </div>
          </div>
        </div>
      </div>
      <div className="mt-4">
        <Link to={`/product/${book.id}`}>
          <h3 className="font-medium text-gray-900 group-hover:text-blue-600 transition line-clamp-2">
            {book.name}
          </h3>
          <p className="text-sm text-gray-500 mt-1">{book.author}</p>
          <div className="mt-2 flex items-baseline gap-2">
            <span className="text-lg font-bold text-red-600">
              {book.price.toLocaleString()}₫
            </span>
          </div>
        </Link>
      </div>
    </div>
  );
};

interface BookCarouselProps {
  title: string;
  books: Media[];
  viewAll: string;
  onAddToCart: (id: string) => Promise<void>;
}

const BookCarousel = ({
  title,
  books,
  viewAll,
  onAddToCart,
}: BookCarouselProps) => {
  const scrollRef = useRef<HTMLDivElement>(null);
  const [showLeftArrow, setShowLeftArrow] = useState(false);
  const [showRightArrow, setShowRightArrow] = useState(true);

  const scroll = (direction: "left" | "right") => {
    if (!scrollRef.current) return;
    const scrollAmount = scrollRef.current.clientWidth * 0.8;
    const newScroll =
      direction === "left"
        ? scrollRef.current.scrollLeft - scrollAmount
        : scrollRef.current.scrollLeft + scrollAmount;

    scrollRef.current.scrollTo({
      left: newScroll,
      behavior: "smooth",
    });
  };

  const handleScroll = () => {
    if (!scrollRef.current) return;
    setShowLeftArrow(scrollRef.current.scrollLeft > 0);
    setShowRightArrow(
      scrollRef.current.scrollLeft <
        scrollRef.current.scrollWidth - scrollRef.current.clientWidth
    );
  };

  return (
    <div className="relative">
      <div className="flex items-center justify-between mb-8">
        <h2 className="text-3xl font-bold">{title}</h2>
        <Link
          to={viewAll}
          className="text-blue-600 hover:text-blue-700 flex items-center gap-2"
        >
          Xem tất cả
          <ArrowRight className="w-4 h-4" />
        </Link>
      </div>

      <div className="relative group">
        {showLeftArrow && (
          <button
            onClick={() => scroll("left")}
            className="absolute left-0 top-1/2 -translate-y-1/2 z-10 p-2 rounded-full bg-white shadow-lg transform -translate-x-1/2 opacity-0 group-hover:opacity-100 transition"
          >
            <ChevronLeft className="w-6 h-6" />
          </button>
        )}

        {showRightArrow && (
          <button
            onClick={() => scroll("right")}
            className="absolute right-0 top-1/2 -translate-y-1/2 z-10 p-2 rounded-full bg-white shadow-lg transform translate-x-1/2 opacity-0 group-hover:opacity-100 transition"
          >
            <ChevronRight className="w-6 h-6" />
          </button>
        )}

        <div
          ref={scrollRef}
          className="flex gap-6 overflow-x-auto scrollbar-hide scroll-smooth"
          onScroll={handleScroll}
        >
          {books.map((book) => (
            <div key={book.id} className="min-w-[240px] max-w-[240px]">
              <BookCard book={book} onAddToCart={onAddToCart} />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

const Home = () => {
  const navigate = useNavigate();
  const dispatch = useDispatch<AppDispatch>();
  const [featuredBooks, setFeaturedBooks] = useState<Media[]>([]);
  const [newReleases, setNewReleases] = useState<Media[]>([]);
  const [bestSellers, setBestSellers] = useState<Media[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchBooks = async () => {
      try {
        const [featuredResult, newResult, bestResult] = await Promise.all([
          dispatch(
            searchProducts({
              mediaType: "Book",
              pageSize: 10,
              //filter: 'featured'
            })
          ).unwrap(),
          dispatch(
            searchProducts({
              mediaType: "Book",
              pageSize: 10,
              //filter: 'new'
            })
          ).unwrap(),
          dispatch(
            searchProducts({
              mediaType: "Book",
              pageSize: 10,
              //filter: 'bestseller'
            })
          ).unwrap(),
        ]);

        if (featuredResult?.data?.items)
          setFeaturedBooks(featuredResult.data.items);
        if (newResult?.data?.items) setNewReleases(newResult.data.items);
        if (bestResult?.data?.items) setBestSellers(bestResult.data.items);
      } catch (error) {
        console.error("Error fetching books:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchBooks();
  }, [dispatch]);

  const handleAddToCart = async (mediaId: string): Promise<void> => {
    try {
      await dispatch(
        addToCart({
          mediaId,
          quantity: 1,
        })
      ).unwrap();
    } catch (error) {
      console.error("Error adding to cart:", error);
      throw error; // Re-throw to handle in components
    }
  };

  const handleNewsletterSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const formData = new FormData(e.currentTarget);
    const email = formData.get("email")?.toString();

    if (email) {
      alert("Cảm ơn bạn đã đăng ký nhận thông tin!");
      e.currentTarget.reset();
    }
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50">
        <div className="h-96 bg-gray-200 animate-pulse" />
        <div className="container mx-auto px-4 py-16">
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-6">
            {[...Array(5)].map((_, i) => (
              <BookSkeleton key={i} />
            ))}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Hero Section */}
      <section className="relative bg-gradient-to-r from-blue-600 to-indigo-600 text-white overflow-hidden">
        <div className="absolute inset-0 bg-[url('/api/placeholder/1920/1080')] bg-cover bg-center mix-blend-overlay opacity-20"></div>
        <div className="absolute inset-0 bg-gradient-to-b from-black/50 to-transparent"></div>
        <div className="container relative mx-auto px-4 py-32">
          <div className="max-w-2xl">
            <h1 className="text-5xl font-bold mb-6 leading-tight animate-fade-in">
              Khám phá thế giới qua từng trang sách
            </h1>
            <p className="text-xl mb-8 text-blue-100 animate-fade-in-delay">
              Tìm kiếm những cuốn sách hay nhất với giá tốt nhất tại 1V4H BOOKS
            </p>
            <div className="flex gap-4 animate-fade-in-delay-2">
              <button
                onClick={() => navigate("/category/all")}
                className="bg-white text-blue-600 px-8 py-3 rounded-full font-semibold hover:bg-blue-50 transition transform hover:-translate-y-0.5"
              >
                Khám phá ngay
              </button>
              <button
                onClick={() => navigate("/flash-sale")}
                className="border-2 border-white text-white px-8 py-3 rounded-full font-semibold hover:bg-white/10 transition transform hover:-translate-y-0.5"
              >
                Flash Sale
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* Content Sections */}
      <div className="container mx-auto px-4">
        {/* Featured Books */}
        <section className="py-16">
          <BookCarousel
            title="Sách nổi bật"
            books={featuredBooks}
            viewAll="/category/featured"
            onAddToCart={handleAddToCart}
          />
        </section>

        {/* Categories Grid */}
        <section className="py-16">
          <h2 className="text-3xl font-bold mb-8">Danh mục sách</h2>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-6">
            {[
              {
                name: "Books",
                image:
                  "https://images.pexels.com/photos/159866/books-book-pages-read-literature-159866.jpeg?auto=compress&cs=tinysrgb&dpr=1&w=500",
                slug: "book",
              },
              {
                name: "CDs",
                image:
                  "https://cdn.stereo.vn/uploads/2022/03/REAVON_cd-dvd-blu-ray-uhd-4K-768x389_m.jpeg",
                slug: "cd",
              },
              {
                name: "DVDs",
                image:
                  "https://audiohoanghai.com/media/product/8766_4k_ubf_x700.jpg",
                slug: "dvd",
              },
            ].map((category) => (
              <button
                key={category.slug}
                onClick={() => navigate(`/category/${category.slug}`)}
                className="relative group overflow-hidden rounded-xl aspect-video"
              >
                <img
                  src={category.image}
                  alt={category.name}
                  className="w-full h-full object-cover transition duration-300 group-hover:scale-105"
                />
                <div className="absolute inset-0 bg-gradient-to-t from-black/60 via-black/30 to-transparent">
                  <div className="absolute bottom-4 left-4">
                    <h3 className="text-white text-xl font-bold">
                      {category.name}
                    </h3>
                  </div>
                </div>
              </button>
            ))}
          </div>
        </section>

        {/* New Releases */}
        <section className="py-16">
          <BookCarousel
            title="Sách mới"
            books={newReleases}
            viewAll="/new-releases"
            onAddToCart={handleAddToCart}
          />
        </section>

        {/* Bestsellers */}
        <section className="py-16">
          <BookCarousel
            title="Sách bán chạy"
            books={bestSellers}
            viewAll="/bestsellers"
            onAddToCart={handleAddToCart}
          />
        </section>
      </div>

      {/* Newsletter Section */}
      <section className="py-16 bg-blue-600">
        <div className="container mx-auto px-4">
          <div className="max-w-2xl mx-auto text-center">
            <h2 className="text-3xl font-bold text-white mb-4">
              Đăng ký nhận thông tin
            </h2>
            <p className="text-blue-100 mb-8">
              Nhận thông tin về sách mới và khuyến mãi hấp dẫn
            </p>
            <form
              onSubmit={handleNewsletterSubmit}
              className="flex gap-4 max-w-md mx-auto"
            >
              <input
                type="email"
                name="email"
                placeholder="Email của bạn"
                required
                className="flex-1 px-4 py-3 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-300 transition"
              />
              <button
                type="submit"
                className="bg-white text-blue-600 px-6 py-3 rounded-lg font-semibold hover:bg-blue-50 transition transform hover:-translate-y-0.5"
              >
                Đăng ký
              </button>
            </form>
          </div>
        </div>
      </section>

      {/* Custom styles */}
      <style
        dangerouslySetInnerHTML={{
          __html: `
        .animate-fade-in {
          animation: fadeIn 0.8s ease-out;
        }
        
        .animate-fade-in-delay {
          animation: fadeIn 0.8s ease-out 0.2s both;
        }
        
        .animate-fade-in-delay-2 {
          animation: fadeIn 0.8s ease-out 0.4s both;
        }
        
        @keyframes fadeIn {
          from {
            opacity: 0;
            transform: translateY(20px);
          }
          to {
            opacity: 1;
            transform: translateY(0);
          }
        }

        .scrollbar-hide::-webkit-scrollbar {
          display: none;
        }
        
        .scrollbar-hide {
          -ms-overflow-style: none;
          scrollbar-width: none;
        }
      `,
        }}
      />
    </div>
  );
};

export default Home;
