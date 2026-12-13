
import { User } from "./User";
import { Product } from "./Product";
import { ShoppingUtils } from "../utils/ShoppingUtils";

export class Customer extends User {

    private orders: string[] = [];

    constructor(
        userId: number,
        name: string,
        email: string
    ) {
        super(userId, name, email);
    }

    displayRole(): void {
        console.log(`${this.name} is a Customer.`);
    }

    viewProducts(products: Product[]): void {
        console.log("\nAvailable Products:");

        products.forEach(product => {
            product.displayProduct();
        });
    }

    // Method overloading

    placeOrder(productName: string): void;

    placeOrder(productName: string, quantity: number): void;

    placeOrder(
        productName: string,
        quantity: number,
        couponCode: string
    ): void;

    // Method implementation

    placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {

        const total = ShoppingUtils.calculateTotal(
            500,
            quantity
        );

        let finalAmount = total;

        if (couponCode) {
            finalAmount = ShoppingUtils.calculateDiscount(
                total,
                10
            );
        }

        const orderId = ShoppingUtils.generateOrderId();

        const orderDetails =
            `Order ID: ${orderId}, Product: ${productName}, Quantity: ${quantity}, Total: ₹${finalAmount}`;

        this.orders.push(orderDetails);

        console.log("\nOrder placed successfully!");
        console.log(orderDetails);

        if (couponCode) {
            console.log(`Coupon Applied: ${couponCode}`);
        }
    }

    getOrders(): string[] {
        return [...this.orders];
    }
}
