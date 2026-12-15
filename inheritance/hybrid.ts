
// Base class
class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayPerson(): void {
        console.log("Name:", this.name);
    }
}

// Hierarchical child 1
class Student extends Person {
    studentId: number;

    constructor(name: string, studentId: number) {
        super(name);
        this.studentId = studentId;
    }

    displayStudent(): void {
        console.log("Student ID:", this.studentId);
    }
}

// Hierarchical child 2
class Teacher extends Person {
    subject: string;

    constructor(name: string, subject: string) {
        super(name);
        this.subject = subject;
    }

    displayTeacher(): void {
        console.log("Subject:", this.subject);
    }
}

// Multilevel inheritance
class ClassMonitor extends Student {
    section: string;

    constructor(
        name: string,
        studentId: number,
        section: string
    ) {
        super(name, studentId);
        this.section = section;
    }

    displayMonitor(): void {
        console.log("Section:", this.section);
    }
}

// Objects
const student = new Student("Ravi", 201);
const teacher = new Teacher("Priya", "Mathematics");
const monitor = new ClassMonitor("Arun", 202, "A");

console.log("Student Details:");
student.displayPerson();
student.displayStudent();

console.log("\nTeacher Details:");
teacher.displayPerson();
teacher.displayTeacher();

console.log("\nClass Monitor Details:");
monitor.displayPerson();
monitor.displayStudent();
monitor.displayMonitor();
