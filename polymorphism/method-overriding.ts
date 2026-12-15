
// Parent class
class Animal {
    sound(): void {
        console.log("Animal makes a sound.");
    }
}

// Child class 1
class Dog extends Animal {
    override sound(): void {
        console.log("Dog barks.");
    }
}

// Child class 2
class Cat extends Animal {
    override sound(): void {
        console.log("Cat meows.");
    }
}

// Runtime polymorphism
const animals: Animal[] = [
    new Animal(),
    new Dog(),
    new Cat()
];

for (const animal of animals) {
    animal.sound();
}
