// Line charts of the production [kWh] and power [kW] trends on the homepage.
// The data comes from the API as JSON in the data-trend attribute of each canvas.
(function () {
    // Shows only the month and year ("janv. 2025") so no technical date format is visible.
    function monthLabel(month) {
        return new Date(month).toLocaleDateString("fr-CH", { month: "short", year: "numeric" });
    }

    function createTrendChart(canvasId, valueKey, unit, color) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) {
            return;
        }

        const trend = JSON.parse(canvas.dataset.trend);

        new Chart(canvas, {
            type: "line",
            data: {
                labels: trend.map(item => monthLabel(item.month)),
                datasets: [{
                    data: trend.map(item => item[valueKey]),
                    borderColor: color,
                    backgroundColor: color + "33",
                    fill: true,
                    tension: 0.3
                }]
            },
            options: {
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            label: context => Math.round(context.parsed.y).toLocaleString("fr-CH") + " " + unit
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: { callback: value => value.toLocaleString("fr-CH") }
                    }
                }
            }
        });
    }

    createTrendChart("production-trend-chart", "productionKwh", "kWh", "#2e7d32");
    createTrendChart("power-trend-chart", "powerKw", "kW", "#f9a825");
})();
