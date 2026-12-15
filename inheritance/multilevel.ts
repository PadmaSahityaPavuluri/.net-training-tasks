
// Base class
class Person {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    displayName(): void {
        console.log("Name:", this.name);
    }
}

// Derived class
class Employee extends Person {
    employeeId: number;

    constructor(name: string, employeeId: number) {
        super(name);
        this.employeeId = employeeId;
    }

    displayEmployee(): void {
        console.log("Employee ID:", this.employeeId);
    }
}

// Further derived class
class Manager extends Employee {
    department: string;

    constructor(
        name: string,
        employeeId: number,
        department: string
    ) {
        super(name, employeeId);
        this.department = department;
    }

    displayManager(): void {
        console.log("Department:", this.department);
    }
}

// Object creation
const manager = new Manager("Sahitya", 101, "IT");

manager.displayName();
manager.displayEmployee();
manager.displayManager();
