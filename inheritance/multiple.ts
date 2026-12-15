
// First interface
interface Camera {
    takePhoto(): void;
}

// Second interface
interface MusicPlayer {
    playMusic(): void;
}

// Implementing multiple interfaces
class SmartPhone implements Camera, MusicPlayer {

    takePhoto(): void {
        console.log("Photo captured.");
    }

    playMusic(): void {
        console.log("Playing music.");
    }
}

// Object creation
const phone = new SmartPhone();

phone.takePhoto();
phone.playMusic();
