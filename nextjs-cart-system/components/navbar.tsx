'use client';

import { CartButton } from './cart/cart-button';
import { GraduationCap, Menu } from 'lucide-react';
import { motion } from 'framer-motion';

export const Navbar = () => {
  return (
    <motion.nav
      initial={{ y: -100 }}
      animate={{ y: 0 }}
      className="sticky top-0 z-40 bg-white/80 backdrop-blur-lg border-b border-gray-200 shadow-sm"
    >
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <div className="flex items-center gap-3">
            <div className="p-2 bg-primary-600 rounded-xl">
              <GraduationCap className="w-6 h-6 text-white" />
            </div>
            <div>
              <h1 className="text-xl font-bold text-gray-900">
                LearnHub
              </h1>
              <p className="text-xs text-gray-500">E-Learning Platform</p>
            </div>
          </div>

          {/* Navigation Links */}
          <div className="hidden md:flex items-center gap-8">
            <a
              href="#"
              className="text-sm font-medium text-gray-700 hover:text-primary-600 transition-colors"
            >
              Courses
            </a>
            <a
              href="#"
              className="text-sm font-medium text-gray-700 hover:text-primary-600 transition-colors"
            >
              Categories
            </a>
            <a
              href="#"
              className="text-sm font-medium text-gray-700 hover:text-primary-600 transition-colors"
            >
              About
            </a>
            <a
              href="#"
              className="text-sm font-medium text-gray-700 hover:text-primary-600 transition-colors"
            >
              Contact
            </a>
          </div>

          {/* Right Side */}
          <div className="flex items-center gap-4">
            {/* Mobile Menu Button */}
            <button className="md:hidden p-2 rounded-lg hover:bg-gray-100 transition-colors">
              <Menu className="w-6 h-6 text-gray-600" />
            </button>

            {/* Cart Button */}
            <CartButton />
          </div>
        </div>
      </div>
    </motion.nav>
  );
};
