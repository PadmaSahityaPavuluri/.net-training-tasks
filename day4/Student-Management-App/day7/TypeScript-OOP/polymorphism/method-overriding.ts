// Parent class
class Payment {
    amount: number;

    constructor(amount: number) {
        this.amount = amount;
    }

    pay(): void {
        console.log("Processing payment");
    }
}

// Child class 1
class UPI extends Payment {
    upiId: string;

    constructor(amount: number, upiId: string) {
        super(amount);
        this.upiId = upiId;
    }

    override pay(): void {
        console.log("UPI Payment");
        console.log("UPI ID:", this.upiId);
        console.log("Amount:", this.amount);
    }
}

// Child class 2
class CreditCard extends Payment {
    cardNumber: string;

    constructor(amount: number, cardNumber: string) {
        super(amount);
        this.cardNumber = cardNumber;
    }

    override pay(): void {
        console.log("Credit Card Payment");
        console.log("Card Number:", this.cardNumber);
        console.log("Amount:", this.amount);
    }
}

// Child class 3
class NetBanking extends Payment {
    bankName: string;

    constructor(amount: number, bankName: string) {
        super(amount);
        this.bankName = bankName;
    }

    override pay(): void {
        console.log("Net Banking Payment");
        console.log("Bank Name:", this.bankName);
        console.log("Amount:", this.amount);
    }
}

// Runtime polymorphism
const payments: Payment[] = [
    new UPI(500, "deepthi@upi"),
    new CreditCard(1000, "123456789"),
    new NetBanking(1500, "SBI")
];

for (const payment of payments) {
    payment.pay();
    console.log("----------------");
}
// Parent class
class Restaurant {
    restaurantName: string;

    constructor(restaurantName: string) {
        this.restaurantName = restaurantName;
    }

    prepareFood(): void {
        console.log("Restaurant is preparing food");
    }
}

// Child class 1
class PizzaRestaurant extends Restaurant {
    pizzaType: string;

    constructor(restaurantName: string, pizzaType: string) {
        super(restaurantName);
        this.pizzaType = pizzaType;
    }

    override prepareFood(): void {
        console.log(this.restaurantName);
        console.log("Preparing Pizza:", this.pizzaType);
    }
}

// Child class 2
class BiryaniRestaurant extends Restaurant {
    biryaniType: string;

    constructor(restaurantName: string, biryaniType: string) {
        super(restaurantName);
        this.biryaniType = biryaniType;
    }

    override prepareFood(): void {
        console.log(this.restaurantName);
        console.log("Preparing Biryani:", this.biryaniType);
    }
}

// Child class 3
class BurgerRestaurant extends Restaurant {
    burgerType: string;

    constructor(restaurantName: string, burgerType: string) {
        super(restaurantName);
        this.burgerType = burgerType;
    }

    override prepareFood(): void {
        console.log(this.restaurantName);
        console.log("Preparing Burger:", this.burgerType);
    }
}

// Runtime polymorphism
const restaurants: Restaurant[] = [
    new PizzaRestaurant("Dominos", "Cheese Pizza"),
    new BiryaniRestaurant("Paradise", "Chicken Biryani"),
    new BurgerRestaurant("Burger King", "Veg Burger")
];

for (const restaurant of restaurants) {
    restaurant.prepareFood();
    console.log("----------------");
}