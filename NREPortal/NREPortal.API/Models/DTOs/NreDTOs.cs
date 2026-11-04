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

// NRE installation shown on the map of the NER page and in its info window.
public class NreInstallationDTO
{
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    // Slug and name of the source: the slug picks the map icon, the name is the type in the info window.
    public string SourceSlug { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly LastUpdate { get; set; }
}

// Production [kWh] and average power [kW] of all NRE sources for one month, used by the homepage trend charts.
public class NreMonthlyTrendDTO
{
    // First day of the month.
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }
    public double PowerKw { get; set; }
}

// Share of one category (NRE total, run-of-river hydro, storage hydro) in the canton's production,
// used by the homepage pie chart.
public class ProductionShareDTO
{
    public string Name { get; set; } = string.Empty;
    public double ProductionKwh { get; set; }
    public double SharePercent { get; set; }
}
