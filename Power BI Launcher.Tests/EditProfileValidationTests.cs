namespace PowerBILauncher.Tests;

public class EditProfileValidationTests
{
    [Theory]
    [InlineData(true, 0, true)]
    [InlineData(false, 1, true)]
    [InlineData(true, 1, true)]
    [InlineData(false, 0, false)]
    public void HasAtLeastOneApp_requires_power_bi_or_a_companion(
        bool onPowerBi,
        int companionAppCount,
        bool expected)
    {
        Assert.Equal(expected, EditProfileValidation.HasAtLeastOneApp(onPowerBi, companionAppCount));
    }

    [Fact]
    public void AppsIssue_is_silent_while_the_apps_list_is_hidden()
    {
        Assert.Null(EditProfileValidation.AppsIssue(appsVisible: false, onPowerBi: false, companionAppCount: 0));
    }

    [Fact]
    public void AppsIssue_asks_for_at_least_one_app_when_none_are_checked()
    {
        Assert.Equal(
            EditProfileFieldIssueKind.AppsRequired,
            EditProfileValidation.AppsIssue(appsVisible: true, onPowerBi: false, companionAppCount: 0));
    }

    [Fact]
    public void IdentityIssue_is_silent_when_identity_is_off()
    {
        Assert.Null(EditProfileValidation.IdentityIssue(identityEnabled: false, identityText: ""));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IdentityIssue_asks_for_an_identity_when_the_field_is_empty(string? identityText)
    {
        Assert.Equal(
            EditProfileFieldIssueKind.IdentityEmpty,
            EditProfileValidation.IdentityIssue(identityEnabled: true, identityText));
    }

    [Theory]
    [InlineData(@"CONTOSO\JSmith")]
    [InlineData("jsmith@contoso.com")]
    public void IdentityIssue_accepts_domain_user_and_upn(string identityText)
    {
        Assert.Null(EditProfileValidation.IdentityIssue(identityEnabled: true, identityText));
    }

    [Fact]
    public void PasswordIssue_waits_until_the_identity_text_is_present()
    {
        Assert.Null(EditProfileValidation.PasswordIssue(
            identityEnabled: true,
            identityText: "",
            savedIdentityText: null,
            password: "",
            passwordSaved: false,
            replacingPassword: false,
            passwordUnavailable: false));
    }

    [Fact]
    public void PasswordIssue_asks_for_a_password_when_adding_an_identity()
    {
        Assert.Equal(
            EditProfileFieldIssueKind.PasswordRequired,
            EditProfileValidation.PasswordIssue(
                identityEnabled: true,
                identityText: @"CONTOSO\JSmith",
                savedIdentityText: null,
                password: "",
                passwordSaved: false,
                replacingPassword: false,
                passwordUnavailable: false));
    }

    [Fact]
    public void PasswordIssue_is_silent_when_a_saved_password_can_be_kept()
    {
        Assert.Null(EditProfileValidation.PasswordIssue(
            identityEnabled: true,
            identityText: @"CONTOSO\JSmith",
            savedIdentityText: @"CONTOSO\JSmith",
            password: "",
            passwordSaved: true,
            replacingPassword: false,
            passwordUnavailable: false));
    }

    [Fact]
    public void PasswordIssue_asks_for_a_password_when_the_identity_changes()
    {
        Assert.Equal(
            EditProfileFieldIssueKind.PasswordRequired,
            EditProfileValidation.PasswordIssue(
                identityEnabled: true,
                identityText: @"CONTOSO\New",
                savedIdentityText: @"CONTOSO\Old",
                password: "",
                passwordSaved: true,
                replacingPassword: false,
                passwordUnavailable: false));
    }

    [Fact]
    public void PasswordIssue_asks_for_a_password_when_replacing_or_unavailable()
    {
        Assert.Equal(
            EditProfileFieldIssueKind.PasswordRequired,
            EditProfileValidation.PasswordIssue(
                identityEnabled: true,
                identityText: @"CONTOSO\JSmith",
                savedIdentityText: @"CONTOSO\JSmith",
                password: "",
                passwordSaved: true,
                replacingPassword: true,
                passwordUnavailable: false));
        Assert.Equal(
            EditProfileFieldIssueKind.PasswordRequired,
            EditProfileValidation.PasswordIssue(
                identityEnabled: true,
                identityText: @"CONTOSO\JSmith",
                savedIdentityText: @"CONTOSO\JSmith",
                password: "",
                passwordSaved: false,
                replacingPassword: false,
                passwordUnavailable: true));
    }
}
