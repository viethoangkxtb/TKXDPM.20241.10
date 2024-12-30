import React from 'react';
import '../product/ProductCard';

interface ProductCardProps {
  title: string;
  description: string;
  price: number;
  onAddToCart: () => void;
}

const ProductCard: React.FC<ProductCardProps> = ({ title, description, price, onAddToCart }) => {

  return (
    <div className="product-card">
      <h3>{title}</h3>
      <p>{description}</p>
      <p>Price: ${price.toFixed(2)}</p>
      <button className="add-to-cart-button" onClick={onAddToCart}>
        Add to Cart
      </button>
    </div>
  );
  
};

export default ProductCard;
