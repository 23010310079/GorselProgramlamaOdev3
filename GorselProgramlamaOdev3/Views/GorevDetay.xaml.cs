using GorselProgramlamaOdev3.Models;
using GorselProgramlamaOdev3.Services;

namespace GorselProgramlamaOdev3.Views;

public partial class GorevDetay : ContentPage
{
    private Gorev? _secilenGorev;

    public GorevDetay(Gorev? secilen = null)
    {
        InitializeComponent(); // XAML ile C# arasýndaki baðý kurar
        _secilenGorev = secilen;

        if (_secilenGorev != null)
        {
            txtBaslik.Text = _secilenGorev.Baslik;
            txtDetay.Text = _secilenGorev.Detay;
            dpTarih.Date = _secilenGorev.Tarih.Date;
            tpSaat.Time = _secilenGorev.Tarih.TimeOfDay;
        }
    }

    private async void Kaydet_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            await DisplayAlert("Uyarý", "Baþlýk alaný boþ geçilemez!", "Tamam");
            return;
        }

        var gorev = _secilenGorev ?? new Gorev();
        gorev.Baslik = txtBaslik.Text;
        gorev.Detay = txtDetay.Text ?? "";
        gorev.Tarih = dpTarih.Date + tpSaat.Time;

        await FirebaseServis.UpdateAsync(gorev);
        await Navigation.PopModalAsync();
    }

    private async void Iptal_Clicked(object sender, EventArgs e) => await Navigation.PopModalAsync();
}