import { create } from 'zustand';
import { persist, createJSONStorage } from 'zustand/middleware';
import { CartStore, Product, CartItem } from '@/types/cart';
import { toast } from 'sonner';

export const useCartStore = create<CartStore>()(
  persist(
    (set, get) => ({
      items: [],
      isOpen: false,

      addItem: (product: Product) => {
        const items = get().items;
        const existingItem = items.find((item) => item.id === product.id);

        if (existingItem) {
          // Update quantity if item already exists
          set({
            items: items.map((item) =>
              item.id === product.id
                ? { ...item, quantity: item.quantity + 1 }
                : item
            ),
          });
          toast.success(`Increased quantity of "${product.title}"`, {
            duration: 2000,
          });
        } else {
          // Add new item
          set({
            items: [...items, { ...product, quantity: 1 }],
          });
          toast.success(`"${product.title}" added to cart!`, {
            duration: 2000,
          });
        }
      },

      removeItem: (productId: string) => {
        const items = get().items;
        const item = items.find((item) => item.id === productId);
        
        set({
          items: items.filter((item) => item.id !== productId),
        });
        
        if (item) {
          toast.success(`"${item.title}" removed from cart`, {
            duration: 2000,
          });
        }
      },

      updateQuantity: (productId: string, quantity: number) => {
        if (quantity < 1) {
          get().removeItem(productId);
          return;
        }

        set({
          items: get().items.map((item) =>
            item.id === productId ? { ...item, quantity } : item
          ),
        });
      },

      clearCart: () => {
        set({ items: [] });
        toast.success('Cart cleared', {
          duration: 2000,
        });
      },

      openCart: () => set({ isOpen: true }),
      closeCart: () => set({ isOpen: false }),
      toggleCart: () => set({ isOpen: !get().isOpen }),

      getTotalItems: () => {
        return get().items.reduce((total, item) => total + item.quantity, 0);
      },

      getTotalPrice: () => {
        return get().items.reduce(
          (total, item) => total + item.price * item.quantity,
          0
        );
      },
    }),
    {
      name: 'cart-storage',
      storage: createJSONStorage(() => localStorage),
    }
  )
);
