using OpenWorldStructure;
using System.Data.SqlClient;

public static class DatabaseManager
{
    // Bağlantı cümleni kendi SQL serverına göre düzenle
    private static string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=OpenWorldRPG;Trusted_Connection=True;";

    public static void SaveLoot(int charId, ILootable item)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            try
            {
                conn.Open();
                string query = "INSERT INTO InventoryItems (CharacterId, ItemName, Rarity, Value) VALUES (@cId, @name, @rarity, @val)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@cId", charId);
                    cmd.Parameters.AddWithValue("@name", item.Name);
                    cmd.Parameters.AddWithValue("@rarity", (int)item.Rarirty); // Enum'ı int olarak kaydediyoruz
                    cmd.Parameters.AddWithValue("@val", item.Value);

                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"[DB LOG]: {item.Name} veritabanına kaydedildi.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
        }
    }
    // DatabaseManager sınıfının içine ekle:

    public static int SaveCharacter(CharacterBase character)
    {
        int newId = 0;

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            try
            {
                conn.Open();
                // 1. Karakteri ekle
                // 2. "SELECT SCOPE_IDENTITY();" komutu ile son eklenen ID'yi geri iste
                string query = "INSERT INTO Characters (Name, Level, ClassType) VALUES (@name, @lvl, @type); SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", character.Name);
                    cmd.Parameters.AddWithValue("@lvl", character.Level);
                    cmd.Parameters.AddWithValue("@type", character.ClassType.ToString()); // Enum'ı yazı olarak (Mage) kaydedelim

                    // ExecuteScalar: Tek bir hücrelik veri (burada ID) döneceği zaman kullanılır.
                    object result = cmd.ExecuteScalar();

                    // Gelen sonucu int'e çevir
                    newId = Convert.ToInt32(result);

                    Console.WriteLine($"[DB LOG]: {character.Name} oluşturuldu. Yeni ID: {newId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Karakter kaydederken hata: " + ex.Message);
            }
        }
        return newId;
    }
}