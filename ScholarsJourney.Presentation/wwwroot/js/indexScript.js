document.addEventListener("DOMContentLoaded", () => {
  // Logic for subject buttons
  document.querySelectorAll(".subject-item").forEach((item) => {
    item.addEventListener("click", () => {
      const href = item.getAttribute("data-href");
      if (href) {
        window.location.href = href;
      }
    });
  });

  // Logic for pop up
  const newSubjectBtn = document.getElementById("newSubject-button");
  const popupOverlay = document.getElementById("popup-overlay");
  const popupCloseBtn = document.getElementById("popup-close-btn");

  newSubjectBtn.addEventListener("click", () => {
    popupOverlay.classList.remove("hidden");
  });

  popupCloseBtn.addEventListener("click", () => {
    popupOverlay.classList.add("hidden");
  });

  // Timer logic
  let timer,
    startTime,
    elapsedTime = 0,
    isRunning = false,
    isRestarted = false,
    breakCount = 0,
    totalSeconds = 0,
    timeRemaining = 0;

  const display = document.querySelector(".timer-display");
  const playBtn = document.querySelectorAll(".clock-btn")[0];
  const pauseBtn = document.querySelectorAll(".clock-btn")[1];
  const stopBtn = document.querySelectorAll(".clock-btn")[2];

  // Helper to get elapsed time in seconds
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

    // If Milestone is hit
    if (GetElapsedTimeInSeconds() >= timeRemaining) {
      document.getElementById("isCompleted").value = "true";
      document.getElementById("popup-title").textContent = "Congratulations!";
      document.getElementById("end-session-btn").textContent = "Confirm";
      document.getElementById("session-popup-close-btn").style.display = "none";
      stopTimer();
    }
  }

  let hasPlayedOnce = false;
  function playTimer() {
    if (!hasPlayedOnce) {
      timeRemaining = milestoneTimeInSeconds - getTotalSessionSeconds();
    }
    if (!isRunning) {
      hasPlayedOnce = true;
      isRunning = true;
      isRestarted = true;
      startTime = Date.now();
      timer = setInterval(updateDisplay, 1000);
      playBtn.disabled = true;
      toggleNavbarState(true); // Disable navbar items
    }
  }

  function pauseTimer() {
    if (isRunning) {
      isRunning = false;
      elapsedTime += Date.now() - startTime;
      clearInterval(timer);
      playBtn.disabled = false;
      breakCount += 1;
    }
  }

  function resetDisplay() {
    toggleNavbarState(false);
    display.textContent = "00:00:00";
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

      sessionPopup.classList.remove("hidden");
    }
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
        item.disabled = true; // Also disable buttons to prevent click events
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

  // updateDisplay();

  // Logic for Session Creation pop-up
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
    sessionPopup.classList.add("hidden");
  });
});
