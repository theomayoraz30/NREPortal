namespace NREPortal.Web.Models;

// Monthly production history of one NRE source (source pages, line chart).
public class NreSourceHistoryViewModel
{
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public IReadOnlyList<NreMonthlyProductionViewModel> Production { get; set; } = Array.Empty<NreMonthlyProductionViewModel>();
}
