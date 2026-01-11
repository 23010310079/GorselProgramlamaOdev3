using Firebase.Database;
using Firebase.Database.Query;
using GorselProgramlamaOdev3.Models;

namespace GorselProgramlamaOdev3.Services;

public static class FirebaseServis
{
    // URL'nin sonuna mutlaka "/" koymalısın
    private static FirebaseClient _dbClient = new FirebaseClient("https://gorselprogramlamaodev3-e4a73-default-rtdb.firebaseio.com/");

    // 1. Verileri Listeleme Metodu (YapilacaklarPage için gerekli)
    public static async Task<List<Gorev>> GetAllAsync()
    {
        try
        {
            var veriSeti = await _dbClient.Child("Yapilacaklar").OnceAsync<Gorev>();
            return veriSeti.Select(x => new Gorev
            {
                Id = x.Key,
                Baslik = x.Object.Baslik,
                Detay = x.Object.Detay,
                IsDone = x.Object.IsDone,
                Tarih = x.Object.Tarih
            }).ToList();
        }
        catch { return new List<Gorev>(); }
    }

    // 2. Veri Silme Metodu
    public static async Task DeleteAsync(string id) =>
        await _dbClient.Child("Yapilacaklar").Child(id).DeleteAsync();

    // 3. Veri Kaydetme/Güncelleme Metodu
    public static async Task UpdateAsync(Gorev gorev)
    {
        // Eğer ID boşsa yeni kayıt (Post), doluysa üzerine yaz (Put)
        if (string.IsNullOrEmpty(gorev.Id))
        {
            await _dbClient.Child("Yapilacaklar").PostAsync(gorev);
        }
        else
        {
            await _dbClient.Child("Yapilacaklar").Child(gorev.Id).PutAsync(gorev);
        }
    }
}