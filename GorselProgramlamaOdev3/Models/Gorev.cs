namespace GorselProgramlamaOdev3.Models;
public class Gorev
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Baslik { get; set; } = string.Empty;
    public string Detay { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
}