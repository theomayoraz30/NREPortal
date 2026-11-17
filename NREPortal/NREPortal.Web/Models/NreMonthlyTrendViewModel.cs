namespace NREPortal.Web.Models;

// Production [kWh] and power [kW] of the canton for one month, mirroring the API trend response.
public class NreMonthlyTrendViewModel
{
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }
    public double PowerKw { get; set; }
}
