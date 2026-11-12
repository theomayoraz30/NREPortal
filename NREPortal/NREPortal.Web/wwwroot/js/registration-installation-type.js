// "Type d'installation" step (US-37): the integration and PV cell types only appear for a solar installation.
(function () {
    const pvFields = document.getElementById("pv-fields");
    const energyRadios = document.querySelectorAll('input[name="Installation.EnergyType"]');
    if (!pvFields || energyRadios.length === 0) {
        return;
    }

    function updatePvFields() {
        const selected = document.querySelector('input[name="Installation.EnergyType"]:checked');
        pvFields.hidden = !selected || selected.value !== "Solar";
    }

    energyRadios.forEach(radio => radio.addEventListener("change", updatePvFields));
    updatePvFields();
})();
