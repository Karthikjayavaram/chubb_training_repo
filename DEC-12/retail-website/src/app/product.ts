import { Service } from '@angular/core';

@Service()
export class Product {

  
products = [
  {
    id: 101,
    name: 'HP Pavilion Laptop',
    price: 55999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/0/300/250',
    rating: 4.5,
    discount: 10,
    description: 'Powerful laptop for work and entertainment.'
  },
  {
    id: 102,
    name: 'Samsung Galaxy S24',
    price: 45999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/160/300/250',
    rating: 4.6,
    discount: 15,
    description: 'Premium smartphone with excellent camera quality.'
  },
  {
    id: 103,
    name: 'Sony Wireless Headphones',
    price: 2999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/250/300/250',
    rating: 4.3,
    discount: 20,
    description: 'Comfortable wireless headphones with clear sound.'
  },
  {
    id: 104,
    name: 'Apple Smart Watch',
    price: 24999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/175/300/250',
    rating: 4.7,
    discount: 12,
    description: 'Smart watch with fitness tracking features.'
  },
  {
    id: 105,
    name: 'Nike Running Shoes',
    price: 3999,
    category: 'Fashion',
    image: 'https://picsum.photos/id/21/300/250',
    rating: 4.4,
    discount: 25,
    description: 'Lightweight shoes for everyday running.'
  },
  {
    id: 106,
    name: 'Casual Cotton T-Shirt',
    price: 799,
    category: 'Fashion',
    image: 'https://picsum.photos/id/100/300/250',
    rating: 4.2,
    discount: 10,
    description: 'Comfortable cotton t-shirt.'
  },
  {
    id: 107,
    name: 'The Psychology of Money',
    price: 399,
    category: 'Books',
    image: 'https://picsum.photos/id/24/300/250',
    rating: 4.8,
    discount: 5,
    description: 'A popular book about money and financial behaviour.'
  },
  {
    id: 108,
    name: 'Prestige Electric Kettle',
    price: 1499,
    category: 'Home Appliances',
    image: 'https://picsum.photos/id/30/300/250',
    rating: 4.1,
    discount: 15,
    description: 'Electric kettle for everyday use.'
  },
  {
    id: 109,
    name: 'Dell Wireless Mouse',
    price: 899,
    category: 'Electronics',
    image: 'https://picsum.photos/id/119/300/250',
    rating: 4.3,
    discount: 10,
    description: 'Ergonomic wireless mouse.'
  },
  {
    id: 110,
    name: 'Canon DSLR Camera',
    price: 48999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/250/300/250',
    rating: 4.7,
    discount: 12,
    description: 'Capture beautiful high-quality photographs.'
  },
  {
    id: 111,
    name: 'Adidas Sports Jacket',
    price: 2499,
    category: 'Fashion',
    image: 'https://picsum.photos/id/183/300/250',
    rating: 4.4,
    discount: 20,
    description: 'Stylish sports jacket for everyday use.'
  },
  {
    id: 112,
    name: 'Levis Denim Jeans',
    price: 1999,
    category: 'Fashion',
    image: 'https://picsum.photos/id/175/300/250',
    rating: 4.5,
    discount: 15,
    description: 'Classic denim jeans with a comfortable fit.'
  },
  {
    id: 113,
    name: 'Atomic Habits',
    price: 499,
    category: 'Books',
    image: 'https://picsum.photos/id/24/300/250',
    rating: 4.9,
    discount: 10,
    description: 'Learn how small habits create remarkable results.'
  },
  {
    id: 114,
    name: 'Philips Air Fryer',
    price: 6999,
    category: 'Home Appliances',
    image: 'https://picsum.photos/id/225/300/250',
    rating: 4.6,
    discount: 18,
    description: 'Cook delicious food with less oil.'
  },
  {
    id: 115,
    name: 'LG Smart Television',
    price: 38999,
    category: 'Electronics',
    image: 'https://picsum.photos/id/180/300/250',
    rating: 4.5,
    discount: 14,
    description: 'Smart television with stunning picture quality.'
  },
  {
    id: 116,
    name: 'Puma Casual Sneakers',
    price: 2999,
    category: 'Fashion',
    image: 'https://picsum.photos/id/21/300/250',
    rating: 4.3,
    discount: 20,
    description: 'Comfortable sneakers with a modern design.'
  },
  {
    id: 117,
    name: 'Rich Dad Poor Dad',
    price: 349,
    category: 'Books',
    image: 'https://picsum.photos/id/24/300/250',
    rating: 4.7,
    discount: 8,
    description: 'A book about financial education and investing.'
  },
  {
    id: 118,
    name: 'Samsung Microwave Oven',
    price: 8999,
    category: 'Home Appliances',
    image: 'https://picsum.photos/id/250/300/250',
    rating: 4.4,
    discount: 15,
    description: 'Convenient microwave oven for your kitchen.'
  },
  {
    id: 119,
    name: 'JBL Bluetooth Speaker',
    price: 3499,
    category: 'Electronics',
    image: 'https://picsum.photos/id/145/300/250',
    rating: 4.6,
    discount: 20,
    description: 'Portable speaker with powerful sound.'
  },
  {
    id: 120,
    name: 'Woodland Leather Wallet',
    price: 1299,
    category: 'Fashion',
    image: 'https://picsum.photos/id/21/300/250',
    rating: 4.2,
    discount: 10,
    description: 'Durable wallet with a classic design.'
  }
];

   searchProducts(keyword: string) {
  const searchText = keyword.trim().toLowerCase();

  if (!searchText) {
    return this.products;
  }

  return this.products.filter(pro =>
    pro.name.toLowerCase().includes(searchText) ||
    pro.category.toLowerCase().includes(searchText)
  );
}

}
