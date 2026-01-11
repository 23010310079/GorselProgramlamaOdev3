namespace GorselProgramlamaOdev3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Uygulama sekmelerle değil, senin GirisPage sayfanla başlar
        MainPage = new NavigationPage(new Views.GirisPage());
    }
}