"use strict";

document.addEventListener("DOMContentLoaded", function () {
    const loginForm = document.getElementById("loginForm");
    const emailInput = document.getElementById("email");
    const passwordInput = document.getElementById("password");
    const submitBtn = document.getElementById("submitBtn");

    const ariaAnnouncer = document.createElement("div");
    ariaAnnouncer.setAttribute("aria-live", "assertive");
    ariaAnnouncer.setAttribute("aria-atomic", "true");

    Object.assign(ariaAnnouncer.style, {
        position: "absolute",
        width: "1px",
        height: "1px",
        padding: "0",
        margin: "-1px",
        overflow: "hidden",
        clip: "rect(0, 0, 0, 0)",
        border: "0"
    });

    document.body.appendChild(ariaAnnouncer);

    function announceToScreenReader(message) {
        ariaAnnouncer.textContent = "";
        setTimeout(() => {
            ariaAnnouncer.textContent = message;
        }, 50);
    }

    function validateEmail(email) {
        const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return regex.test(String(email).toLowerCase());
    }

    loginForm.addEventListener("submit", function (e) {
        let isValid = true;
        let errorMessage = "";

        emailInput.setAttribute("aria-invalid", "false");
        passwordInput.setAttribute("aria-invalid", "false");

        if (!emailInput.value.trim()) {
            isValid = false;
            errorMessage = "Error: Email address is required.";
            emailInput.setAttribute("aria-invalid", "true");
        } else if (!validateEmail(emailInput.value.trim())) {
            isValid = false;
            errorMessage = "Error: Please enter a valid email format.";
            emailInput.setAttribute("aria-invalid", "true");
        } else if (!passwordInput.value.trim()) {
            isValid = false;
            errorMessage = "Error: Password is required.";
            passwordInput.setAttribute("aria-invalid", "true");
        }

        if (!isValid) {
            e.preventDefault();
            announceToScreenReader(errorMessage);

            if (emailInput.getAttribute("aria-invalid") === "true") {
                emailInput.focus();
            } else {
                passwordInput.focus();
            }
        } else {
            announceToScreenReader("Processing login, please wait.");

            submitBtn.disabled = true;
            submitBtn.innerHTML = "Signing in...";
            submitBtn.style.opacity = "0.7";
            submitBtn.style.cursor = "not-allowed";
        }
    });
});