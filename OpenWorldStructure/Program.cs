namespace OpenWorldStructure
{
    public enum ItemRarirty
    {
        Common,
        Rare,
        Legendary,
        Artifact
    }

    public enum CharacterClass
    {
        Warrior,
        Mage,
        Rogue
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Açık DÜnya Simülasyonu Başladı ---\n");
            Player hero = new Player("Gandalf", CharacterClass.Mage);
            int realId = DatabaseManager.SaveCharacter(hero);

            if (realId > 0 )
            {
                hero.Id = realId;
            }
            else
            {
                Console.WriteLine("Karakter kaydedilemedi, program durduruluyor.");
                return;
            }

            hero.Attack();
            GameItem sword = new GameItem("Ejderha Kılıcı", ItemRarirty.Legendary, 150);
            GameItem potion = new GameItem("Can İksiri", ItemRarirty.Common, 50);
            GameItem shield = new GameItem("Ahşap Kalkan", ItemRarirty.Common, 100);

            hero.LootItem(sword);
            hero.LootItem(potion);
            hero.LootItem(shield);

            Console.WriteLine("\n--- Envanter Yönetimi (Collecction Metotları) ---");
            Console.WriteLine("Çantadaki Eşyalar:");
            hero.Inventory.ForEach(item => Console.WriteLine(item.GetItemInfo()));

            var valuableItems = hero.Inventory.Where(x => x.Rarirty != ItemRarirty.Common).ToList();
            Console.WriteLine($"\nDeğerli Eşya Sayısı: {valuableItems.Count}");
            Console.WriteLine("\n--- Veritabanına Kayıt İşlemi ---");

            foreach( var item in valuableItems)
            {
                DatabaseManager.SaveLoot(hero.Id, item);
            }
            Console.ReadLine();
        }
    }
    public class GameItem : ILootable
    {
        public string Name { get; set; }
        public ItemRarirty Rarirty { get; set; }
        public int Value { get; set; }

        public GameItem(string name, ItemRarirty rarity, int value)
        {
            Name = name;
            Rarirty = rarity;
            Value = value;
        }

        public string GetItemInfo()
        {
            return $"[{Rarirty}] {Name} - Değer: {Value} Altın";
        }
    }

    public class Player : CharacterBase
    {
        public Player(string name, CharacterClass classType) : base(name, classType) 
        { 
        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} ({ClassType}) silahını savurdu!");
        }
    }
}
