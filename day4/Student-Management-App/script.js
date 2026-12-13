
// ==========================================
// 1. JAVASCRIPT INTRODUCTION AND TOKENS
// ==========================================

// Identifier: studentName
// Keyword: const
// Literal: "Padma Sahitya"
// Operator: =
// Separator: ; , ( ) { }
// Comment: text written after //

// Creating student variables
const studentName = "Padma Sahitya";
const rollNumber = 101;
const course = "B.Tech ECE - IoT";

console.log("===== JAVASCRIPT TOKENS =====");
console.log("Student Name:", studentName);
console.log("Roll Number:", rollNumber);
console.log("Course:", course);


// ==========================================
// 2. VARIABLES: var, let and const
// ==========================================

console.log("===== VARIABLES =====");

// VAR: Can be redeclared and reassigned
var college = "Seshadri Rao Engineering College";
var college = "Seshadri Rao Gudlavalleru Engineering College";

college = "Seshadri Rao Gudlavalleru Engineering College";

console.log("Var College:", college);

// LET: Can be reassigned but cannot be redeclared
let marks = 85;
marks = 92;

console.log("Let Marks:", marks);

// CONST: Cannot be reassigned or redeclared
const department = "Internet of Things";

console.log("Const Department:", department);

// Demonstrating block scope
{
    var studentAge = 20;
    let semester = 8;
    const section = "A";

    console.log("Inside Block:", studentAge);
    console.log("Semester:", semester);
    console.log("Section:", section);
}

console.log("Var outside block:", studentAge);

// let and const are not accessible outside their block
// Uncomment the following lines individually to see errors:
// console.log(semester);
// console.log(section);


// ==========================================
// 3. HOISTING
// ==========================================

console.log("===== HOISTING =====");

// Example 1: VAR HOISTING

console.log("Var before declaration:", attendance);

var attendance = 90;

console.log("Var after declaration:", attendance);

// JavaScript hoists var declarations
// Its initial value is undefined.

// Example 2: LET HOISTING

try {
    console.log(percentage);
    let percentage = 85;
} catch (error) {
    console.log("Let Hoisting Error:", error.message);
}

// let is hoisted but cannot be accessed
// before initialization (Temporal Dead Zone).

// Example 3: CONST HOISTING

try {
    console.log(grade);
    const grade = "A";
} catch (error) {
    console.log("Const Hoisting Error:", error.message);
}

// const also has a Temporal Dead Zone
// before initialization.


// ==========================================
// 4. JAVASCRIPT DATA TYPES
// ==========================================

console.log("===== DATA TYPES =====");

let studentMarks = 95;                  // Number
let student = "Padma Sahitya";          // String
let isPassed = true;                    // Boolean
let result;                             // Undefined
let scholarship = null;                 // Null
let bigNumber = 12345678901234567890n;  // BigInt
let uniqueId = Symbol("studentId");     // Symbol

let studentDetails = {                  // Object
    name: "Padma Sahitya",
    age: 20,
    course: "ECE - IoT",
    marks: 95
};

// Displaying data types using typeof

console.log("Number:", typeof studentMarks);
console.log("String:", typeof student);
console.log("Boolean:", typeof isPassed);
console.log("Undefined:", typeof result);
console.log("Null:", typeof scholarship);
console.log("BigInt:", typeof bigNumber);
console.log("Symbol:", typeof uniqueId);
console.log("Object:", typeof studentDetails);

// Note: typeof null returns "object"
// This is a historical JavaScript behavior.


// ==========================================
// 5. ARRAYS AND BUILT-IN FUNCTIONS
// ==========================================

let students = [
    "Anusha",
    "Bhavya",
    "Charan",
    "Divya",
    "Harika",
    "Kiran",
    "Manoj",
    "Pavani",
    "Rahul",
    "Sahitya"
];

console.log("===== ORIGINAL ARRAY =====");
console.log(students);

// PUSH: Adds element at the end
console.log("PUSH:");
let pushArray = [...students];
pushArray.push("Teja");
console.log(pushArray);

// POP: Removes last element
console.log("POP:");
let popArray = [...students];
popArray.pop();
console.log(popArray);

// SHIFT: Removes first element
console.log("SHIFT:");
let shiftArray = [...students];
shiftArray.shift();
console.log(shiftArray);

// UNSHIFT: Adds element at the beginning
console.log("UNSHIFT:");
let unshiftArray = [...students];
unshiftArray.unshift("Akhila");
console.log(unshiftArray);

