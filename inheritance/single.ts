
// Parent class
class Animal {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    eat(): void {
        console.log(this.name + " is eating.");
    }
}

// Child class
class Dog extends Animal {
    breed: string;

    constructor(name: string, breed: string) {
        super(name);
        this.breed = breed;
    }

    bark(): void {
        console.log(this.name + " is barking.");
    }
}

// Object creation
const dog = new Dog("Tommy", "Labrador");

dog.eat();
dog.bark();

console.log("Breed:", dog.breed);
