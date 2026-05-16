'use client';

import Image from 'next/image';
import { Minus, Plus, Trash2 } from 'lucide-react';
import { CartItem as CartItemType } from '@/types/cart';
import { useCart } from '@/hooks/use-cart';
import { motion } from 'framer-motion';

interface CartItemProps {
  item: CartItemType;
}

export const CartItem = ({ item }: CartItemProps) => {
  const { increaseQuantity, decreaseQuantity, removeFromCart } = useCart();

  return (
    <motion.div
      layout
      initial={{ opacity: 0, y: 20 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0, x: -100 }}
      className="flex gap-4 p-4 bg-white rounded-xl border border-gray-100 hover:border-primary-200 transition-all duration-300 hover:shadow-md"
    >
      {/* Product Image */}
      <div className="relative w-24 h-24 flex-shrink-0 rounded-lg overflow-hidden bg-gray-100">
        <Image
          src={item.image}
          alt={item.title}
          fill
          className="object-cover"
        />
      </div>

      {/* Product Details */}
      <div className="flex-1 min-w-0">
        <h3 className="font-semibold text-gray-900 text-sm mb-1 line-clamp-2">
          {item.title}
        </h3>
        
        {item.instructor && (
          <p className="text-xs text-gray-500 mb-2">{item.instructor}</p>
        )}

        <div className="flex items-center justify-between mt-auto">
          {/* Quantity Controls */}
          <div className="flex items-center gap-2 bg-gray-50 rounded-lg p-1">
            <button
              onClick={() => decreaseQuantity(item.id)}
              className="p-1.5 rounded-md hover:bg-white transition-colors text-gray-600 hover:text-primary-600"
              aria-label="Decrease quantity"
            >
              <Minus className="w-4 h-4" />
            </button>
            
            <span className="w-8 text-center font-semibold text-sm">
              {item.quantity}
            </span>
            
            <button
              onClick={() => increaseQuantity(item.id)}
              className="p-1.5 rounded-md hover:bg-white transition-colors text-gray-600 hover:text-primary-600"
              aria-label="Increase quantity"
            >
              <Plus className="w-4 h-4" />
            </button>
          </div>

          {/* Price */}
          <div className="text-right">
            <p className="font-bold text-primary-600">
              ${(item.price * item.quantity).toFixed(2)}
            </p>
            {item.quantity > 1 && (
              <p className="text-xs text-gray-500">
                ${item.price.toFixed(2)} each
              </p>
            )}
          </div>
        </div>
      </div>

      {/* Remove Button */}
      <button
        onClick={() => removeFromCart(item.id)}
        className="p-2 h-fit rounded-lg hover:bg-red-50 transition-colors text-gray-400 hover:text-red-600"
        aria-label="Remove item"
      >
        <Trash2 className="w-4 h-4" />
      </button>
    </motion.div>
  );
};
