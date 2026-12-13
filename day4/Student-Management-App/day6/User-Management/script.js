
const API_URL = "https://dummyjson.com/users";

const USERS_PER_PAGE = 10;

let allUsers = [];
let filteredUsers = [];
let currentPage = 1;

// DOM Elements
const userContainer = document.getElementById("userContainer");
const searchInput = document.getElementById("searchInput");
const genderFilter = document.getElementById("genderFilter");
const ageFilter = document.getElementById("ageFilter");
const departmentFilter = document.getElementById("departmentFilter");
const sortSelect = document.getElementById("sortSelect");

const loading = document.getElementById("loading");
const error = document.getElementById("error");
const noResults = document.getElementById("noResults");

const prevBtn = document.getElementById("prevBtn");
const nextBtn = document.getElementById("nextBtn");
const pageInfo = document.getElementById("pageInfo");

const refreshBtn = document.getElementById("refreshBtn");

const userModal = document.getElementById("userModal");
const modalBody = document.getElementById("modalBody");
const closeModal = document.getElementById("closeModal");

// =====================================
// 1. FETCH API DATA
// =====================================

async function fetchUsers() {

    loading.classList.remove("hidden");
    loading.textContent = "Loading users...";
    error.textContent = "";
    userContainer.innerHTML = "";
    noResults.classList.add("hidden");

    refreshBtn.disabled = true;

    try {

        // Fetch first page to get total user count
        const firstResponse = await fetch(
            `${API_URL}?limit=${USERS_PER_PAGE}&skip=0`
        );

        if (!firstResponse.ok) {
            throw new Error("Unable to fetch users from API.");
        }

        const firstData = await firstResponse.json();

        const total = firstData.total;
        const firstPageUsers = firstData.users;

        // Calculate remaining pages
        const remainingPages = Math.ceil(total / USERS_PER_PAGE) - 1;

        // Fetch remaining pages
        const requests = [];

        for (let i = 1; i <= remainingPages; i++) {

            const skip = i * USERS_PER_PAGE;

            requests.push(
                fetch(`${API_URL}?limit=${USERS_PER_PAGE}&skip=${skip}`)
                    .then(response => {
                        if (!response.ok) {
                            throw new Error("Failed to fetch a user page.");
                        }
                        return response.json();
                    })
            );
        }

        const remainingData = await Promise.all(requests);

        // Combine all API users
        allUsers = [...firstPageUsers];

        remainingData.forEach(data => {
            allUsers.push(...data.users);
        });

        // Initialize dashboard
        updateStatistics();
        populateDepartmentFilter();

        currentPage = 1;
        applyFilters();

    } catch (err) {

        error.textContent =
            "Error: Unable to load users. Please check your internet connection and try again.";

        console.error(err);

    } finally {

        loading.classList.add("hidden");
        refreshBtn.disabled = false;

    }
}

// =====================================
// 2. DASHBOARD STATISTICS
// =====================================

function updateStatistics() {

    document.getElementById("totalUsers").textContent =
        allUsers.length;

    const maleCount = allUsers.filter(
        user => user.gender.toLowerCase() === "male"
    ).length;

    const femaleCount = allUsers.filter(
        user => user.gender.toLowerCase() === "female"
    ).length;

    document.getElementById("maleUsers").textContent = maleCount;

    document.getElementById("femaleUsers").textContent = femaleCount;

    // Department-wise count
    const departments = {};

    allUsers.forEach(user => {

        const department = user.company.department;

        departments[department] =
            (departments[department] || 0) + 1;

    });

    document.getElementById("departmentCount").textContent =
        Object.keys(departments).length;

    const departmentStats =
        document.getElementById("departmentStats");

    departmentStats.innerHTML = "";

    Object.entries(departments).forEach(([name, count]) => {

        const item = document.createElement("div");

        item.className = "department-item";

        item.textContent = `${name}: ${count} users`;

        departmentStats.appendChild(item);

    });

}

// =====================================
// 3. POPULATE DEPARTMENT FILTER
// =====================================

function populateDepartmentFilter() {

    const departments = [
        ...new Set(
            allUsers.map(user => user.company.department)
        )
    ].sort();

    departmentFilter.innerHTML =
        '<option value="">All Departments</option>';

    departments.forEach(department => {

        const option = document.createElement("option");

        option.value = department;
        option.textContent = department;

        departmentFilter.appendChild(option);

    });

}

// =====================================
// 4. SEARCH, FILTER AND SORT
// =====================================

function applyFilters() {

    const searchValue = searchInput.value
        .trim()
        .toLowerCase();

    const selectedGender = genderFilter.value;

    const selectedAge = ageFilter.value;

    const selectedDepartment = departmentFilter.value;

    const selectedSort = sortSelect.value;

    // Search by first name and last name
    filteredUsers = allUsers.filter(user => {

        const fullName =
            `${user.firstName} ${user.lastName}`.toLowerCase();

        const matchesSearch =
            fullName.includes(searchValue);

        // Gender filter
        const matchesGender =
            !selectedGender ||
            user.gender.toLowerCase() === selectedGender;

        // Age filter
        let matchesAge = true;

        if (selectedAge === "above") {
            matchesAge = user.age > 30;
        }

        if (selectedAge === "below") {
            matchesAge = user.age < 30;
        }

        // Department filter
        const matchesDepartment =
            !selectedDepartment ||
            user.company.department === selectedDepartment;

        return (
            matchesSearch &&
            matchesGender &&
            matchesAge &&
            matchesDepartment
        );

    });

    // Sorting
    switch (selectedSort) {

        case "nameAsc":
            filteredUsers.sort((a, b) =>
                a.firstName.localeCompare(b.firstName)
            );
            break;

        case "nameDesc":
            filteredUsers.sort((a, b) =>
                b.firstName.localeCompare(a.firstName)
            );
            break;

        case "ageAsc":
            filteredUsers.sort((a, b) => a.age - b.age);
            break;

        case "ageDesc":
            filteredUsers.sort((a, b) => b.age - a.age);
            break;

    }

    // Reset pagination after applying filters
    currentPage = 1;

    displayUsers();

}

