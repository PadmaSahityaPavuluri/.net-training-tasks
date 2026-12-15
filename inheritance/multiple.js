"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
// Implementing multiple interfaces
class SmartPhone {
    takePhoto() {
        console.log("Photo captured.");
    }
    playMusic() {
        console.log("Playing music.");
    }
}
// Object creation
const phone = new SmartPhone();
phone.takePhoto();
phone.playMusic();
//# sourceMappingURL=multiple.js.map