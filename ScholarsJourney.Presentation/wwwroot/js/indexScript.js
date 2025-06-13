document.addEventListener("DOMContentLoaded", () => {
  // JWT Token Refresh Implementation
  let lastActivityTime = Date.now();
  let refreshTimeout;
  let isTimerRunning = false;

  function startRefreshTimer() {
    // Clear existing timeout
    if (refreshTimeout) {
      clearTimeout(refreshTimeout);
    }

    // Refresh token every 10 minutes
    refreshTimeout = setTimeout(refreshToken, 10 * 60 * 1000);
  }

  async function refreshToken() {
    try {
      const response = await fetch("/Account/RefreshToken", {
        method: "POST",
        credentials: "include",
      });

      if (response.ok) {
        startRefreshTimer(); // Reset the timer
        console.log("Refreshed correctly");
      } else {
        console.error("Token refresh failed");
        // Handle failed refresh (e.g., redirect to login)
        window.location.href = "/Account/Login";
      }
    } catch (error) {
      console.error("Token refresh failed:", error);
    }
  }

  // Track user activity
  function trackActivity() {
    lastActivityTime = Date.now();
    if (isTimerRunning) {
      startRefreshTimer();
    }
  }

  document.addEventListener("mousemove", trackActivity);
  document.addEventListener("keypress", trackActivity);
  document.addEventListener("click", trackActivity);

  // Start refresh timer when page loads
  startRefreshTimer();

  // Original Timer Logic with modifications
  const display = document.querySelector(".timer-display");
  const zenDisplay = document.getElementById("zen-mode-timer");
  const playBtn = document.querySelectorAll(".clock-btn")[0];
  const pauseBtn = document.querySelectorAll(".clock-btn")[1];
  const stopBtn = document.querySelectorAll(".clock-btn")[2];

  let timer,
    startTime,
    elapsedTime = 0,
    isRunning = false,
    isRestarted = false,
    breakCount = 0,
    totalSeconds = 0,
    timeRemaining = 0;

  function GetElapsedTimeInSeconds() {
    return Math.floor(
      (elapsedTime + (isRunning ? Date.now() - startTime : 0)) / 1000,
    );
  }

  function updateDisplay() {
    const time = elapsedTime + (isRunning ? Date.now() - startTime : 0);
    const hours = Math.floor(time / 3600000)
      .toString()
      .padStart(2, "0");
    const minutes = Math.floor((time % 3600000) / 60000)
      .toString()
      .padStart(2, "0");
    const seconds = Math.floor((time % 60000) / 1000)
      .toString()
      .padStart(2, "0");
    display.textContent = `${hours}:${minutes}:${seconds}`;
    zenDisplay.textContent = `${hours}:${minutes}:${seconds}`;

    if (GetElapsedTimeInSeconds() >= timeRemaining) {
      document.getElementById("isCompleted").value = "true";
      document.getElementById("popup-title").textContent = "Congratulations!";
      document.getElementById("end-session-btn").textContent = "Confirm";
      document.getElementById("session-popup-close-btn").style.display = "none";
      zenOverlay.classList.add("hidden");
      stopTimer();
    }
  }

  let hasPlayedOnce = false;
  function playTimer() {
    console.log("TEST");
    if (!hasPlayedOnce) {
      timeRemaining = milestoneTimeInSeconds - getTotalSessionSeconds();
    }
    console.log(isRunning);
    if (!isRunning) {
      hasPlayedOnce = true;
      isRunning = true;
      isTimerRunning = true;
      isRestarted = true;
      startTime = Date.now();
      timer = setInterval(updateDisplay, 1000);
      playBtn.disabled = true;
      toggleNavbarState(true);

      // Ensure token refresh is active when timer starts
      startRefreshTimer();
    }
  }

  function pauseTimer() {
    if (isRunning) {
      isRunning = false;
      isTimerRunning = false;
      elapsedTime += Date.now() - startTime;
      clearInterval(timer);
      playBtn.disabled = false;
      breakCount += 1;
    }
  }

  function stopTimer() {
    if (isRunning) {
      pauseTimer();
    }

    if (elapsedTime > 0) {
      if (!isRunning && isRestarted) {
        breakCount--;
        isRestarted = false;
      }
      sessionPopup.classList.remove("hidden");
      disableButtons(true);

      totalSeconds = Math.floor(elapsedTime / 1000);
      document.getElementById("numberOfBreaks").value = breakCount;
      document.getElementById("sessionTime").value = formatTime(totalSeconds);
      document.getElementById("timeInSeconds").value = totalSeconds;
    }

    isTimerRunning = false;
  }

  // Rest of your existing functions remain the same
  function resetDisplay() {
    toggleNavbarState(false);
    display.textContent = "00:00:00";
    zenDisplay.textContent = "00:00:00";
  }

  function formatTime(seconds) {
    const hours = Math.floor(seconds / 3600)
      .toString()
      .padStart(2, "0");
    const minutes = Math.floor((seconds % 3600) / 60)
      .toString()
      .padStart(2, "0");
    const secs = (seconds % 60).toString().padStart(2, "0");
    return `${hours}:${minutes}:${secs}`;
  }

  function disableButtons(disabled) {
    playBtn.disabled = disabled;
    pauseBtn.disabled = disabled;
    stopBtn.disabled = disabled;
  }

  function toggleNavbarState(isDisabled) {
    const navItems = document.querySelectorAll(
      ".subject-item, #newSubject-button",
    );
    navItems.forEach((item) => {
      if (isDisabled) {
        item.classList.add("disabled");
        item.disabled = true;
      } else {
        item.classList.remove("disabled");
        item.disabled = false;
      }
    });
  }

  playBtn.addEventListener("click", playTimer);
  pauseBtn.addEventListener("click", pauseTimer);
  stopBtn.addEventListener("click", stopTimer);

  function getTotalSessionSeconds() {
    return sessionTimes.reduce((sum, val) => sum + val, 0);
  }

  // Original DOM event listeners for popups and navigation
  document.querySelectorAll(".subject-item").forEach((item) => {
    item.addEventListener("click", () => {
      const href = item.getAttribute("data-href");
      if (href) {
        window.location.href = href;
      }
    });
  });

  const newSubjectBtn = document.getElementById("newSubject-button");
  const popupOverlay = document.getElementById("popup-overlay");
  const popupCloseBtn = document.getElementById("popup-close-btn");

  newSubjectBtn.addEventListener("click", () => {
    popupOverlay.classList.remove("hidden");
  });

  popupCloseBtn.addEventListener("click", () => {
    popupOverlay.classList.add("hidden");
  });

  const sessionPopup = document.getElementById("session-popup-overlay");
  const sessionCloseBtn = document.getElementById("session-popup-close-btn");

  function resumeAfterPopupClose() {
    sessionPopup.classList.add("hidden");
    disableButtons(false);
  }

  sessionPopup.addEventListener("click", (e) => {
    if (e.target === sessionPopup) {
      const isCompleted =
        document.getElementById("isCompleted").value == "true";
      if (!isCompleted) {
        sessionPopup.classList.add("hidden");
      }
    }
  });

  sessionCloseBtn.addEventListener("click", () => {
    resumeAfterPopupClose();
  });

  // Zen Mode Overlay
  const zenOverlay = document.getElementById("zen-mode-overlay");
  const zenModeBtn = document.getElementById("zen-mode-btn");

  zenModeBtn.addEventListener("click", () => {
    zenOverlay.classList.remove("hidden");
  });

  zenOverlay.addEventListener("click", (e) => {
    if (e.target === zenOverlay) {
      zenOverlay.classList.add("hidden");
    }
  });
});
