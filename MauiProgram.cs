using assessment2526.Services;
using assessment2526.ViewModels;
using assessment2526.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Plugin.Maui.Audio;

namespace assessment2526
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                // Register CommunityToolkit.Maui for Toast notifications and other toolkit features
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register audio services for recording and playback
            builder.Services.AddSingleton(AudioManager.Current);

            //Register the database service
            builder.Services.AddSingleton<InterfaceDatabase, DatabaseService>();

            // Register the Hugging Face image classifier
            builder.Services.AddSingleton<IImageClassifier, HuggingFaceImageClassifier>();

            // Dependency injection for photo capture service for Android and a default implementation for unsupported platforms
#if ANDROID
            builder.Services.AddSingleton<IPhotoCapture, assessment2526.Platforms.Android.PhotoCaptureService>();
#else
            builder.Services.AddSingleton<IPhotoCapture, DefaultPhotoCapture>();
#endif

            // Register ViewModels
            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<FlashcardListViewModel>();
            builder.Services.AddSingleton<StudyModeViewModel>();
            builder.Services.AddTransient<AddFlashcardViewModel>();
            builder.Services.AddSingleton<SettingsViewModel>();
            builder.Services.AddTransient<FlashcardMapViewModel>();

            // Register Pages
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<FlashcardListPage>();
            builder.Services.AddSingleton<StudyModePage>();
            builder.Services.AddTransient<AddFlashcardPage>();
            builder.Services.AddSingleton<SettingsPage>();
            builder.Services.AddTransient<FlashcardMapPage>();
            builder.Services.AddTransient<HelpPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
