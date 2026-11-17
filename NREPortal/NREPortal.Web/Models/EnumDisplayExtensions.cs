using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace NREPortal.Web.Models;

public static class EnumDisplayExtensions
{
    // Label shown to the user, taken from the [Display(Name = ...)] of the enum value.
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