// SLICE: Extracts a portion without changing original
console.log("SLICE:");
let sliceArray = students.slice(2, 6);
console.log(sliceArray);
console.log("Original:", students);

// SPLICE: Adds/removes elements
console.log("SPLICE:");
let spliceArray = [...students];
spliceArray.splice(2, 1, "Chandana");
console.log(spliceArray);

// INDEXOF: Returns the index of an element
console.log("INDEXOF:");
console.log(students.indexOf("Divya"));

// INCLUDES: Checks whether an element exists
console.log("INCLUDES:");
console.log(students.includes("Rahul"));

// JOIN: Converts array into a string
console.log("JOIN:");
console.log(students.join(", "));

// CONCAT: Combines two arrays
console.log("CONCAT:");
let newStudents = ["Tarun", "Varun"];
let combinedStudents = students.concat(newStudents);
console.log(combinedStudents);

// REVERSE: Reverses array order
console.log("REVERSE:");
let reverseArray = [...students];
reverseArray.reverse();
console.log(reverseArray);

// SORT: Sorts array alphabetically
console.log("SORT:");
let sortedArray = [...students];
sortedArray.sort();
console.log(sortedArray);

// FOREACH: Executes a function for every element
console.log("FOREACH:");
students.forEach(function(name) {
    console.log("Student:", name);
});

// MAP: Creates a new transformed array
console.log("MAP:");
let upperNames = students.map(function(name) {
    return name.toUpperCase();
});
console.log(upperNames);

// FILTER: Returns elements matching a condition
console.log("FILTER:");
let filteredNames = students.filter(function(name) {
    return name.length > 5;
});
console.log(filteredNames);

// FIND: Returns the first matching element
console.log("FIND:");
let foundStudent = students.find(function(name) {
    return name.startsWith("P");
});
console.log(foundStudent);


// ==========================================
// DISPLAY INFORMATION ON HTML PAGE
// ==========================================

// Student information
document.getElementById("studentInfo").innerHTML = `
    <p><strong>Name:</strong> ${studentName}</p>
    <p><strong>Roll Number:</strong> ${rollNumber}</p>
    <p><strong>Course:</strong> ${course}</p>
    <p><strong>Marks:</strong> ${studentMarks}</p>
    <p><strong>Result:</strong> ${isPassed ? "Passed" : "Failed"}</p>
`;

// Data types
document.getElementById("dataTypes").innerHTML = `
    <p>Number: ${typeof studentMarks}</p>
    <p>String: ${typeof student}</p>
    <p>Boolean: ${typeof isPassed}</p>
    <p>Undefined: ${typeof result}</p>
    <p>Null: ${typeof scholarship}</p>
    <p>BigInt: ${typeof bigNumber}</p>
    <p>Symbol: ${typeof uniqueId}</p>
    <p>Object: ${typeof studentDetails}</p>
`;

// Student names
document.getElementById("studentNames").textContent =
    students.join(" | ");


// ==========================================
// BUTTON FUNCTION: ARRAY DEMONSTRATION
// ==========================================

function runArrayDemo() {
    let output = `
Original Array:
${students.join(", ")}

PUSH:
${[...students, "Teja"].join(", ")}

POP:
${students.slice(0, -1).join(", ")}

SHIFT:
${students.slice(1).join(", ")}

UNSHIFT:
${["Akhila", ...students].join(", ")}

SLICE:
${students.slice(2, 6).join(", ")}

SPLICE:
${(() => {
    let arr = [...students];
    arr.splice(2, 1, "Chandana");
    return arr.join(", ");
})()}

INDEXOF Divya:
${students.indexOf("Divya")}

INCLUDES Rahul:
${students.includes("Rahul")}

JOIN:
${students.join(" - ")}

CONCAT:
${students.concat(["Tarun", "Varun"]).join(", ")}

REVERSE:
${[...students].reverse().join(", ")}

SORT:
${[...students].sort().join(", ")}

MAP:
${students.map(name => name.toUpperCase()).join(", ")}

FILTER (Names > 5 characters):
${students.filter(name => name.length > 5).join(", ")}

FIND (Name starting with P):
${students.find(name => name.startsWith("P"))}
`;

    document.getElementById("arrayOutput").textContent = output;

    console.log("Array demonstration completed!");
}

console.log("===== APPLICATION LOADED SUCCESSFULLY =====");
