import React from 'react';
import '../cart/CartItem';

interface CartItemProps {
  name: string;
  price: number;
  quantity: number;
  onRemove: () => void;
}

const CartItem: React.FC<CartItemProps> = ({ name, price, quantity, onRemove }) => {
  return (
    <div className="cart-item">
      <h3>{name}</h3>
      <p>Price: ${price.toFixed(2)}</p>
      <p>Quantity: {quantity}</p>
      <button className="remove-button" onClick={onRemove}>
        Remove
      </button>
    </div>
  );
};

export default CartItem;
