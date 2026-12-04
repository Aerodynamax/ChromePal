using Microsoft.CommandPalette.Extensions.Toolkit;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using static GooglePal.Pages.SettingsManager;

namespace GooglePal.Pages;

public class SettingsChangedEventArgs : EventArgs
{
    public string BaseConfigPath { get; }
    public bool OpenInNewBrowser { get; }
    public int HistoryLength { get; }
    public int SuggestionLength { get; }
    public bool ShowLoading { get; }
    public bool ShowOpening { get; }
    public bool IncludeKnowlegdePanels { get; }
    public bool KnowlegdePanelImages { get; }

    public AIInSearchMode AIInSearchMode { get; }

    public SettingsChangedEventArgs(string baseConfigPath, bool openInNewBrowser, int historyLength, int suggestionLength, bool showLoading, bool showOpening, bool knowlegePanels, bool knowlegeImages, AIInSearchMode aiInSearchMode)
    {
        BaseConfigPath = baseConfigPath;
        OpenInNewBrowser = openInNewBrowser;
        SuggestionLength = suggestionLength;
        HistoryLength = historyLength;
        ShowLoading = showLoading;
        ShowOpening = showOpening;
        IncludeKnowlegdePanels = knowlegePanels;
        KnowlegdePanelImages = knowlegeImages;
        AIInSearchMode = aiInSearchMode;
    }
}


// [https://github.com/tanchekwei/VisualStudioCodeForCommandPalette/blob/main/WorkspaceLauncherForVSCode/Classes/SettingsManager.cs]
public class SettingsManager : JsonSettingsManager
{
    private static readonly string _namespace = "ChromePal";

    public event EventHandler<SettingsChangedEventArgs>? OnSettingsSaved;

    private static string Namespaced(string propertyName) => $"{_namespace}.{propertyName}";


    // open in new browser
    private readonly ToggleSetting _OpenInNewBrowser = new(
        key: Namespaced(nameof(OpenInNewBrowser)),
        label: "Open in new browser",
        description: "Open queries in a new browser window.",
        defaultValue: false
    );
    public bool OpenInNewBrowser => _OpenInNewBrowser.Value;


    // show loading indicator
    private readonly ToggleSetting _ShowLoading = new(
        key: Namespaced(nameof(ShowLoading)),
        label: "Show loading indicator",
        description: "Enable/Disable the blue continuous loading indicator.",
        defaultValue: true
    );
    public bool ShowLoading => _ShowLoading.Value;

    // show opening indicator
    private readonly ToggleSetting _ShowOpening = new(
        key: Namespaced(nameof(ShowOpening)),
        label: "Show opening Chrome indicator",
        description: "Enable/Disable showing a \"Opening Chrome\" page while waiting for the browser to open.",
        defaultValue: true
    );
    public bool ShowOpening => _ShowOpening.Value;


    // show knowledge panels
    private readonly ToggleSetting _IncludeKnowledgePanels = new(
        key: Namespaced(nameof(IncludeKnowledgePanels)),
        label: "Include Knowledge Panel suggestions",
        description: "Enable/Disable Google Knowledge Panels that display short desciptions of relevant topics.",
        defaultValue: true
    );
    public bool IncludeKnowledgePanels => _IncludeKnowledgePanels.Value;

    // show knowledge panel images
    private readonly ToggleSetting _KnowledgePanelImages = new(
        key: Namespaced(nameof(KnowledgePanelImages)),
        label: "Include images in Knowledge Panel suggestions",
        description: "Enable/Disable image icons for Google Knowledge Panel suggestions.",
        defaultValue: false
    );
    public bool KnowledgePanelImages => _KnowledgePanelImages.Value;


    // TODO: add static profile options

    private readonly ToggleSetting _ProfilesStatic = new(
        key: nameof(ProfilesStatic),
        label: "Static profile list",
        description: "Keep profile list static.",
        defaultValue: false
    );
    public bool ProfilesStatic => _ProfilesStatic.Value;

    private readonly ChoiceSetSetting _ProfileList = new(
        key: Namespaced(nameof(ProfileList)),
        label: "Profile List",
        description: "Set the list of profiles.",
        choices: [
            new ChoiceSetSetting.Choice("TODO", "0")
            ]
    );
    public int ProfileList
    {
        get
        {
            if (int.TryParse(_ProfileList.Value, out var result))
            {
                return result;
            }
            // default
            return 25;
        }
    }


