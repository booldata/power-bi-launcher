using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace PowerBILauncher;

public sealed partial class SettingsPanelSession
{
    private List<CompanionApp> _apps = new();

    private bool _offeredSearch;

    private Guid? _restoreFocusAppId;

    private string? _restoreFocusAction;

    private bool _restoreFocusAdd;

    private async void ToggleApps(object sender, RoutedEventArgs args)
    {
        if (_suppressFormEvents || _panel == null) return;
        RenderApps();
        var settings = _lifecycle.Settings;
        if (!_panel.ShowApps.IsOn || _offeredSearch || settings.HasEnabledCompanionApps ||
            settings.ShowCompanionApps || settings.CompanionApps.Count > 0) return;

        _offeredSearch = true;
        var dialog = new ContentDialog
        {
            XamlRoot = _panel.XamlRoot,
            Title = AppChrome.Get("CompanionApp_SearchPromptTitle"),
            Content = AppChrome.Get("CompanionApp_SearchPromptBody"),
            PrimaryButtonText = AppChrome.Get("CompanionApp_SearchAndAdd"),
            CloseButtonText = AppChrome.Get("CompanionApp_NotNow"),
            DefaultButton = ContentDialogButton.Primary
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary) await SearchCommonAppsAsync();
    }

    private async void SearchCommonApps(object sender, RoutedEventArgs args) => await SearchCommonAppsAsync();

    private async Task SearchCommonAppsAsync()
    {
        var panel = _panel;
        if (panel == null || !panel.SearchCommonApps.IsEnabled) return;
        var draft = _apps;
        panel.SearchCommonApps.IsEnabled = false;
        panel.CommonAppsStatus.Text = AppChrome.Get("CompanionApp_Searching");
        panel.CommonAppsStatus.Visibility = Visibility.Visible;
        try
        {
            var found = await Task.Run(_lifecycle.FindCommonPrograms);
            if (panel != _panel || draft != _apps) return;
            if (!panel.ShowApps.IsOn)
            {
                panel.CommonAppsStatus.Visibility = Visibility.Collapsed;
                return;
            }
            int added = CommonAppSearch.AppendNew(draft, found);
            panel.CommonAppsStatus.Text = added switch
            {
                0 when found.Count == 0 => AppChrome.Get("CompanionApp_SearchNone"),
                0 => AppChrome.Get("CompanionApp_SearchAllPresent"),
                1 => AppChrome.Get("CompanionApp_SearchAddedOne"),
                _ => AppChrome.Format("CompanionApp_SearchAddedMany", added)
            };
            RenderApps();
        }
        catch (Exception)
        {
            if (panel == _panel && draft == _apps)
                panel.CommonAppsStatus.Text = AppChrome.Get("CompanionApp_SearchFailed");
        }
        finally
        {
            if (panel == _panel && draft == _apps) panel.SearchCommonApps.IsEnabled = true;
        }
    }

    private async void AddApp(object sender, RoutedEventArgs args) => await EditAppAsync(null);

    private void RenderApps()
    {
        if (_panel == null) return;
        _panel.AppEditor.Visibility = _panel.ShowApps.IsOn ? Visibility.Visible : Visibility.Collapsed;
        _panel.AppsEmptyText.Visibility =
            _panel.ShowApps.IsOn && _apps.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        var rows = _panel.AppRows.Children;
        rows.Clear();
        foreach (var app in _apps)
        {
            rows.Add(CreateAppRow(app));
        }
        RestoreAppFocus();
        if (!_suppressFormEvents) UpdateSaveChrome();
    }

