"use strict"

const registerBtn = document.querySelector("#register_button");
const spinner = document.querySelector("#spinner-register");

registerBtn.addEventListener("click", async function () {
    const emailInput = document.querySelector("#email_2");
    const passwordInput = document.querySelector("#password_in_2");
    const usernameInput = document.querySelector("#username_2");
    const fullNameInput = document.querySelector("#fullname_2");
    const addressInput = document.querySelector("#fulladdress_2");
    const cityInput = document.querySelector("#city_2");
    const postalCodeInput = document.querySelector("#postal_code_2");
    const telephoneInput = document.querySelector("#telephone_2");
    const acceptCheckbox = document.querySelector("#accept_terms");

    let errors = [];

    if (!emailInput.value.trim()) errors.push("Email");
    if (!passwordInput.value.trim()) errors.push("Password");
    if (!usernameInput.value.trim()) errors.push("Username");
    if (!fullNameInput.value.trim()) errors.push("Full Name");
    if (!addressInput.value.trim()) errors.push("Address");
    if (!cityInput.value.trim()) errors.push("City");
    if (!postalCodeInput.value.trim()) errors.push("Postal Code");
    if (!telephoneInput.value.trim()) errors.push("Telephone");
    if (!acceptCheckbox.checked) errors.push("Accept Terms");

    if (errors.length > 0) {
        Swal.fire({
            icon: "error",
            title: "Validation Error",
            html: `<p>The following fields are required:</p><ul>${errors.map(error => `<li>${error}</li>`).join("")}</ul>`
        });
        return;
    }

    spinner.classList.remove("d-none");
    registerBtn.classList.add("d-none");

    try {
        const formData = new FormData();
        formData.append("Email", emailInput.value.trim());
        formData.append("Password", passwordInput.value.trim());
        formData.append("UserName", usernameInput.value.trim());
        formData.append("FullName", fullNameInput.value.trim());
        formData.append("City", cityInput.value.trim());
        formData.append("PostalCode", postalCodeInput.value.trim());
        formData.append("PhoneNumber", telephoneInput.value.trim());

        const response = await fetch("https://localhost:7058/api/ui/Account/SignUp", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            const responseData = await response.json();
            if (responseData.success) {
                Swal.fire({
                    icon: "success",
                    title: "Success",
                    text: "Please verify your email address to activate your account."
                });
                emailInput.innerHTML = "";
                passwordInput.innerHTML = "";
                usernameInput.innerHTML = "";
                fullNameInput.innerHTML = "";
                addressInput.innerHTML = "";
                cityInput.innerHTML = "";
                postalCodeInput.innerHTML = "";
                telephoneInput.innerHTML = "";
                acceptCheckbox.checked = false;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: responseData.messages || "An error occurred while creating the account."
                });
            }
        } else {
            const errorData = await response.json();
            Swal.fire({
                icon: "error",
                title: "Error",
                text: errorData.messages || "An error occurred while creating the account."
            });
        }
    } catch (error) {
        Swal.fire({
            icon: "error",
            title: "Error",
            text: error.message || "An unexpected error occurred."
        });
    } finally {
        spinner.classList.add("d-none");
        registerBtn.classList.remove("d-none");
    }
});

const signInBtn = document.querySelector("#signinbutton");

signInBtn.addEventListener("click", async function () {
    const usernameOrEmailInput = document.querySelector("#emailOrUsername");
    const passwordInput = document.querySelector("#password_in");

    let errors = [];

    if (!usernameOrEmailInput.value.trim()) errors.push("Username or Email");
    if (!passwordInput.value.trim()) errors.push("Password");

    if (errors.length > 0) {
        Swal.fire({
            icon: "error",
            title: "Validation Error",
            html: `<p>The following fields are required:</p><ul>${errors.map(error => `<li>${error}</li>`).join("")}</ul>`
        });
        return;
    }

    try {
        const formData = new FormData();
        formData.append("UsernameOrEmail", usernameOrEmailInput.value.trim());
        formData.append("Password", passwordInput.value.trim());

        const response = await fetch("https://localhost:7058/api/ui/Account/SignIn", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            const responseData = await response.json();
            if (responseData.success) {
                const expirationTime = new Date().getTime() + 24 * 60 * 60 * 1000;
                const tokenData = {
                    token: responseData.token,
                    expiration: expirationTime
                };

                document.cookie = `authToken=${tokenData.token}; path=/`;

                Swal.fire({
                    icon: "success",
                    title: "Success",
                    text: "Successfully logged in. Redirecting..."
                });

                setTimeout(() => {
                    window.location.href = "/home";
                }, 2000);
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: responseData.messages.join("\n") || "An error occurred while logging in."
                });
            }
        } else {
            const errorData = await response.json();
            Swal.fire({
                icon: "error",
                title: "Error",
                text: errorData.messages.join("\n") || "An error occurred while logging in."
            });
        }
    } catch (error) {
        Swal.fire({
            icon: "error",
            title: "Error",
            text: error.message || "An unexpected error occurred."
        });
    }
});

