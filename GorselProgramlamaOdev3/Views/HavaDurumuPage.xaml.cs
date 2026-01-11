using System.Collections.ObjectModel;
using System.Text.Json;
using GorselProgramlamaOdev3.Models;

namespace GorselProgramlamaOdev3.Views;

public partial class HavaDurumuPage : ContentPage
{
    public ObservableCollection<SehirModel> SehirListesi { get; set; } = new();

    public HavaDurumuPage()
    {
        InitializeComponent();
        lstSehirler.ItemsSource = SehirListesi;
        SehirleriYukle(); // Hata listendeki 14. satýr hatasýný çözer
    }

    private void OnSehirEkleClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(entSehir.Text))
        {
            string input = entSehir.Text.Trim();

            // 1. DÝKKAT-1: Link için temizleme (MGM sitesi için küçük harf ve Ýngilizce karakter)
            // Bu kýsým arka planda MGM'den veri çekmek için kullanýlýr.
            string temizLink = input.ToLower()
                .Replace("ç", "c")
                .Replace("ö", "o")
                .Replace("þ", "s")
                .Replace("ý", "i")
                .Replace("ü", "u")
                .Replace("ð", "g");

            // 2. DÝKKAT-1: Ekranda görünecek adý BARTIN kuralýna göre düzenliyoruz.
            // "i" harfini "ý"ya, "Ý" harfini "I"ya çevirip sonra büyütüyoruz.
            // Böylece "Ýzmir" yazsan da ekranda "IZMIR" görünür.
            string ekrandaGorunecekAd = input.Replace("i", "ý")
                                             .Replace("Ý", "I")
                                             .ToUpper();

            // Listeye ekleme yapýyoruz
            SehirListesi.Add(new SehirModel
            {
                SehirAdi = ekrandaGorunecekAd,
                // MGM Linkine baþlangýç ve bitiþ günü ekleyerek ikonun gelmesini garantiliyoruz
                DurumIkon = $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={temizLink}&basla=1&bitir=5"
            });

            SehirleriKaydet();
            entSehir.Text = "";
        }
    }

    private void OnSehirSilClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is SehirModel sehir)
        {
            SehirListesi.Remove(sehir);
            SehirleriKaydet(); // Hata listendeki 44. satýr hatasýný çözer
        }
    }

    // JSON Kayýt ve Yükleme Metotlarý (Bu kýsým eksik olduðu için hata alýyorsun)
    private void SehirleriKaydet()
    {
        string json = JsonSerializer.Serialize(SehirListesi);
        File.WriteAllText(Path.Combine(FileSystem.AppDataDirectory, "sehirler.json"), json);
    }

    private void SehirleriYukle()
    {
        string yol = Path.Combine(FileSystem.AppDataDirectory, "sehirler.json");
        if (File.Exists(yol))
        {
            var json = File.ReadAllText(yol);
            var liste = JsonSerializer.Deserialize<List<SehirModel>>(json);
            if (liste != null) foreach (var s in liste) SehirListesi.Add(s);
        }
    }
}