// Parent class
class Person {
    name: string;
    age: number;

    constructor(name: string, age: number) {
        this.name = name;
        this.age = age;
    }

    displayDetails(): void {
        console.log("Name:", this.name);
        console.log("Age:", this.age);
    }
}

// Child class 1
class Student extends Person {
    rollNo: number;

    constructor(name: string, age: number, rollNo: number) {
        super(name, age);
        this.rollNo = rollNo;
    }

    attendClass(): void {
        console.log("Student is attending class");
    }
}

// Child class 2
class Teacher extends Person {
    subject: string;

    constructor(name: string, age: number, subject: string) {
        super(name, age);
        this.subject = subject;
    }

    teach(): void {
        console.log("Teacher is teaching:", this.subject);
    }
}

// Interface
interface Researcher {
    conductResearch(): void;
}

// Child class extending Student and implementing Researcher
class ResearchStudent extends Student implements Researcher {
    researchTopic: string;

    constructor(
        name: string,
        age: number,
        rollNo: number,
        researchTopic: string
    ) {
        super(name, age, rollNo);
        this.researchTopic = researchTopic;
    }

    conductResearch(): void {
        console.log("Conducting research on:", this.researchTopic);
    }

    submitThesis(): void {
        console.log("Research thesis submitted");
    }
}

// Object creation
console.log("STUDENT");

const s1 = new Student("Deepthi", 21, 101);
s1.displayDetails();
s1.attendClass();

console.log("\nTEACHER");

const t1 = new Teacher("Ravi", 35, "Computer Science");
t1.displayDetails();
t1.teach();

console.log("\nRESEARCH STUDENT");

const rs1 = new ResearchStudent(
    "Sai",
    22,
    102,
    "Artificial Intelligence"
);

rs1.displayDetails();
rs1.attendClass();
rs1.conductResearch();
rs1.submitThesis();


// Diagram 2: E-Commerce Application

class User {
    userId: number;
    name: string;

    constructor(userId: number, name: string) {
        this.userId = userId;
        this.name = name;
    }

    login(): void {
        console.log(this.name, "logged in");
    }

    logout(): void {
        console.log(this.name, "logged out");
    }
}

class Customer extends User {
    placeOrder(): void {
        console.log("Customer placed an order");
    }

    viewOrders(): void {
        console.log("Viewing customer orders");
    }
}

class Seller extends User {
    addProduct(): void {
        console.log("Seller added a product");
    }

    manageProducts(): void {
        console.log("Managing products");
    }
}

class PremiumCustomer extends Customer {
    discount: number;

    constructor(userId: number, name: string, discount: number) {
        super(userId, name);
        this.discount = discount;
    }

    applyDiscount(): void {
        console.log("Discount applied:", this.discount, "%");
    }
}

interface Payable {
    makePayment(): void;
}

class PremiumBuyer extends PremiumCustomer implements Payable {
    membership: string;

    constructor(
        userId: number,
        name: string,
        discount: number,
        membership: string
    ) {
        super(userId, name, discount);
        this.membership = membership;
    }

    buyProduct(): void {
        console.log("Premium buyer purchased a product");
    }

    makePayment(): void {
        console.log("Premium buyer payment completed");
    }
}

// Object creation
console.log("\nCUSTOMER");

const customer = new Customer(1, "Deepthi");
customer.login();
customer.placeOrder();
customer.viewOrders();
customer.logout();

console.log("\nSELLER");

const seller = new Seller(2, "Ravi");
seller.login();
seller.addProduct();
seller.manageProducts();

console.log("\nPREMIUM CUSTOMER");

const premium = new PremiumCustomer(3, "Sai", 20);
premium.login();
premium.placeOrder();
premium.applyDiscount();

console.log("\nPREMIUM BUYER");

const buyer = new PremiumBuyer(4, "Mohan", 30, "Gold");
buyer.login();
console.log("Membership:", buyer.membership);
buyer.buyProduct();
buyer.applyDiscount();
buyer.makePayment();