using NREPortal.DAL.Entities;

namespace NREPortal.DAL;

// Demo data seeded by the migrations until real production figures are imported.
// The production values are fictitious.
public static class NreSeedData
{
    public static readonly NreSource[] Sources =
    {
        new() { NreSourceId = 1, Slug = "pv", Name = "Photovoltaïque", Label = "PV" },
        new() { NreSourceId = 2, Slug = "mini-hydraulique", Name = "Mini-Hydraulique", Label = "mini-hydr." },
        new() { NreSourceId = 3, Slug = "eolien", Name = "Eolien", Label = "Eolien" },
        new() { NreSourceId = 4, Slug = "biogaz", Name = "Biogaz", Label = "Bio-gaz" }
    };

    // Fictitious kWh for each month of 2025: a yearly figure spread with a seasonal profile per source.
    public static readonly NreProduction[] Productions = BuildProductions();

    // Fictitious installations, two per source, placed in real localities of Valais.
    public static readonly NreInstallation[] Installations =
    {
        new() { NreInstallationId = 1, NreSourceId = 1, Name = "Toiture école primaire", Latitude = 46.2331, Longitude = 7.3606,
            Description = "Panneaux monocristallins intégrés à la toiture d'une école.", LastUpdate = new DateOnly(2026, 9, 15) },
        new() { NreInstallationId = 2, NreSourceId = 1, Name = "Villa familiale", Latitude = 46.1020, Longitude = 7.0735,
            Description = "Installation privée de 12 kWc orientée plein sud.", LastUpdate = new DateOnly(2026, 10, 20) },
        new() { NreInstallationId = 3, NreSourceId = 2, Name = "Turbinage eau potable", Latitude = 46.3110, Longitude = 7.9890,
            Description = "Turbine installée sur la conduite d'eau potable communale.", LastUpdate = new DateOnly(2026, 6, 30) },
        new() { NreInstallationId = 4, NreSourceId = 2, Name = "Ancien moulin rénové", Latitude = 46.2550, Longitude = 6.9541,
            Description = "Roue à aubes modernisée raccordée au réseau.", LastUpdate = new DateOnly(2026, 5, 18) },
        new() { NreInstallationId = 5, NreSourceId = 3, Name = "Éolienne de plaine", Latitude = 46.1150, Longitude = 7.1350,
            Description = "Grande éolienne profitant du vent de la vallée du Rhône.", LastUpdate = new DateOnly(2026, 10, 5) },
        new() { NreInstallationId = 6, NreSourceId = 3, Name = "Parc éolien d'altitude", Latitude = 46.4570, Longitude = 8.3770,
            Description = "Éoliennes adaptées aux conditions de haute montagne.", LastUpdate = new DateOnly(2026, 4, 22) },
        new() { NreInstallationId = 7, NreSourceId = 4, Name = "Ferme biogaz", Latitude = 46.2200, Longitude = 7.3000,
            Description = "Méthanisation du fumier et des déchets verts de l'exploitation.", LastUpdate = new DateOnly(2026, 9, 28) },
        new() { NreInstallationId = 8, NreSourceId = 4, Name = "Station d'épuration", Latitude = 46.2950, Longitude = 7.8800,
            Description = "Valorisation du biogaz issu du traitement des boues.", LastUpdate = new DateOnly(2026, 3, 9) }
    };

    // Fictitious kWh of 2025 for the large hydro categories, so the NRE total stays a small slice
    // of the canton's production like in the wireframe.
    public static readonly EnergyCategory[] EnergyCategories =
    {
        new() { EnergyCategoryId = 1, Name = "Hydraulique au fil de l'eau", YearlyProductionKwh = 85_000_000 },
        new() { EnergyCategoryId = 2, Name = "Hydraulique à accumulation", YearlyProductionKwh = 130_000_000 }
    };

    private const int SeededYear = 2025;

    private static NreProduction[] BuildProductions()
    {
        // Yearly kWh and monthly weights (sum = 12) per source id.
        var profiles = new Dictionary<int, (double YearlyKwh, double[] Weights)>
        {
            // Solar peaks in summer.
            [1] = (1_250_000, new[] { 0.4, 0.6, 0.9, 1.2, 1.5, 1.7, 1.7, 1.5, 1.1, 0.7, 0.4, 0.3 }),
            // Run-of-river mini-hydro peaks with the snow melt.
            [2] = (480_000, new[] { 0.6, 0.6, 0.8, 1.1, 1.6, 1.8, 1.6, 1.2, 0.9, 0.7, 0.6, 0.5 }),
            // Wind peaks in winter.
            [3] = (320_000, new[] { 1.5, 1.4, 1.3, 1.0, 0.8, 0.6, 0.6, 0.6, 0.8, 1.0, 1.2, 1.2 }),
            // Biogas is steady all year.
            [4] = (150_000, new[] { 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0 })
        };

        return profiles
            .SelectMany(p => Enumerable.Range(1, 12).Select(month => new NreProduction
            {
                NreProductionId = p.Key * 100 + month,
                NreSourceId = p.Key,
                Month = new DateOnly(SeededYear, month, 1),
                ProductionKwh = Math.Round(p.Value.YearlyKwh / 12 * p.Value.Weights[month - 1])
            }))
            .ToArray();
    }
}
