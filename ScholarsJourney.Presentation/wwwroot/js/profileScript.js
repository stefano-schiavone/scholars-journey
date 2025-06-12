// Email popup handling
document.getElementById("email-btn").addEventListener("click", () => {
  document.getElementById("email-popup-overlay").classList.remove("hidden");
});

document
  .getElementById("email-popup-close-btn")
  .addEventListener("click", () => {
    document.getElementById("email-popup-overlay").classList.add("hidden");
  });

// Password popup handling
document.getElementById("password-btn").addEventListener("click", () => {
  document.getElementById("password-popup-overlay").classList.remove("hidden");
});

document
  .getElementById("password-popup-close-btn")
  .addEventListener("click", () => {
    document.getElementById("password-popup-overlay").classList.add("hidden");
  });

// Accolades popup handling
document.getElementById("accolades-btn").addEventListener("click", () => {
  document.getElementById("accolades-popup-overlay").classList.remove("hidden");
});

document
  .getElementById("accolades-popup-close-btn")
  .addEventListener("click", () => {
    document.getElementById("accolades-popup-overlay").classList.add("hidden");
  });

// Subjects popup handling
document.getElementById("subjects-btn").addEventListener("click", () => {
  document.getElementById("subjects-popup-overlay").classList.remove("hidden");
});

document
  .getElementById("subjects-popup-close-btn")
  .addEventListener("click", () => {
    document.getElementById("subjects-popup-overlay").classList.add("hidden");
  });

// Error popup handling
document
  .getElementById("error-popup-close-btn")
  .addEventListener("click", () => {
    document.getElementById("error-popup-overlay").classList.add("hidden");
  });

// Close popups when clicking outside
document.querySelectorAll(".popup-box").forEach((box) => {
  box.addEventListener("click", (e) => e.stopPropagation());
});

document
  .querySelectorAll(
    "#email-popup-overlay, #password-popup-overlay, #accolades-popup-overlay, #subjects-popup-overlay, #error-popup-overlay",
  )
  .forEach((overlay) => {
    overlay.addEventListener("click", function () {
      this.classList.add("hidden");
    });
  });
