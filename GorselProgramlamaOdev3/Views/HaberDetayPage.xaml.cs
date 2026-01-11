namespace GorselProgramlamaOdev3.Views;

public partial class HaberDetayPage : ContentPage
{
    string _haberUrl;

    public HaberDetayPage(string url)
    {
        InitializeComponent();
        _haberUrl = url;
        webHaberDetay.Source = url; // WebView'a haber linkini yükler
    }

    private async void ShareClicked(object sender, EventArgs e)
    {
        //  Haberi paylaþma fonksiyonu
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _haberUrl,
            Title = "Haberi Paylaþ"
        });
    }
}