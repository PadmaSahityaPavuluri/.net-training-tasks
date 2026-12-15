
// Parent class
class Vehicle {
    brand: string;

    constructor(brand: string) {
        this.brand = brand;
    }

    start(): void {
        console.log(this.brand + " vehicle started.");
    }
}

// First child class
class Car extends Vehicle {
    drive(): void {
        console.log("Car is driving.");
    }
}

// Second child class
class Bike extends Vehicle {
    ride(): void {
        console.log("Bike is riding.");
    }
}

// Objects
const car = new Car("Toyota");
const bike = new Bike("Honda");

car.start();
car.drive();

bike.start();
bike.ride();
