using Microsoft.Maui.Controls;
using System;
using System.Net.Http.Json;
using GorselProgramlamaOdev3.Models;

namespace GorselProgramlamaOdev3.Views
{
    public partial class HaberlerPage : ContentPage
    {
        public HaberlerPage()
        {
            InitializeComponent();
            _ = HaberleriGetir("manset");
        }

        // XAML'deki KategoriClicked hatasýný çözen metot
        private async void KategoriClicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string kategori = btn.CommandParameter?.ToString() ?? "manset";

                //  Türkçe karakter temizleme 
                string temiz = kategori.ToLower()
                    .Replace("ç", "c").Replace("ö", "o").Replace("þ", "s")
                    .Replace("ý", "i").Replace("ü", "u").Replace("ð", "g");

                await HaberleriGetir(temiz);
            }
        }

        private async Task HaberleriGetir(string kategori)
        {
            string rssUrl = $"https://www.trthaber.com/{kategori}_articles.rss";
            string apiUrl = $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";

            using HttpClient client = new();
            try
            {
                var response = await client.GetFromJsonAsync<HaberRoot>(apiUrl);
                if (response?.Items != null)
                    lstHaberler.ItemsSource = response.Items;
            }
            catch { }
        }

        // XAML'deki OnHaberSelected hatasýný çözmemize yarayan metot
        private async void OnHaberSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Haber secilenHaber)
            {
                // Haber detay sayfasýný açar ve linki gönderir
                await Navigation.PushAsync(new HaberDetayPage(secilenHaber.Link));
                lstHaberler.SelectedItem = null;
            }
        }

        // HaberRoot sýnýfýný güncelleme, Items özelliðini ekleme
        private class HaberRoot
        {
            public List<Haber> Items { get; set; }
        }
    }
}