// First interface
interface Camera {
    takePhoto(): void;
    recordVideo(): void;
}

// Second interface
interface MusicPlayer {
    playMusic(): void;
    stopMusic(): void;
}

// Class implementing two interfaces
class SmartPhone implements Camera, MusicPlayer {
    brand: string;

    constructor(brand: string) {
        this.brand = brand;
    }

    makeCall(): void {
        console.log("Making a phone call");
    }

    takePhoto(): void {
        console.log("Taking a photo");
    }

    recordVideo(): void {
        console.log("Recording a video");
    }

    playMusic(): void {
        console.log("Playing music");
    }

    stopMusic(): void {
        console.log("Music stopped");
    }
}

// Object creation
const phone = new SmartPhone("Samsung");

console.log("Brand:", phone.brand);
phone.makeCall();
phone.takePhoto();
phone.recordVideo();
phone.playMusic();
phone.stopMusic();


// Diagram 2: Payment → Printable + Refundable

interface Printable {
    printReceipt(): void;
}

interface Refundable {
    processRefund(): void;
}

class Payment implements Printable, Refundable {
    amount: number;
    transactionId: string;

    constructor(amount: number, transactionId: string) {
        this.amount = amount;
        this.transactionId = transactionId;
    }

    makePayment(): void {
        console.log("Payment completed:", this.amount);
    }

    printReceipt(): void {
        console.log("Receipt printed");
        console.log("Transaction ID:", this.transactionId);
    }

    processRefund(): void {
        console.log("Refund processed:", this.amount);
    }
}

// Object creation
const payment = new Payment(500, "TXN101");

payment.makePayment();
payment.printReceipt();
payment.processRefund();