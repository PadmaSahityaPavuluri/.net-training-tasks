
export class Product {
    private productId: number;
    private productName: string;
    private price: number;

    constructor(
        productId: number,
        productName: string,
        price: number
    ) {
        this.productId = productId;
        this.productName = productName;
        this.setPrice(price);
    }

    getProductId(): number {
        return this.productId;
    }

    getProductName(): string {
        return this.productName;
    }

    setProductName(name: string): void {
        this.productName = name;
    }

    getPrice(): number {
        return this.price;
    }

    setPrice(price: number): void {
        if (price < 0) {
            throw new Error("Price cannot be negative!");
        }

        this.price = price;
    }

    displayProduct(): void {
        console.log(
            `ID: ${this.productId}, Name: ${this.productName}, Price: ₹${this.price}`
        );
    }
}
