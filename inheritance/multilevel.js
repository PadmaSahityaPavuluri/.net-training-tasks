"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Base class
class Person {
    name;
    constructor(name) {
        this.name = name;
    }
    displayName() {
        console.log("Name:", this.name);
    }
}
// Derived class
class Employee extends Person {
    employeeId;
    constructor(name, employeeId) {
        super(name);
        this.employeeId = employeeId;
    }
    displayEmployee() {
        console.log("Employee ID:", this.employeeId);
    }
}
// Further derived class
class Manager extends Employee {
    department;
    constructor(name, employeeId, department) {
        super(name, employeeId);
        this.department = department;
    }
    displayManager() {
        console.log("Department:", this.department);
    }
}
// Object creation
const manager = new Manager("Sahitya", 101, "IT");
manager.displayName();
manager.displayEmployee();
manager.displayManager();
//# sourceMappingURL=multilevel.js.map