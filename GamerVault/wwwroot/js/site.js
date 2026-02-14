// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//Button Spinner JS

document.addEventListener("DOMContentLoaded", () => {
        document.querySelectorAll("form").forEach(form => {
            form.addEventListener("submit", (e) => {
                // If form is NOT valid, stop here
                if (!form.checkValidity()) {
                    e.preventDefault();
                    e.stopPropagation();
                    form.reportValidity(); // show validation errors
                    return;
                }

                const btn = form.querySelector(".submit-btn");
                if (!btn) return;

                const spinner = btn.querySelector(".spinner-border");
                const text = btn.querySelector(".btn-text");

                btn.disabled = true; // disable ONLY after validation passes
                if (spinner) spinner.classList.remove("d-none");
                if (text) text.classList.add("d-none");
            });
        });
});






