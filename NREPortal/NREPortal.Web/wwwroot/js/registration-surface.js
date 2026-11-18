// "Surface" step (US-39): the surface is calculated from the length and width while the owner types.
(function () {
    const lengthInput = document.getElementById("Surface_Length");
    const widthInput = document.getElementById("Surface_Width");
    const result = document.getElementById("surface-result");
    if (!lengthInput || !widthInput || !result) {
        return;
    }

    function updateSurface() {
        const length = parseFloat(lengthInput.value);
        const width = parseFloat(widthInput.value);

        if (length > 0 && width > 0) {
            // Same rounding as the API: 2 decimals at most.
            result.textContent = String(Math.round(length * width * 100) / 100);
        } else {
            result.textContent = "–";
        }
    }

    lengthInput.addEventListener("input", updateSurface);
    widthInput.addEventListener("input", updateSurface);
    updateSurface();
})();
