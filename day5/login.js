
const loginForm = document.getElementById("loginForm");
const message = document.getElementById("message");

const loginUsername = document.getElementById("username");
const loginPassword = document.getElementById("password");

loginForm.addEventListener("submit", function(event) {

    event.preventDefault();

    const enteredUsername = loginUsername.value.trim();
    const enteredPassword = loginPassword.value;

    // Check empty fields
    if (enteredUsername === "" || enteredPassword === "") {
        message.textContent = "Please enter username and password!";
        message.style.color = "red";
        return;
    }

    // Get registered user
    const storedUser = localStorage.getItem("registeredUser");

    console.log("Stored User:", storedUser);

    if (storedUser === null) {
        message.textContent = "Please register first!";
        message.style.color = "red";
        return;
    }

    const user = JSON.parse(storedUser);

    console.log("Entered Username:", enteredUsername);
    console.log("Stored Username:", user.username);

    // Validate credentials
    if (
        enteredUsername === user.username &&
        enteredPassword === user.password
    ) {

        // Create login session
        sessionStorage.setItem("loggedInUser", user.username);

        message.textContent = "Login successful!";
        message.style.color = "green";

        console.log("Login successful!");

        // Navigate to home page
        window.location.href = "home.html";

    } else {

        message.textContent = "Invalid username or password!";
        message.style.color = "red";
    }

});
