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
