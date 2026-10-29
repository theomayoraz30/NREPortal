namespace NREPortal.DAL.Entities;

// Monthly production of one NRE source, in kWh.
public class NreProduction
{
    public int NreProductionId { get; set; }
    public int NreSourceId { get; set; }
    // First day of the month the production relates to.
    public DateOnly Month { get; set; }
    public double ProductionKwh { get; set; }

    public NreSource NreSource { get; set; } = null!;
}
