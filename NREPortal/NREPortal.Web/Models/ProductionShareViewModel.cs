namespace NREPortal.Web.Models;

// Share of one category in the canton's production, mirroring the API breakdown response.
public class ProductionShareViewModel
{
    public string Name { get; set; } = string.Empty;
    public double ProductionKwh { get; set; }
    public double SharePercent { get; set; }
}