// =====================================
// 5. DISPLAY USER CARDS
// =====================================

function displayUsers() {

    userContainer.innerHTML = "";

    const startIndex =
        (currentPage - 1) * USERS_PER_PAGE;

    const endIndex = startIndex + USERS_PER_PAGE;

    const currentUsers =
        filteredUsers.slice(startIndex, endIndex);

    // No users found
    if (filteredUsers.length === 0) {

        noResults.classList.remove("hidden");

    } else {

        noResults.classList.add("hidden");

    }

    currentUsers.forEach(user => {

        // Create card
        const card = document.createElement("div");

        card.className = "user-card";

        // User top section
        const userTop = document.createElement("div");
        userTop.className = "user-top";

        const image = document.createElement("img");
        image.src = user.image;
        image.alt = `${user.firstName} ${user.lastName}`;
        image.loading = "lazy";

        const nameSection = document.createElement("div");

        const name = document.createElement("h3");
        name.textContent =
            `${user.firstName} ${user.lastName}`;

        const userId = document.createElement("p");
        userId.textContent = `User ID: ${user.id}`;

        nameSection.append(name, userId);

        userTop.append(image, nameSection);

        // User information
        const info = document.createElement("div");
        info.className = "user-info";

        const gender = document.createElement("span");
        gender.className = "gender";
        gender.textContent = user.gender;

        const details = [
            `Age: ${user.age}`,
            `Email: ${user.email}`,
            `Phone: ${user.phone}`,
            `Address: ${user.address.address}, ${user.address.city}`,
            `Company: ${user.company.name}`
        ];

        info.appendChild(gender);

        details.forEach(detail => {

            const paragraph = document.createElement("p");
            paragraph.textContent = detail;

            info.appendChild(paragraph);

        });

        // View details button
        const button = document.createElement("button");

        button.className = "details-btn";
        button.textContent = "View Details";

        button.addEventListener("click", () => {
            showUserDetails(user.id);
        });

        card.append(userTop, info, button);

        userContainer.appendChild(card);

    });

    updatePagination();

}

// =====================================
// 6. PAGINATION
// =====================================

function updatePagination() {

    const totalPages = Math.ceil(
        filteredUsers.length / USERS_PER_PAGE
    );

    const safeTotalPages = Math.max(1, totalPages);

    pageInfo.textContent =
        `Page ${currentPage} of ${safeTotalPages}`;

    prevBtn.disabled = currentPage <= 1;

    nextBtn.disabled =
        currentPage >= safeTotalPages;

}

prevBtn.addEventListener("click", () => {

    if (currentPage > 1) {

        currentPage--;

        displayUsers();

    }

});

nextBtn.addEventListener("click", () => {

    const totalPages = Math.ceil(
        filteredUsers.length / USERS_PER_PAGE
    );

    if (currentPage < totalPages) {

        currentPage++;

        displayUsers();

    }

});

// =====================================
// 7. USER DETAILS MODAL
// =====================================

function showUserDetails(userId) {

    const user = allUsers.find(
        user => user.id === userId
    );

    if (!user) return;

    modalBody.innerHTML = "";

    const image = document.createElement("img");

    image.src = user.image;
    image.alt = `${user.firstName} ${user.lastName}`;

    const heading = document.createElement("h2");

    heading.textContent =
        `${user.firstName} ${user.lastName}`;

    modalBody.append(image, heading);

    const details = {

        "User ID": user.id,
        "First Name": user.firstName,
        "Last Name": user.lastName,
        "Age": user.age,
        "Gender": user.gender,
        "Email": user.email,
        "Phone": user.phone,
        "Address": `${user.address.address}, ${user.address.city}, ${user.address.state}, ${user.address.country}`,
        "Postal Code": user.address.postalCode,
        "Company": user.company.name,
        "Department": user.company.department,
        "Job Title": user.company.title,
        "University": user.university,
        "Birth Date": user.birthDate,
        "Blood Group": user.bloodGroup
    };

    Object.entries(details).forEach(([key, value]) => {

        const paragraph = document.createElement("p");

        paragraph.textContent = `${key}: ${value}`;

        modalBody.appendChild(paragraph);

    });

    userModal.classList.remove("hidden");

}

// Close modal
closeModal.addEventListener("click", () => {

    userModal.classList.add("hidden");

});

userModal.addEventListener("click", event => {

    if (event.target === userModal) {

        userModal.classList.add("hidden");

    }

});

document.addEventListener("keydown", event => {

    if (event.key === "Escape") {

        userModal.classList.add("hidden");

    }

});

// =====================================
// 8. EVENT LISTENERS
// =====================================

searchInput.addEventListener("input", applyFilters);

genderFilter.addEventListener("change", applyFilters);

ageFilter.addEventListener("change", applyFilters);

departmentFilter.addEventListener("change", applyFilters);

sortSelect.addEventListener("change", applyFilters);

// =====================================
// 9. REFRESH DATA
// =====================================

refreshBtn.addEventListener("click", () => {

    fetchUsers();

});

// =====================================
// 10. INITIAL API CALL
// =====================================

fetchUsers();
