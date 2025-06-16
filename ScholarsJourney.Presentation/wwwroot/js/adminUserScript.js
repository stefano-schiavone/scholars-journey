document.addEventListener("DOMContentLoaded", () => {
  const popupOverlay = document.getElementById("user-popup-overlay");
  const popupBox = popupOverlay.querySelector(".popup-box");

  // Close when clicking outside the popup box
  popupOverlay.addEventListener("click", (e) => {
    if (!popupBox.contains(e.target)) {
      popupOverlay.classList.add("hidden");
    }
  });

  // Prevent closing when clicking inside the popup
  popupBox.addEventListener("click", (e) => {
    e.stopPropagation();
  });

  // Existing logic to show the popup
  document.querySelectorAll(".user-row").forEach((row) => {
    row.addEventListener("click", () => {
      const user = JSON.parse(row.dataset.user);

      document.getElementById("UserID").value = user.UserID;
      document.getElementById("Name").value = user.Name;
      document.getElementById("LastName").value = user.LastName;
      document.getElementById("Email").value = user.Email;
      document.getElementById("IsAdmin").value = user.IsAdmin.toString();

      document.querySelector(
        'input[name="ActionType"][value="Update"]',
      ).checked = true;
      toggleEditFields(true);

      popupOverlay.classList.remove("hidden");
    });
  });

  document
    .getElementById("user-popup-close-btn")
    .addEventListener("click", () => {
      popupOverlay.classList.add("hidden");
    });

  document.querySelectorAll('input[name="ActionType"]').forEach((radio) => {
    radio.addEventListener("change", () => {
      toggleEditFields(radio.value == "Update");
    });
  });

  document.querySelectorAll(".subject-item").forEach((item) => {
    item.addEventListener("click", () => {
      const href = item.getAttribute("data-href");
      if (href) {
        window.location.href = href;
      }
    });
  });

  function toggleEditFields(enabled) {
    ["Name", "LastName", "Email"].forEach((id) => {
      document.getElementById(id).readOnly = !enabled;
    });
    document.getElementById("IsAdmin").disabled = !enabled;
  }
});
