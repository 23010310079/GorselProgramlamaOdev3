namespace GorselProgramlamaOdev3.Views;

public partial class AyarlarPage : ContentPage
{
    public AyarlarPage() => InitializeComponent();

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        // Koyu-Açýk Tema Deðiþimi
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }
}