document.addEventListener("DOMContentLoaded", () => {
  const raw = document.getElementById("milestone-data")?.textContent;
  const parsed = JSON.parse(raw || "{}");
  const labels = parsed.labels || [];
  const data = parsed.counts || [];

  const ctx = document.getElementById("milestoneChart").getContext("2d");

  new Chart(ctx, {
    type: "bar",
    data: {
      labels: labels,
      datasets: [
        {
          label: "Milestones Used",
          data: data,
          backgroundColor: "rgba(54, 162, 235, 0.6)", // original blue
          borderColor: "rgba(54, 162, 235, 1)", // original blue
          borderWidth: 1,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      scales: {
        x: {
          ticks: {
            color: "#e7ecef", // label text color
          },
          grid: {
            color: "#0d1321", // grid line color
          },
        },
        y: {
          beginAtZero: true,
          ticks: {
            color: "#e7ecef", // numbers color
          },
          grid: {
            color: "#0d1321", // grid line color
          },
        },
      },
      plugins: {
        legend: {
          labels: {
            color: "#e7ecef", // legend text color
          },
        },
      },
    },
  });

  document.querySelectorAll(".subject-item").forEach((item) => {
    item.addEventListener("click", () => {
      const href = item.getAttribute("data-href");
      if (href) {
        window.location.href = href;
      }
    });
  });
});
