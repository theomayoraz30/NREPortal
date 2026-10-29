namespace NREPortal.Web.Models;

// One level of the breadcrumb. The last level has no Url because it is the current page.
public record BreadcrumbItem(string Label, string? Url = null);
