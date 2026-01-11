using GorselProgramlamaOdev3.Models;
using GorselProgramlamaOdev3.Services;

namespace GorselProgramlamaOdev3.Views;

public partial class KurlarPage : ContentPage
{
    public KurlarPage()
    {
        InitializeComponent();
        _ = VerileriYukle();
    }

    private async Task VerileriYukle()
    {
        // Artýk x:Name="loadingIndicator" tanýmlý olduðu için hata vermez
        loadingIndicator.IsRunning = true;
        loadingIndicator.IsVisible = true;

        try
        {
            // Servisindeki metodun adýnýn GetKurlarAsync olduðundan emin ol
            var sonuc = await KurServis.GetKurlarAsync();

            if (sonuc.liste != null)
            {
                lstKurlar.ItemsSource = sonuc.liste;
                lblDate.Text = $"Son Güncelleme: {sonuc.tarih}";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Veriler alýnamadý: " + ex.Message, "Tamam");
        }
        finally
        {
            loadingIndicator.IsRunning = false;
            loadingIndicator.IsVisible = false;
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await VerileriYukle();
    }
}