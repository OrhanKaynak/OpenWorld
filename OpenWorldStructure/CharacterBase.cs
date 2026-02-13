using System;
using System.Collections.Generic;
using System.Text;

namespace OpenWorldStructure
{
    public abstract class CharacterBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public CharacterClass ClassType { get; set; }

        public List<ILootable> Inventory { get; private set; }
        public CharacterBase(string name, CharacterClass clasType)
        {
            Name = name;
            ClassType = clasType;
            Level = 1;
            Inventory = new List<ILootable>();
        }

        public abstract void Attack();

        public void  LootItem(ILootable item)
        {
            Console.WriteLine($"{Name}, {item.Name} adlı eşyayı buldu!");
            Inventory.Add(item);
        }
    }
}
