using System.Text.Json;

namespace CafeFlow.WebUI.Helpers
{
    // ISession'a iki yeni metot ekler (extension method = uzantı metodu).
    // Böylece kodda HttpContext.Session.SetObject("Cart", liste) diyebiliriz.
    public static class SessionExtensions
    {
        // Nesneyi JSON metnine çevirip oturuma yazar.
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Oturumdan JSON metnini okuyup nesneye geri çevirir.
        // Kayıt yoksa null döner.
        public static T? GetObject<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }
    }
}