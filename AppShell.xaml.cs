using assessment2526.Views;
namespace assessment2526
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Register routes for navigation to different pages in the app
            Routing.RegisterRoute("addflashcard", typeof(AddFlashcardPage));
            Routing.RegisterRoute("editflashcard", typeof(AddFlashcardPage));
            Routing.RegisterRoute("flashcardmap", typeof(FlashcardMapPage));
            Routing.RegisterRoute("help", typeof(HelpPage));
        }
    }
}
