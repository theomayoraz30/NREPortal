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

// Production of an NRE source for one month, in kWh. Month is the first day of the month.
public class NreMonthlyProductionDTO
{
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }
}

// Monthly production history of one NRE source, used by the source pages (line chart).
public class NreSourceHistoryDTO
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public IReadOnlyList<NreMonthlyProductionDTO> Production { get; set; } = Array.Empty<NreMonthlyProductionDTO>();
}
