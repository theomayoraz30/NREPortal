using System.Text.Json;
using NREPortal.Web.Models;

namespace NREPortal.Web.Services;

// Stores the wizard answers in the user's session, so they survive moving from one step to another.
public static class RegistrationDraftSessionExtensions
{
    private const string SessionKey = "RegistrationDraft";

    public static RegistrationDraft GetRegistrationDraft(this ISession session)
    {
        var json = session.GetString(SessionKey);
        return json is null ? new RegistrationDraft() : JsonSerializer.Deserialize<RegistrationDraft>(json) ?? new RegistrationDraft();
    }

    public static void SetRegistrationDraft(this ISession session, RegistrationDraft draft)
    {
        session.SetString(SessionKey, JsonSerializer.Serialize(draft));
    }
}
