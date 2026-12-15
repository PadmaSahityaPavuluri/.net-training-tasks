"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Parent class
class Animal {
    name;
    constructor(name) {
        this.name = name;
    }
    eat() {
        console.log(this.name + " is eating.");
    }
}
// Child class
class Dog extends Animal {
    breed;
    constructor(name, breed) {
        super(name);
        this.breed = breed;
    }
    bark() {
        console.log(this.name + " is barking.");
    }
}
// Object creation
const dog = new Dog("Tommy", "Labrador");
dog.eat();
dog.bark();
console.log("Breed:", dog.breed);
//# sourceMappingURL=single.js.map