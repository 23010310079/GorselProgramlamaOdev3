using GorselProgramlamaOdev3.Models;
using GorselProgramlamaOdev3.Services;

namespace GorselProgramlamaOdev3.Views;

public partial class YapilacaklarPage : ContentPage
{
    public YapilacaklarPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // XAML tarafýndaki x:Name="lstGorevler" ile artýk uyumlu
        lstGorevler.ItemsSource = await FirebaseServis.GetAllAsync();
    }

    private async void EkleClicked(object sender, EventArgs e)
    {
        // GorevDetay sayfasý parametresiz (yeni kayýt) çaðrýlýyor
        await Navigation.PushModalAsync(new GorevDetay(null));
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Seçilen öðe Gorev modeline dönüþtürülüp detay sayfasýna gönderiliyor
        if (e.CurrentSelection.FirstOrDefault() is Gorev secilen)
        {
            await Navigation.PushModalAsync(new GorevDetay(secilen));
            lstGorevler.SelectedItem = null; // Seçimi temizle
        }
    }

    private async void SilClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Gorev gorev)
        {
            bool answer = await DisplayAlert("Onay", "Bu görevi silmek istediðinize emin misiniz?", "Evet", "Hayýr");
            if (answer)
            {
                await FirebaseServis.DeleteAsync(gorev.Id);
                lstGorevler.ItemsSource = await FirebaseServis.GetAllAsync(); // Listeyi yenile
            }
        }
    }
}