"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Parent class
class Animal {
    sound() {
        console.log("Animal makes a sound.");
    }
}
// Child class 1
class Dog extends Animal {
    sound() {
        console.log("Dog barks.");
    }
}
// Child class 2
class Cat extends Animal {
    sound() {
        console.log("Cat meows.");
    }
}
// Runtime polymorphism
const animals = [
    new Animal(),
    new Dog(),
    new Cat()
];
for (const animal of animals) {
    animal.sound();
}
//# sourceMappingURL=method-overriding.js.map