using GorselProgramlamaOdev3.Services; // AuthServis'e eriþmek için

namespace GorselProgramlamaOdev3.Views;

public partial class GirisPage : ContentPage
{
    public GirisPage() => InitializeComponent();

    private async void OturumAc_Clicked(object sender, EventArgs e)
    {
        // Alanlarýn boþ olup olmadýðýný kontrol ederiz
        if (string.IsNullOrEmpty(entEmail.Text) || string.IsNullOrEmpty(entSifre.Text))
        {
            await DisplayAlert("Uyarý", "Lütfen e-posta ve þifrenizi girin.", "Tamam");
            return;
        }

        try
        {
            //  Firebase üzerinden giriþ 
            var sonuc = await AuthServis.GirisYap(entEmail.Text, entSifre.Text);

            //  Giriþ baþarýlýysa ana sayfaya (AppShell) yönlendir
            if (sonuc.User != null)
            {
                 
                Application.Current.MainPage = new AppShell();
            }
        }
        catch (Exception)
        {
            //  Hata durumunda kullanýcýya bilgi veririz
            await DisplayAlert("Hata", "Giriþ baþarýsýz! E-posta veya þifre hatalý.", "Tamam");
        }
    }

    private async void Kaydol_Clicked(object sender, EventArgs e)
    {
        // Hýzlý kayýt penceresi 
        string email = await DisplayPromptAsync("Kayýt", "E-posta adresinizi girin:");
        string sifre = await DisplayPromptAsync("Kayýt", "Þifrenizi belirleyin (en az 6 karakter):", keyboard: Keyboard.Numeric);

        if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(sifre))
        {
            try
            {
                await AuthServis.KayitOl(email, sifre);
                await DisplayAlert("Bilgi", "Hesabýnýz baþarýyla oluþturuldu! Giriþ yapabilirsiniz.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Kayýt baþarýsýz: " + ex.Message, "Tamam");
            }
        }
    }
}