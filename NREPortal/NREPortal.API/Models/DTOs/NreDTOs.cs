namespace NREPortal.API.Models.DTOs;

// Public shape of an NRE source sent to clients (icons panel, source pages).
public class NreSourceDTO
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

// Production of one NRE source in kWh, used by the comparison bar chart.
public class NreSourceProductionDTO
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double ProductionKwh { get; set; }
}

// Production [kWh] and average power [kW] of all NRE sources for one month, used by the homepage trend charts.
public class NreMonthlyTrendDTO
{
    // First day of the month.
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }
    public double PowerKw { get; set; }
}
