// Parent class
class BankAccount {
    accountNumber: number;
    balance: number;

    constructor(accountNumber: number, balance: number) {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }

    deposit(amount: number): void {
        this.balance += amount;
        console.log("Deposited:", amount);
        console.log("Balance:", this.balance);
    }

    withdraw(amount: number): void {
        if (amount <= this.balance) {
            this.balance -= amount;
            console.log("Withdrawn:", amount);
            console.log("Balance:", this.balance);
        } else {
            console.log("Insufficient balance");
        }
    }
}

// Child class 1
class SavingsAccount extends BankAccount {
    interestRate: number;

    constructor(accountNumber: number, balance: number, interestRate: number) {
        super(accountNumber, balance);
        this.interestRate = interestRate;
    }

    calculateInterest(): void {
        const interest = this.balance * this.interestRate / 100;
        console.log("Interest:", interest);
    }
}

// Child class 2
class CurrentAccount extends BankAccount {
    overdraftLimit: number;

    constructor(accountNumber: number, balance: number, overdraftLimit: number) {
        super(accountNumber, balance);
        this.overdraftLimit = overdraftLimit;
    }

    checkOverdraft(): void {
        console.log("Overdraft Limit:", this.overdraftLimit);
    }
}

// Object creation
const savings = new SavingsAccount(1001, 10000, 5);

console.log("Savings Account");
savings.deposit(2000);
savings.calculateInterest();

console.log("\nCurrent Account");

const current = new CurrentAccount(2001, 15000, 5000);

current.withdraw(3000);
current.checkOverdraft();