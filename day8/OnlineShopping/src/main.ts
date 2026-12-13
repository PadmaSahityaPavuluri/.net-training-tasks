
import { Admin } from "./models/Admin";
import { Customer } from "./models/Customer";
import { Product } from "./models/Product";
import { Order } from "./models/Order";

import { Storage } from "./generics/Storage";
import { ShoppingUtils } from "./utils/ShoppingUtils";

// Create Admin object
const admin = new Admin(
    101,
    "Deepthi",
    "admin@gmail.com"
);

console.log("\n===== ADMIN DETAILS =====");

admin.login();
admin.displayRole();

// Create Products
const product1 = new Product(1, "Laptop", 50000);
const product2 = new Product(2, "Mobile", 20000);
const product3 = new Product(3, "Headphones", 1500);

// Admin operations
console.log("\n===== PRODUCT MANAGEMENT =====");

admin.addProduct(product1);
admin.addProduct(product2);
admin.addProduct(product3);

// Update product
const updatedProduct = new Product(
    2,
    "Samsung Mobile",
    25000
);

admin.updateProduct(updatedProduct);

// Display products
console.log("\n===== AVAILABLE PRODUCTS =====");

const products = admin.viewProducts();

products.forEach(product => {
    product.displayProduct();
});

// Create Customer
const customer = new Customer(
    201,
    "Sai",
    "customer@gmail.com"
);

console.log("\n===== CUSTOMER DETAILS =====");

customer.login();
customer.displayRole();

// Customer views products
customer.viewProducts(products);

// Method overloading
console.log("\n===== PLACE ORDERS =====");

customer.placeOrder("Laptop");

customer.placeOrder("Mobile", 2);

customer.placeOrder("Headphones", 3, "SAVE10");

// Delete product
console.log("\n===== DELETE PRODUCT =====");

admin.deleteProduct(3);

// Encapsulation demonstration
console.log("\n===== ENCAPSULATION =====");

const product4 = new Product(
    4,
    "Keyboard",
    1000
);

console.log("Product Name:", product4.getProductName());
console.log("Product Price:", product4.getPrice());

product4.setPrice(1200);

console.log("Updated Price:", product4.getPrice());

// Generics demonstration
console.log("\n===== GENERIC STORAGE =====");

// Product Storage
const productStorage = new Storage<Product>();

productStorage.addItem(product1);
productStorage.addItem(product2);

console.log("Stored Products:");
productStorage.getAllItems().forEach(p => {
    p.displayProduct();
});

// Customer Storage
const customerStorage = new Storage<Customer>();

customerStorage.addItem(customer);

console.log("Stored Customers:");
console.log(customerStorage.getItem(0).name);

// Order Storage
const orderStorage = new Storage<Order>();

const order = new Order(
    ShoppingUtils.generateOrderId(),
    customer.name,
    "Laptop",
    1,
    50000
);

orderStorage.addItem(order);

orderStorage.getItem(0).displayOrder();

// Namespace demonstration
console.log("\n===== SHOPPING UTILITIES =====");

const total = ShoppingUtils.calculateTotal(1000, 3);

console.log("Total Amount: ₹" + total);

const discount = ShoppingUtils.calculateDiscount(
    total,
    10
);

console.log("Amount After 10% Discount: ₹" + discount);

console.log("\n===== APPLICATION COMPLETED =====");
