"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Parent class
class Vehicle {
    brand;
    constructor(brand) {
        this.brand = brand;
    }
    start() {
        console.log(this.brand + " vehicle started.");
    }
}
// First child class
class Car extends Vehicle {
    drive() {
        console.log("Car is driving.");
    }
}
// Second child class
class Bike extends Vehicle {
    ride() {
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
//# sourceMappingURL=hierarchical.js.map