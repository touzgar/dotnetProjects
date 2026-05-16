import { useCartStore } from '@/store/cart-store';
import { Product } from '@/types/cart';

export const useCart = () => {
  const {
    items,
    isOpen,
    addItem,
    removeItem,
    updateQuantity,
    clearCart,
    openCart,
    closeCart,
    toggleCart,
    getTotalItems,
    getTotalPrice,
  } = useCartStore();

  const addToCart = (product: Product) => {
    addItem(product);
  };

  const removeFromCart = (productId: string) => {
    removeItem(productId);
  };

  const increaseQuantity = (productId: string) => {
    const item = items.find((item) => item.id === productId);
    if (item) {
      updateQuantity(productId, item.quantity + 1);
    }
  };

  const decreaseQuantity = (productId: string) => {
    const item = items.find((item) => item.id === productId);
    if (item) {
      updateQuantity(productId, item.quantity - 1);
    }
  };

  return {
    items,
    isOpen,
    addToCart,
    removeFromCart,
    increaseQuantity,
    decreaseQuantity,
    updateQuantity,
    clearCart,
    openCart,
    closeCart,
    toggleCart,
    totalItems: getTotalItems(),
    totalPrice: getTotalPrice(),
  };
};
