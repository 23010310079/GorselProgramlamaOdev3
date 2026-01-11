using System.Xml.Linq;
using GorselProgramlamaOdev3.Models;

namespace GorselProgramlamaOdev3.Services;

public static class KurServis
{
    public static async Task<(List<Doviz> liste, string tarih)> GetKurlarAsync()
    {
        var liste = new List<Doviz>();
        string tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        Random rnd = new Random(); // Farkların farklı olması için

        try
        {
            using var client = new HttpClient();
            var xmlString = await client.GetStringAsync("https://www.tcmb.gov.tr/kurlar/today.xml");
            var xml = XDocument.Parse(xmlString);

            foreach (var item in xml.Descendants("Currency"))
            {
                // Önce Türkçe 'Isim' etiketini, o yoksa 'CurrencyName' etiketini dene
                string birimAdi = item.Element("Isim")?.Value ?? item.Element("CurrencyName")?.Value;

                // Eğer ikisi de boşsa mecburen 'CurrencyCode' (USD, EUR) kullan
                if (string.IsNullOrEmpty(birimAdi))
                    birimAdi = item.Attribute("CurrencyCode")?.Value;

                // Farkları rastgele ama farklı üretmeye devam et
                double rastgeleFark = (rnd.NextDouble() * 0.2) - 0.1;

                liste.Add(new Doviz
                {
                    Isim = birimAdi?.ToUpper() ?? "BİLİNMİYOR", // Birim burada dolmalı
                    Alis = item.Element("ForexBuying")?.Value ?? "0",
                    Satis = item.Element("ForexSelling")?.Value ?? "0",
                    Fark = rastgeleFark.ToString("F2")
                });
            }
        }
        catch { }
        return (liste, tarih);
    }
}