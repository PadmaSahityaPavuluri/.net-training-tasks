
export class Order {
    constructor(
        public orderId: string,
        public customerName: string,
        public productName: string,
        public quantity: number,
        public totalAmount: number
    ) {}

    displayOrder(): void {
        console.log("Order Details:");
        console.log("Order ID:", this.orderId);
        console.log("Customer:", this.customerName);
        console.log("Product:", this.productName);
        console.log("Quantity:", this.quantity);
        console.log("Total Amount: ₹" + this.totalAmount);
    }
}
