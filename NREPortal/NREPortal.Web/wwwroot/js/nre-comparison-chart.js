// Bar chart comparing the production [kWh] of each NRE source on the NER page.
// The data comes from the API as JSON in the data-comparison attribute of the canvas.
// Each bar has the icon of its source below it, like in the wireframe.
(function () {
    const canvas = document.getElementById("nre-comparison-chart");
    if (!canvas) {
        return;
    }

    const comparison = JSON.parse(canvas.dataset.comparison);
    const iconSize = 32;

    const icons = comparison.map(item => {
        const icon = new Image();
        // Draw again once the icon has loaded, the first draw may happen before.
        icon.onload = () => chart.draw();
        icon.src = "/img/nre/" + item.slug + ".svg";
        return icon;
    });

    // Draws the icon of each source under its bar, in the space left by the bottom padding.
    const sourceIcons = {
        id: "sourceIcons",
        afterDraw(chart) {
            chart.getDatasetMeta(0).data.forEach((bar, index) => {
                const icon = icons[index];
                if (icon.complete && icon.naturalWidth > 0) {
                    chart.ctx.drawImage(icon, bar.x - iconSize / 2, chart.chartArea.bottom + 8, iconSize, iconSize);
                }
            });
        }
    };

    const chart = new Chart(canvas, {
        type: "bar",
        data: {
            labels: comparison.map(item => item.name),
            datasets: [{
                label: "Production [kWh]",
                data: comparison.map(item => item.productionKwh),
                backgroundColor: "#6c757d"
            }]
        },
        options: {
            maintainAspectRatio: false,
            layout: { padding: { bottom: iconSize + 12 } },
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: context => context.parsed.y.toLocaleString("fr-CH") + " kWh"
                    }
                }
            },
            scales: {
                // The source names are replaced by icons, they stay in the tooltip.
                x: { ticks: { display: false } },
                y: {
                    beginAtZero: true,
                    title: { display: true, text: "Production [kWh]" },
                    ticks: { callback: value => value.toLocaleString("fr-CH") }
                }
            }
        },
        plugins: [sourceIcons]
    });
})();
