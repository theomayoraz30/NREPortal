namespace NREPortal.Web.Models;

// Production of an NRE source for one month in kWh, mirroring the API response.
// Month is the first day of the month.
public class NreMonthlyProductionViewModel
{
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }
}
