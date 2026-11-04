// Map of the NRE installations on the NER page.
// The data comes from the API as JSON in the data-installations attribute of the map.
// Clicking an installation icon opens an info window with its type, last update and description.
// Leaflet closes the info window with its close icon or a click elsewhere on the map.
(function () {
    const container = document.getElementById("nre-installations-map");
    if (!container) {
        return;
    }

    const installations = JSON.parse(container.dataset.installations);
    const iconSize = 32;

    // The map shows the whole canton of Valais when the page loads.
    const map = L.map(container);
    map.fitBounds([[45.85, 6.75], [46.66, 8.50]]);

    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 18,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    }).addTo(map);

    // Info window content. textContent is used so the texts are never read as HTML.
    function createInfoWindow(installation) {
        const content = document.createElement("div");

        const title = document.createElement("strong");
        title.textContent = installation.name;

        const type = document.createElement("div");
        type.textContent = "Type : " + installation.sourceName;

        // "2026-09-15" is displayed as "15.09.2026".
        const lastUpdate = document.createElement("div");
        lastUpdate.textContent = "Dernière mise à jour : " + installation.lastUpdate.split("-").reverse().join(".");

        const description = document.createElement("div");
        description.textContent = installation.description;

        content.append(title, type, lastUpdate, description);
        return content;
    }

    // Nearby installations are grouped into a single badge showing how many there are,
    // so the icons never overlap. Zooming in (or clicking the badge) splits the group;
    // installations at the exact same place are spread around the badge at maximum zoom.
    const clusters = L.markerClusterGroup({
        showCoverageOnHover: false,
        maxClusterRadius: 40,
        iconCreateFunction: cluster => {
            const count = cluster.getChildCount();
            return L.divIcon({
                html: "<span>" + count + "</span>",
                className: "nre-map-cluster",
                iconSize: [iconSize + 4, iconSize + 4]
            });
        }
    });
    map.addLayer(clusters);

    installations.forEach(installation => {
        // Same icon as the source in the categories panel.
        const icon = L.icon({
            iconUrl: "/img/nre/" + installation.sourceSlug + ".svg",
            iconSize: [iconSize, iconSize],
            className: "nre-map-icon"
        });

        L.marker([installation.latitude, installation.longitude], {
            icon: icon,
            title: installation.sourceName + " - " + installation.name
        })
            .bindPopup(createInfoWindow(installation))
            .addTo(clusters);
    });
})();
