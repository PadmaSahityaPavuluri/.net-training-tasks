
import { User } from "./User";
import { Product } from "./Product";
import { ProductOperations } from "../interfaces/ProductOperations";

export class Admin extends User implements ProductOperations {

    private products: Product[] = [];

    constructor(
        userId: number,
        name: string,
        email: string
    ) {
        super(userId, name, email);
    }

    displayRole(): void {
        console.log(`${this.name} is an Admin.`);
    }

    addProduct(product: Product): void {
        this.products.push(product);
        console.log("Product added successfully.");
    }

    updateProduct(product: Product): void {
        const existing = this.products.find(
            p => p.getProductId() === product.getProductId()
        );

        if (existing) {
            existing.setProductName(product.getProductName());
            existing.setPrice(product.getPrice());

            console.log("Product updated successfully.");
        } else {
            console.log("Product not found.");
        }
    }

    deleteProduct(productId: number): void {
        const index = this.products.findIndex(
            p => p.getProductId() === productId
        );

        if (index !== -1) {
            this.products.splice(index, 1);
            console.log("Product deleted successfully.");
        } else {
            console.log("Product not found.");
        }
    }

    viewProducts(): Product[] {
        return [...this.products];
    }
}
