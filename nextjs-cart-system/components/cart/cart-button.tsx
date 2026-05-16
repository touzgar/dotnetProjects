'use client';

import { ShoppingCart } from 'lucide-react';
import { useCart } from '@/hooks/use-cart';
import { motion, AnimatePresence } from 'framer-motion';

export const CartButton = () => {
  const { totalItems, toggleCart } = useCart();

  return (
    <button
      onClick={toggleCart}
      className="relative p-3 rounded-full bg-white hover:bg-primary-50 transition-all duration-300 shadow-md hover:shadow-lg group"
      aria-label="Shopping cart"
    >
      <ShoppingCart className="w-6 h-6 text-primary-600 group-hover:text-primary-700 transition-colors" />
      
      <AnimatePresence>
        {totalItems > 0 && (
          <motion.div
            initial={{ scale: 0, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            exit={{ scale: 0, opacity: 0 }}
            className="absolute -top-1 -right-1 bg-gradient-to-br from-primary-500 to-primary-600 text-white text-xs font-bold rounded-full min-w-[20px] h-5 flex items-center justify-center px-1.5 shadow-lg"
          >
            <motion.span
              key={totalItems}
              initial={{ scale: 1.5, opacity: 0 }}
              animate={{ scale: 1, opacity: 1 }}
              transition={{ duration: 0.3 }}
            >
              {totalItems > 99 ? '99+' : totalItems}
            </motion.span>
          </motion.div>
        )}
      </AnimatePresence>

      {/* Pulse animation when items are added */}
      <AnimatePresence>
        {totalItems > 0 && (
          <motion.div
            initial={{ scale: 1, opacity: 0.5 }}
            animate={{ scale: 1.5, opacity: 0 }}
            transition={{ duration: 0.6, repeat: Infinity }}
            className="absolute -top-1 -right-1 bg-primary-500 rounded-full w-5 h-5"
          />
        )}
      </AnimatePresence>
    </button>
  );
};
