// Parent class
class Person {
    name: string;
    age: number;

    constructor(name: string, age: number) {
        this.name = name;
        this.age = age;
    }

    displayPerson(): void {
        console.log("Name:", this.name);
        console.log("Age:", this.age);
    }
}

// Child class
class Student extends Person {
    rollNo: number;
    course: string;

    constructor(name: string, age: number, rollNo: number, course: string) {
        super(name, age);
        this.rollNo = rollNo;
        this.course = course;
    }

    attendClass(): void {
        console.log(this.name, "is attending class");
    }
}

// Grandchild class
class GraduateStudent extends Student {
    researchTopic: string;

    constructor(
        name: string,
        age: number,
        rollNo: number,
        course: string,
        researchTopic: string
    ) {
        super(name, age, rollNo, course);
        this.researchTopic = researchTopic;
    }

    submitThesis(): void {
        console.log("Research Topic:", this.researchTopic);
        console.log("Thesis submitted successfully");
    }

    publishPaper(): void {
        console.log("Research paper published");
    }
}

// Object creation
const graduate = new GraduateStudent(
    "Deepthi", 21, 101, "CSE", "Artificial Intelligence"
);

graduate.displayPerson();
console.log("Roll Number:", graduate.rollNo);
graduate.attendClass();
graduate.submitThesis();
graduate.publishPaper();