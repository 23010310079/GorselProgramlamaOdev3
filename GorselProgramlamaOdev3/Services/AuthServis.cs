using Firebase.Auth;
using Firebase.Auth.Providers;
using System.Threading.Tasks;

namespace GorselProgramlamaOdev3.Services;

public static class AuthServis
{
    private static readonly string WebApiKey = "AIzaSyCBxIHqUdD2sgBS0Yy3Dgbs3Li6kw49ttQ";

    private static readonly FirebaseAuthConfig config = new FirebaseAuthConfig
    {
        ApiKey = WebApiKey,
        AuthDomain = "gorselprogramlamaodev3-e4a73.firebaseapp.com",
        Providers = new FirebaseAuthProvider[]
        {
                 new EmailProvider()
        }
    };

    // CS1739 hatasını çözmek için 'clientConfig:' takısını kaldırıyoruz
    private static readonly FirebaseAuthClient client = new FirebaseAuthClient(config);

    public static async Task<UserCredential> GirisYap(string email, string sifre)
    {
        return await client.SignInWithEmailAndPasswordAsync(email, sifre);
    }

    public static async Task<UserCredential> KayitOl(string email, string sifre)
    {
        return await client.CreateUserWithEmailAndPasswordAsync(email, sifre);
    }
}