    // show ai overviews in search

    private readonly ChoiceSetSetting _AIInSearch = new(
        key: Namespaced(nameof(AIInSearch)),
        label: "AI in search",
        description: "Choose when Google AI Overviews should be visible in search (does not effect suggestions or results).",
        choices: [
            new ChoiceSetSetting.Choice("Default",  "DEFAULT"),
            new ChoiceSetSetting.Choice("Only generic searches",  "AUTO"),
            new ChoiceSetSetting.Choice("Never", "NEVER"),
        ]
    );
    public enum AIInSearchMode
    {
        DEFAULT = 0,
        AUTO    = 1,
        NEVER   = 2,
    }

    public AIInSearchMode AIInSearch
    {
        get
        {
            if (Enum.TryParse<AIInSearchMode>(_AIInSearch.Value, out var result))
            {
                return result;
            }
            // default
            return AIInSearchMode.AUTO;
        }
    }



    // page suggestion amount
    private readonly ChoiceSetSetting _SuggestionLength = new(
        key: Namespaced(nameof(SuggestionLength)),
        label: "Max suggestion count",
        description: "Set the max number of suggestions that can appear in search (not including exact search).",
        choices: [
            new ChoiceSetSetting.Choice("All",  "50"),
            new ChoiceSetSetting.Choice("20",   "20"),
            new ChoiceSetSetting.Choice("10",   "10"),
            new ChoiceSetSetting.Choice("7",    "7"),
            new ChoiceSetSetting.Choice("5",    "5"),
            new ChoiceSetSetting.Choice("None", "0"),
        ]
    );
    public int SuggestionLength
    {
        get
        {
            if (int.TryParse(_SuggestionLength.Value, out var result))
            {
                return result;
            }
            // default
            return 7;
        }
    }


    // history length
    private readonly ChoiceSetSetting _HistoryLength = new(
        key: Namespaced(nameof(HistoryLength)),
        label: "Max history length",
        description: "Set the max seach history length.",
        choices: [
            new ChoiceSetSetting.Choice("Infinite",  "99999"),
            new ChoiceSetSetting.Choice("50",  "50"),
            new ChoiceSetSetting.Choice("25",  "25"),
            new ChoiceSetSetting.Choice("10",  "10"),
            new ChoiceSetSetting.Choice("5",    "5"),
            new ChoiceSetSetting.Choice("None", "0"),
        ]
    );
    public int HistoryLength
    {
        get
        {
            if (int.TryParse(_HistoryLength.Value, out var result))
            {
                return result;
            }
            // default
            return 25;
        }
    }


    public SettingsManager()
    {
        FilePath = SettingsJsonPath();

        Settings.Add(_SuggestionLength);

        Settings.Add(_IncludeKnowledgePanels);
        Settings.Add(_KnowledgePanelImages);
        
        Settings.Add(_HistoryLength);

        Settings.Add(_ShowLoading);

        Settings.Add(_ShowOpening);

        Settings.Add(_OpenInNewBrowser);

        Settings.Add(_AIInSearch);


        LoadSettings();

        Settings.SettingsChanged += (s, a) =>
        {
            OnSettingsSaved?.Invoke(this, new(SETTINGS_CONFIG_DIRECTORY, OpenInNewBrowser, HistoryLength, SuggestionLength, ShowLoading, ShowOpening, IncludeKnowledgePanels, KnowledgePanelImages, AIInSearch));
            
            SaveSettings();
        };
    }

    internal static readonly string SETTINGS_CONFIG_DIRECTORY = Utilities.BaseSettingsPath("ChromePal");

    internal static string SettingsJsonPath()
    {
        Directory.CreateDirectory(SETTINGS_CONFIG_DIRECTORY);
        return Path.Combine(SETTINGS_CONFIG_DIRECTORY, "settings.json");
    }

    // send history update (used in initialisation)
    public void SendSavedUpdateEvent()
    {
        OnSettingsSaved?.Invoke(this, new(SETTINGS_CONFIG_DIRECTORY, OpenInNewBrowser, HistoryLength, SuggestionLength, ShowLoading, ShowOpening, IncludeKnowledgePanels, KnowledgePanelImages, AIInSearch));
    }
}
