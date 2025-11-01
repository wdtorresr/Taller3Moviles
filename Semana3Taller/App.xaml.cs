using Semana3Taller.Views;

namespace Semana3Taller;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        
        MainPage = new NavigationPage(new MainPage());
    }
}
