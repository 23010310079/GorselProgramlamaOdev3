namespace GorselProgramlamaOdev3.Models;

public class Doviz
{
    public string Isim { get; set; } = string.Empty;   // XML'deki 'Isim' etiketi için
    public string Alis { get; set; } = string.Empty;   // XML'deki 'ForexBuying' için
    public string Satis { get; set; } = string.Empty;  // XML'deki 'ForexSelling' için
    public string Fark { get; set; } = "0.00";         // TCMB anlık fark sunmaz, manuel hesaplanır
}