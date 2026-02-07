using SILED.API.Enums;
using InventorySystem.Items.Armor;
using SILED.API.Extensions;

namespace SILED.API.Structs
{
    public struct ArmorAmmoLimit
    {
        public AmmoType AmmoType;

        public ushort Limit;

        public ArmorAmmoLimit(AmmoType ammoType, ushort limit)
        {
            AmmoType = ammoType;
            Limit = limit;
        }

        public static implicit operator ArmorAmmoLimit(BodyArmor.ArmorAmmoLimit armorAmmoLimit) => new ArmorAmmoLimit(armorAmmoLimit.AmmoType.GetAmmoType(), armorAmmoLimit.Limit);

        public static explicit operator BodyArmor.ArmorAmmoLimit(ArmorAmmoLimit armorAmmoLimit) =>
            new () { AmmoType = armorAmmoLimit.AmmoType.GetItemType(), Limit = armorAmmoLimit.Limit };
    }
}