    private Grid CreateAppRow(CompanionApp app)
    {
        var row = new Grid { ColumnSpacing = 8, RowSpacing = 2 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        row.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        row.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        AutomationProperties.SetName(row, AppChrome.Format("CompanionApp_RowName", app.Name, app.Path));

        var name = new TextBlock
        {
            Text = app.Name,
            TextWrapping = TextWrapping.WrapWholeWords,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
        };
        var path = new TextBlock
        {
            Text = app.Path,
            Opacity = 0.7,
            TextWrapping = TextWrapping.Wrap,
            IsTextSelectionEnabled = true
        };
        ToolTipService.SetToolTip(path, app.Path);
        Grid.SetRow(path, 1);

        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 4,
            VerticalAlignment = VerticalAlignment.Top
        };
        Grid.SetColumn(actions, 1);
        Grid.SetRowSpan(actions, 2);

        int index = _apps.IndexOf(app);
        actions.Children.Add(CreateMoveButton(
            app,
            "MoveUp",
            "\uE70E",
            AppChrome.Get("CompanionApp_MoveUp"),
            AppChrome.Format("CompanionApp_MoveUpNamed", app.Name),
            index > 0,
            () => MoveApp(app, index, -1)));
        actions.Children.Add(CreateMoveButton(
            app,
            "MoveDown",
            "\uE70D",
            AppChrome.Get("CompanionApp_MoveDown"),
            AppChrome.Format("CompanionApp_MoveDownNamed", app.Name),
            index < _apps.Count - 1,
            () => MoveApp(app, index, 1)));
        actions.Children.Add(CreateTextButton(
            app,
            "Edit",
            AppChrome.Get("CompanionApp_Edit"),
            AppChrome.Format("CompanionApp_EditNamed", app.Name),
            async () => await EditAppAsync(app)));
        actions.Children.Add(CreateTextButton(
            app,
            "Remove",
            AppChrome.Get("CompanionApp_Remove"),
            AppChrome.Format("CompanionApp_RemoveNamed", app.Name),
            () => RemoveApp(app)));

        row.Children.Add(name);
        row.Children.Add(path);
        row.Children.Add(actions);

        if (app.Validate(_apps) is CompanionAppValidationKind kind)
        {
            var error = new TextBlock
            {
                Text = AppChrome.CompanionAppValidation(kind),
                TextWrapping = TextWrapping.WrapWholeWords,
                Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
            };
            AutomationProperties.SetLiveSetting(error, AutomationLiveSetting.Polite);
            Grid.SetRow(error, 2);
            Grid.SetColumnSpan(error, 2);
            row.Children.Add(error);
        }

        return row;
    }

    private Button CreateMoveButton(
        CompanionApp app,
        string action,
        string glyph,
        string tooltip,
        string automationName,
        bool enabled,
        Action onClick)
    {
        var button = new Button
        {
            Content = new FontIcon { Glyph = glyph, FontSize = 16 },
            IsEnabled = enabled,
            Padding = new Thickness(8),
            Tag = new AppRowFocus(app.Id, action)
        };
        ToolTipService.SetToolTip(button, tooltip);
        AutomationProperties.SetName(button, automationName);
        AutomationProperties.SetHelpText(button, tooltip);
        button.Click += (_, _) => onClick();
        return button;
    }

    private Button CreateTextButton(
        CompanionApp app,
        string action,
        string label,
        string automationName,
        Action onClick)
    {
        var button = new Button
        {
            Content = label,
            Tag = new AppRowFocus(app.Id, action)
        };
        ToolTipService.SetToolTip(button, automationName);
        AutomationProperties.SetName(button, automationName);
        button.Click += (_, _) => onClick();
        return button;
    }

    private void MoveApp(CompanionApp app, int index, int offset)
    {
        _apps.RemoveAt(index);
        _apps.Insert(index + offset, app);
        int nextIndex = index + offset;
        _restoreFocusAppId = app.Id;
        _restoreFocusAction = offset < 0
            ? (nextIndex > 0 ? "MoveUp" : "MoveDown")
            : (nextIndex < _apps.Count - 1 ? "MoveDown" : "MoveUp");
        RenderApps();
    }

