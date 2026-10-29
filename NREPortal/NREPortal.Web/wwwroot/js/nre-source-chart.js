// Line chart of the monthly production [kWh] of one NRE source, on the source pages.
// The data comes from the API as JSON in the data-production attribute of the canvas.
(function () {
    const canvas = document.getElementById("nre-source-chart");
    if (!canvas) {
        return;
    }

    const production = JSON.parse(canvas.dataset.production);

    // "2025-01-01" -> "janv. 25"
    const monthLabel = month => new Date(month + "T00:00:00")
        .toLocaleDateString("fr-CH", { month: "short", year: "2-digit" });

    new Chart(canvas, {
        type: "line",
        data: {
            labels: production.map(item => monthLabel(item.month)),
            datasets: [{
                label: "Production [kWh]",
                data: production.map(item => item.productionKwh),
                borderColor: "#6c757d",
                backgroundColor: "#6c757d",
                tension: 0.2
            }]
        },
        options: {
            maintainAspectRatio: false,
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: context => context.parsed.y.toLocaleString("fr-CH") + " kWh"
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    title: { display: true, text: "Production [kWh]" },
                    ticks: { callback: value => value.toLocaleString("fr-CH") }
                }
            }
        }
    });
})();
