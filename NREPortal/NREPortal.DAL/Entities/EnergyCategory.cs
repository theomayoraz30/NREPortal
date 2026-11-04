namespace NREPortal.DAL.Entities;

// Production category of the canton that is not an NRE source (run-of-river and storage hydro),
// shown next to the NRE total in the homepage pie chart.
public class EnergyCategory
{
    public int EnergyCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    // Production over the same year as the NRE productions.
    public double YearlyProductionKwh { get; set; }
}
