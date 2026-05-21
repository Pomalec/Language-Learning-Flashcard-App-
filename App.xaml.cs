using assessment2526.Helpers;
using assessment2526.Services;

namespace assessment2526
{
    public partial class App : Application
    {
        private InterfaceDatabase? _databaseService;

        public App(InterfaceDatabase databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
        // OnStart is called when the application starts. Used to load and apply user settings from the database.
        protected override async void OnStart()
        {
            base.OnStart();

            // Load and apply settings when app starts
            await LoadAndApplySettingsAsync();
        }
        // Loads user settings from the database and applies them to the application (font size and theme)
        private async Task LoadAndApplySettingsAsync()
        {
            try
            {
                if (_databaseService != null)
                {
                    // Load settings from database
                    var settings = await _databaseService.GetSettingsAsync();

                    // Apply font size 
                    var resources = Application.Current?.Resources;
                    if (resources != null)
                    {
                        double baseFontSize = settings.FontSizeLevel switch
                        {
                            0 => 12.0,
                            1 => 14.0,
                            2 => 18.0,
                            3 => 24.0,
                            _ => 14.0
                        };

                        // Set values directly on top-level dictionary
                        resources["FontSizeSmall"] = baseFontSize * 0.857;
                        resources["FontSizeMedium"] = baseFontSize;
                        resources["FontSizeLarge"] = baseFontSize * 1.286;
                        resources["FontSizeExtraLarge"] = baseFontSize * 1.714;
                    }

                    // Apply theme and high contrast
                    ThemeHelper.ApplyTheme(settings.DarkMode, settings.HighContrast);
                }
            }
            catch (Exception ex)
            {
                // Use Default settings if loading fails and log the error
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
                ThemeHelper.ApplyTheme(darkMode: false, highContrast: false);
            }
        }
    }
}