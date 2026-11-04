// Pie chart of the canton's production breakdown by category on the homepage.
// The data comes from the API as JSON in the data-breakdown attribute of the canvas.
// Hovering or clicking a slice shows its category name and its share in %.
(function () {
    const canvas = document.getElementById("production-breakdown-chart");
    if (!canvas) {
        return;
    }

    const breakdown = JSON.parse(canvas.dataset.breakdown);

    new Chart(canvas, {
        type: "pie",
        data: {
            labels: breakdown.map(item => item.name),
            datasets: [{
                data: breakdown.map(item => item.sharePercent),
                backgroundColor: ["#2e7d32", "#90caf9", "#1565c0"]
            }]
        },
        options: {
            maintainAspectRatio: false,
            plugins: {
                legend: { position: "right" },
                tooltip: {
                    callbacks: {
                        label: context => context.label + " : " +
                            context.parsed.toLocaleString("fr-CH", { maximumFractionDigits: 1 }) + " %"
                    }
                }
            }
        }
    });
})();
