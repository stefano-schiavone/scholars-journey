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
          backgroundColor: "rgba(54, 162, 235, 0.6)",
          borderColor: "rgba(54, 162, 235, 1)",
          borderWidth: 1,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      scales: {
        y: {
          beginAtZero: true,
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
