
// =====================================
// HOME PAGE
// =====================================

// Retrieve login session
const loggedInUsername = sessionStorage.getItem("loggedInUser");

// Retrieve registered user
const storedUser = localStorage.getItem("registeredUser");
console.log("Session:", loggedInUsername);
console.log("Registered User:", storedUser);


// Check authentication before accessing home page
if (!loggedInUsername || !storedUser) {

    window.location.replace("login.html");

} else {

    const user = JSON.parse(storedUser);

    // Verify that session belongs to registered user
    if (loggedInUsername !== user.username) {

        sessionStorage.removeItem("loggedInUser");
        window.location.replace("login.html");

    } else {

        // DOM Selectors
        const welcomeMessage = document.getElementById("welcomeMessage");
        const displayName = document.getElementById("displayName");
        const displayUsername = document.getElementById("displayUsername");
        const displayEmail = document.getElementById("displayEmail");

        // Display user information using textContent
        welcomeMessage.textContent = "Welcome, " + user.fullName + "!";
        displayName.textContent = user.fullName;
        displayUsername.textContent = user.username;
        displayEmail.textContent = user.email;

        // Dynamic CSS manipulation
        welcomeMessage.style.color = "#667eea";

        // Demonstrating innerHTML with static content
        document.querySelector(".subtitle").innerHTML =
            "<strong>You have successfully logged in!</strong>";

        // LOGOUT BUTTON EVENT
        const logoutBtn = document.getElementById("logoutBtn");

        logoutBtn.addEventListener("click", function () {

            // Remove login session
            sessionStorage.removeItem("loggedInUser");

            // Redirect to login page
            window.location.replace("login.html");
        });

        console.log("Home page loaded successfully!");
        console.log("Current user:", user);
    }
}

// =====================================
// STORAGE METHODS DEMONSTRATION
// =====================================

// LOCAL STORAGE METHODS

// setItem()
// localStorage.setItem("key", "value");

// getItem()
// console.log(localStorage.getItem("key"));

// removeItem()
// localStorage.removeItem("key");

// clear()
// localStorage.clear();

// SESSION STORAGE METHODS

// setItem()
// sessionStorage.setItem("key", "value");

// getItem()
// console.log(sessionStorage.getItem("key"));

// removeItem()
// sessionStorage.removeItem("key");

// clear()
// sessionStorage.clear();

// IMPORTANT:
// clear() deletes ALL data in that storage area.
// These examples are commented to protect user registration
// and login information.