    private void RemoveApp(CompanionApp app)
    {
        if (_draft.CheckMemberships(_apps.Where(a => a.Id != app.Id)) is SettingsIssue issue)
        {
            string message = AppChrome.SettingsIssue(issue);
            if (_panel != null)
            {
                _panel.CommonAppsStatus.Text = message;
                _panel.CommonAppsStatus.Visibility = Visibility.Visible;
            }
            _host.ShowMessage(message, 10000);
            return;
        }

        int index = _apps.IndexOf(app);
        _apps.Remove(app);
        if (_apps.Count == 0)
        {
            _restoreFocusAdd = true;
        }
        else
        {
            CompanionApp next = _apps[Math.Min(index, _apps.Count - 1)];
            _restoreFocusAppId = next.Id;
            _restoreFocusAction = "Edit";
        }
        RenderApps();
    }

    private void RestoreAppFocus()
    {
        if (_panel == null) return;
        if (_restoreFocusAdd)
        {
            _restoreFocusAdd = false;
            _panel.AddApp.Focus(FocusState.Keyboard);
            _restoreFocusAppId = null;
            _restoreFocusAction = null;
            return;
        }

        if (_restoreFocusAppId is not Guid appId || _restoreFocusAction is not string action)
        {
            return;
        }

        _restoreFocusAppId = null;
        _restoreFocusAction = null;
        foreach (var child in _panel.AppRows.Children)
        {
            if (FindFocusButton(child, appId, action) is Button button && button.IsEnabled)
            {
                button.Focus(FocusState.Keyboard);
                return;
            }
        }
    }

    private static Button? FindFocusButton(DependencyObject node, Guid appId, string action)
    {
        if (node is Button button && button.Tag is AppRowFocus tag && tag.Id == appId && tag.Action == action)
        {
            return button;
        }

        if (node is Panel panel)
        {
            foreach (var child in panel.Children)
            {
                if (FindFocusButton(child, appId, action) is Button match) return match;
            }
        }

        return null;
    }

