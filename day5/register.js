
// =====================================
// USER REGISTRATION
// =====================================

// DOM Selectors
const registerForm = document.getElementById("registerForm");
const message = document.getElementById("message");

const fullName = document.getElementById("fullName");
const username = document.getElementById("username");
const email = document.getElementById("email");
const password = document.getElementById("password");
const confirmPassword = document.getElementById("confirmPassword");

// DOM Manipulation using createElement()
const hint = document.createElement("small");

hint.textContent = "Password must contain at least 6 characters.";
hint.style.color = "#667eea";

password.insertAdjacentElement("afterend", hint);

// ATTRIBUTE WAY OF EVENT HANDLING
// This function is called by onmouseover in HTML.
function highlightCard(element) {
    element.style.border = "2px solid #667eea";
}

// PROPERTY WAY OF EVENT HANDLING
username.onchange = function () {
    console.log("Username entered:", username.value);
};

// KEYBOARD EVENT using addEventListener()
password.addEventListener("keyup", function () {
    if (password.value.length < 6) {
        password.style.borderColor = "red";
    } else {
        password.style.borderColor = "green";
    }
});

// MOUSE EVENT
registerForm.addEventListener("mouseenter", function () {
    console.log("Mouse entered registration form");
});

// FORM EVENT
registerForm.addEventListener("submit", function (event) {

    // Prevent default form submission
    event.preventDefault();

    // Reading input values
    const nameValue = fullName.value.trim();
    const usernameValue = username.value.trim();
    const emailValue = email.value.trim();
    const passwordValue = password.value;
    const confirmValue = confirmPassword.value;

    // Validation
    if (!nameValue || !usernameValue || !emailValue ||
        !passwordValue || !confirmValue) {

        showMessage("All fields are required!", "error");
        return;
    }

    if (!/^[a-zA-Z0-9_]{3,20}$/.test(usernameValue)) {
        showMessage("Username must be 3-20 characters (letters, numbers or _).", "error");
        return;
    }

    if (!registerForm.querySelector("#email").checkValidity()) {
        showMessage("Please enter a valid email address.", "error");
        return;
    }

    if (passwordValue.length < 6) {
        showMessage("Password must contain at least 6 characters.", "error");
        return;
    }

    if (passwordValue !== confirmValue) {
        showMessage("Passwords do not match!", "error");
        return;
    }

    // Check existing registration
    const existingUser = localStorage.getItem("registeredUser");

    if (existingUser) {
        const savedUser = JSON.parse(existingUser);

        if (savedUser.username === usernameValue) {
            showMessage("Username already exists!", "error");
            return;
        }

        if (savedUser.email.toLowerCase() === emailValue.toLowerCase()) {
            showMessage("Email already registered!", "error");
            return;
        }
    }

    // Create user object
    const user = {
        fullName: nameValue,
        username: usernameValue,
        email: emailValue,
        password: passwordValue
    };

    // LOCAL STORAGE: Store registration details
    localStorage.setItem("registeredUser", JSON.stringify(user));

    // Retrieve registered user
    console.log(
        "Registered User:",
        JSON.parse(localStorage.getItem("registeredUser"))
    );

    // Remove a temporary storage item
    localStorage.setItem("temporaryData", "Test");
    localStorage.removeItem("temporaryData");

    // DOM: Change HTML content
    message.innerHTML = "<strong>Registration Successful!</strong>";

    message.className = "success";

    // Remove dynamically created hint
    hint.remove();

    // Navigate to login page
    setTimeout(function () {
        window.location.href = "login.html";
    }, 1000);
});

// Message display function
function showMessage(text, type) {
    message.textContent = text;
    message.className = type;
}
