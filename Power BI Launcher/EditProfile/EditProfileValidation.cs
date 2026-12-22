namespace PowerBILauncher;

public enum EditProfileFieldIssueKind
{
    AppsRequired,
    IdentityEmpty,
    PasswordRequired
}

/// <summary>
/// UI-free Edit Profile field checks for Apps membership, Windows network identity, and password.
/// </summary>
public static class EditProfileValidation
{
    public static bool HasAtLeastOneApp(bool onPowerBi, int companionAppCount) =>
        onPowerBi || companionAppCount > 0;

    public static EditProfileFieldIssueKind? AppsIssue(bool appsVisible, bool onPowerBi, int companionAppCount)
    {
        if (!appsVisible)
        {
            return null;
        }

        return HasAtLeastOneApp(onPowerBi, companionAppCount)
            ? null
            : EditProfileFieldIssueKind.AppsRequired;
    }

    public static EditProfileFieldIssueKind? IdentityIssue(bool identityEnabled, string? identityText)
    {
        if (!identityEnabled)
        {
            return null;
        }

        return WindowsNetworkIdentityText.TryParse(identityText, out _, out _)
            ? null
            : EditProfileFieldIssueKind.IdentityEmpty;
    }

    public static EditProfileFieldIssueKind? PasswordIssue(
        bool identityEnabled,
        string? identityText,
        string? savedIdentityText,
        string? password,
        bool passwordSaved,
        bool replacingPassword,
        bool passwordUnavailable)
    {
        if (!identityEnabled || IdentityIssue(identityEnabled, identityText) is not null)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(password))
        {
            return null;
        }

        if (passwordUnavailable || replacingPassword || !passwordSaved)
        {
            return EditProfileFieldIssueKind.PasswordRequired;
        }

        string? current = WindowsNetworkIdentityText.Normalize(identityText);
        string? saved = WindowsNetworkIdentityText.Normalize(savedIdentityText);
        return string.Equals(current, saved, StringComparison.Ordinal)
            ? null
            : EditProfileFieldIssueKind.PasswordRequired;
    }
}
