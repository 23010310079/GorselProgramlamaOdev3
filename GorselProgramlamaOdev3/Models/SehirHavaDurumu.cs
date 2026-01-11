namespace GorselProgramlamaOdev3.Models;

public class SehirHavaDurumu
{
    public string sehirAdi { get; set; } = string.Empty;
    public string bugunUrl => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-50.aspx?m={sehirAdi?.ToUpper()}&baslik=G";
    public string besgunUrl => $"https://www.mgm.gov.tr/sunum/tahmin-klasik-110.aspx?m={sehirAdi?.ToUpper()}&baslik=G";
}