    private async Task EditAppAsync(CompanionApp? original)
    {
        var search = new AutoSuggestBox
        {
            Header = AppChrome.Get("CompanionApp_SearchInstalled"),
            PlaceholderText = AppChrome.Get("CompanionApp_SearchInstalledPlaceholder")
        };
        var path = new TextBox
        {
            Header = AppChrome.Get("CompanionApp_PathHeader"),
            Text = original?.Path ?? "",
            PlaceholderText = AppChrome.Get("CompanionApp_PathPlaceholder")
        };
        var pathHelp = HelpText(AppChrome.Get("CompanionApp_PathHelp"));
        var pathError = ErrorText();
        var browse = new Button { Content = AppChrome.Get("CompanionApp_Browse") };
        AutomationProperties.SetName(browse, AppChrome.Get("CompanionApp_Browse"));
        var name = new TextBox
        {
            Header = AppChrome.Get("CompanionApp_NameHeader"),
            Text = original?.Name ?? ""
        };
        var nameHelp = HelpText(AppChrome.Get("CompanionApp_NameHelp"));
        var nameError = ErrorText();
        var dialogError = ErrorText();
        var dialog = new ContentDialog
        {
            XamlRoot = _panel!.XamlRoot,
            Title = AppChrome.Get(original == null ? "CompanionApp_AddTitle" : "CompanionApp_EditTitle"),
            PrimaryButtonText = AppChrome.Get(original == null ? "CompanionApp_Add" : "CompanionApp_Apply"),
            CloseButtonText = AppChrome.Get("Dialog_Cancel"),
            DefaultButton = ContentDialogButton.Primary,
            Content = new StackPanel
            {
                Spacing = 8,
                Children = { search, path, pathHelp, pathError, browse, name, nameHelp, nameError, dialogError }
            }
        };
        var programs = Task.Run(_lifecycle.FindInstalledPrograms);
        search.TextChanged += async (_, e) =>
        {
            if (e.Reason != AutoSuggestionBoxTextChangeReason.UserInput) return;
            try
            {
                var choices = await programs;
                search.ItemsSource = choices.Where(a => a.Name.Contains(search.Text, StringComparison.OrdinalIgnoreCase))
                    .Take(20).ToList();
            }
            catch (Exception)
            {
                dialogError.Text = AppChrome.Get("CompanionApp_SearchFailed");
                dialogError.Visibility = Visibility.Visible;
            }
        };
        search.TextMemberPath = nameof(CompanionApp.Name);
        search.DisplayMemberPath = nameof(CompanionApp.Name);
        search.SuggestionChosen += (_, e) =>
        {
            var choice = (CompanionApp)e.SelectedItem;
            path.Text = choice.Path;
            name.Text = choice.Name;
            ClearFieldError(pathError);
            ClearFieldError(nameError);
        };
        string generated = "";
        path.TextChanged += (_, _) =>
        {
            ClearFieldError(pathError);
            if (name.Text.Length > 0 && name.Text != generated) return;
            generated = Path.GetFileNameWithoutExtension(path.Text.Trim().Trim('"'));
            name.Text = generated;
        };
        name.TextChanged += (_, _) => ClearFieldError(nameError);
        browse.Click += async (_, _) =>
        {
            if (await _host.PickPowerBiExecutablePathAsync() is string selected) path.Text = selected;
        };
        CompanionApp? draft = null;
        dialog.PrimaryButtonClick += (_, e) =>
        {
            ClearFieldError(pathError);
            ClearFieldError(nameError);
            ClearFieldError(dialogError);
            string file = path.Text.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(file))
            {
                ShowFieldError(pathError, AppChrome.CompanionAppValidation(CompanionAppValidationKind.PathNotFullyQualified));
                path.Focus(FocusState.Programmatic);
                e.Cancel = true;
                return;
            }
            try
            {
                draft = new(original?.Id ?? Guid.NewGuid(), name.Text.Trim(), Path.GetFullPath(file));
            }
            catch (Exception ex) when (ex is IOException or ArgumentException or NotSupportedException)
            {
                ShowFieldError(pathError, AppChrome.Get("CompanionAppValidation_PathInvalid"));
                path.Focus(FocusState.Programmatic);
                e.Cancel = true;
                return;
            }
            if (draft.Validate(_apps) is not CompanionAppValidationKind kind) return;
            string message = AppChrome.CompanionAppValidation(kind);
            if (kind is CompanionAppValidationKind.NameEmpty
                or CompanionAppValidationKind.NameReserved
                or CompanionAppValidationKind.NameDuplicate)
            {
                ShowFieldError(nameError, message);
                name.Focus(FocusState.Programmatic);
            }
            else
            {
                ShowFieldError(pathError, message);
                path.Focus(FocusState.Programmatic);
            }
            e.Cancel = true;
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        if (original == null)
        {
            _apps.Add(draft!);
            _restoreFocusAppId = draft!.Id;
            _restoreFocusAction = "Edit";
        }
        else
        {
            _apps[_apps.IndexOf(original)] = draft!;
            _restoreFocusAppId = draft!.Id;
            _restoreFocusAction = "Edit";
        }
        RenderApps();
    }

    private static TextBlock HelpText(string text) => new()
    {
        Text = text,
        Opacity = 0.7,
        TextWrapping = TextWrapping.WrapWholeWords
    };

    private static TextBlock ErrorText()
    {
        var error = new TextBlock
        {
            TextWrapping = TextWrapping.WrapWholeWords,
            Visibility = Visibility.Collapsed,
            Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
        };
        AutomationProperties.SetLiveSetting(error, AutomationLiveSetting.Assertive);
        return error;
    }

    private static void ShowFieldError(TextBlock error, string message)
    {
        error.Text = message;
        error.Visibility = Visibility.Visible;
    }

    private static void ClearFieldError(TextBlock error)
    {
        error.Text = "";
        error.Visibility = Visibility.Collapsed;
    }

    private readonly record struct AppRowFocus(Guid Id, string Action);
}
