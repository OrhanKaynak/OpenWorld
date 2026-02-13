using System;
using System.Collections.Generic;
using System.Text;

namespace OpenWorldStructure
{
    public interface ILootable
    {
        public string Name { get; set; }
        ItemRarirty Rarirty { get; set; }
        int Value { get; set; }

        string GetItemInfo();
    }
}
