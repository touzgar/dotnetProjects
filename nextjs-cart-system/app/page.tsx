import { ProductCard } from '@/components/product-card';
import { Product } from '@/types/cart';

const sampleProducts: Product[] = [
  {
    id: '1',
    title: 'Complete Web Development Bootcamp 2024',
    description: 'Master HTML, CSS, JavaScript, React, Node.js, and more in this comprehensive course.',
    price: 89.99,
    image: 'https://images.unsplash.com/photo-1498050108023-c5249f4df085?w=800&q=80',
    category: 'course',
    rating: 4.8,
    instructor: 'John Smith',
  },
  {
    id: '2',
    title: 'Advanced React & TypeScript Masterclass',
    description: 'Build production-ready applications with React 18, TypeScript, and modern best practices.',
    price: 79.99,
    image: 'https://images.unsplash.com/photo-1633356122544-f134324a6cee?w=800&q=80',
    category: 'course',
    rating: 4.9,
    instructor: 'Sarah Johnson',
  },
  {
    id: '3',
    title: 'UI/UX Design Fundamentals',
    description: 'Learn the principles of user interface and user experience design from scratch.',
    price: 69.99,
    image: 'https://images.unsplash.com/photo-1561070791-2526d30994b5?w=800&q=80',
    category: 'course',
    rating: 4.7,
    instructor: 'Mike Chen',
  },
  {
    id: '4',
    title: 'Python for Data Science & Machine Learning',
    description: 'Master Python programming and dive into data analysis, visualization, and ML algorithms.',
    price: 94.99,
    image: 'https://images.unsplash.com/photo-1526374965328-7f61d4dc18c5?w=800&q=80',
    category: 'course',
    rating: 4.9,
    instructor: 'Dr. Emily Watson',
  },
  {
    id: '5',
    title: 'Digital Marketing Complete Guide',
    description: 'Learn SEO, social media marketing, email campaigns, and analytics to grow your business.',
    price: 59.99,
    image: 'https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=800&q=80',
    category: 'course',
    rating: 4.6,
    instructor: 'David Brown',
  },
  {
    id: '6',
    title: 'Mobile App Development with Flutter',
    description: 'Build beautiful cross-platform mobile apps for iOS and Android using Flutter and Dart.',
    price: 84.99,
    image: 'https://images.unsplash.com/photo-1512941937669-90a1b58e7e9c?w=800&q=80',
    category: 'course',
    rating: 4.8,
    instructor: 'Lisa Anderson',
  },
  {
    id: '7',
    title: 'AWS Cloud Practitioner Certification',
    description: 'Prepare for AWS certification and learn cloud computing fundamentals.',
    price: 74.99,
    image: 'https://images.unsplash.com/photo-1451187580459-43490279c0fa?w=800&q=80',
    category: 'course',
    rating: 4.7,
    instructor: 'Robert Taylor',
  },
  {
    id: '8',
    title: 'Graphic Design Masterclass',
    description: 'Master Adobe Photoshop, Illustrator, and InDesign to create stunning designs.',
    price: 64.99,
    image: 'https://images.unsplash.com/photo-1626785774573-4b799315345d?w=800&q=80',
    category: 'course',
    rating: 4.8,
    instructor: 'Anna Martinez',
  },
];

export default function Home() {
  return (
    <main className="min-h-screen bg-gradient-to-b from-gray-50 to-white">
      {/* Hero Section */}
      <section className="py-16 px-4 sm:px-6 lg:px-8">
        <div className="max-w-7xl mx-auto text-center">
          <h1 className="text-4xl sm:text-5xl lg:text-6xl font-bold text-gray-900 mb-6">
            Learn New Skills
            <span className="block text-primary-600">Anytime, Anywhere</span>
          </h1>
          <p className="text-xl text-gray-600 max-w-3xl mx-auto mb-8">
            Discover thousands of courses taught by expert instructors. Start learning today and advance your career.
          </p>
          <div className="flex flex-wrap items-center justify-center gap-4">
            <button className="px-8 py-4 bg-primary-600 hover:bg-primary-700 text-white font-bold rounded-xl transition-colors shadow-lg hover:shadow-xl">
              Browse Courses
            </button>
            <button className="px-8 py-4 bg-white hover:bg-gray-50 text-gray-900 font-bold rounded-xl transition-colors shadow-md border-2 border-gray-200">
              Learn More
            </button>
          </div>
        </div>
      </section>

      {/* Stats Section */}
      <section className="py-12 px-4 sm:px-6 lg:px-8 bg-white border-y border-gray-200">
        <div className="max-w-7xl mx-auto">
          <div className="grid grid-cols-2 md:grid-cols-4 gap-8">
            <div className="text-center">
              <p className="text-4xl font-bold text-primary-600 mb-2">10K+</p>
              <p className="text-gray-600">Active Students</p>
            </div>
            <div className="text-center">
              <p className="text-4xl font-bold text-primary-600 mb-2">500+</p>
              <p className="text-gray-600">Expert Instructors</p>
            </div>
            <div className="text-center">
              <p className="text-4xl font-bold text-primary-600 mb-2">1,200+</p>
              <p className="text-gray-600">Online Courses</p>
            </div>
            <div className="text-center">
              <p className="text-4xl font-bold text-primary-600 mb-2">4.8/5</p>
              <p className="text-gray-600">Average Rating</p>
            </div>
          </div>
        </div>
      </section>

      {/* Products Section */}
      <section className="py-16 px-4 sm:px-6 lg:px-8">
        <div className="max-w-7xl mx-auto">
          <div className="text-center mb-12">
            <h2 className="text-3xl sm:text-4xl font-bold text-gray-900 mb-4">
              Featured Courses
            </h2>
            <p className="text-lg text-gray-600 max-w-2xl mx-auto">
              Explore our most popular courses and start your learning journey today
            </p>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {sampleProducts.map((product) => (
              <ProductCard key={product.id} product={product} />
            ))}
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="py-20 px-4 sm:px-6 lg:px-8 bg-gradient-to-r from-primary-600 to-primary-700">
        <div className="max-w-4xl mx-auto text-center">
          <h2 className="text-3xl sm:text-4xl font-bold text-white mb-6">
            Ready to Start Learning?
          </h2>
          <p className="text-xl text-primary-100 mb-8">
            Join thousands of students already learning on our platform
          </p>
          <button className="px-8 py-4 bg-white hover:bg-gray-100 text-primary-600 font-bold rounded-xl transition-colors shadow-xl">
            Get Started Now
          </button>
        </div>
      </section>
    </main>
  );
}
