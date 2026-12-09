using System;
using Server;
using Server.Items;
using Server.Multis;
using Server.Mobiles;
using Server.Targeting;
using Server.Network;
using Server.Regions;

namespace Server.Items
{
    /// <summary>
    /// Base class for all house paint bottles.
    /// The concrete child classes just set Name + Hue.
    /// </summary>
    public abstract class BaseHousePaintBottle : Item
    {
        [Constructable]
        public BaseHousePaintBottle()
            : base(0xE26) // bottle graphic
        {
            Weight    = 1.0;
            LootType  = LootType.Blessed;
            Stackable = false;
        }

        public BaseHousePaintBottle(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("House wall paint");
            list.Add("Double-click to paint all walls of your house.");
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                return;
            }

            if (from.Map == null || from.Map == Map.Internal)
                return;

            // Find the house the player is currently standing in
            BaseHouse house = BaseHouse.FindHouseAt(from);

            if (house == null)
            {
                from.SendMessage(38, "You must be standing inside your house to use this paint.");
                return;
            }

            // Ownership check
            if (!house.IsOwner(from) && house.Owner != from)
            {
                from.SendMessage(38, "Only the owner of this house may repaint its walls.");
                return;
            }

            PaintHouseWalls(from, house);
        }

        private void PaintHouseWalls(Mobile from, BaseHouse house)
        {
            if (house == null || house.Deleted || house.Map == null)
                return;

            Region region = house.Region;

            if (region == null)
            {
                from.SendMessage(38, "Unable to determine the house region.");
                return;
            }

            int paintedCount = 0;
            int hue          = this.Hue;

            Rectangle3D[] area = region.Area;

            if (area == null || area.Length == 0)
            {
                from.SendMessage(38, "This house has no defined area to paint.");
                return;
            }

            Map map  = house.Map;
            int baseZ = house.Z;

            foreach (Rectangle3D rect in area)
            {
                for (int x = rect.Start.X; x <= rect.End.X; x++)
                {
                    for (int y = rect.Start.Y; y <= rect.End.Y; y++)
                    {
                        IPooledEnumerable eable = map.GetItemsInRange(new Point3D(x, y, baseZ), 0);

                        foreach (Item item in eable)
                        {
                            if (IsHouseWallOrRoof(item, house))
                            {
                                item.Hue = hue;
                                paintedCount++;
                            }
                        }

                        eable.Free();
                    }
                }
            }

            from.SendMessage(68, "You carefully repaint the walls of your home.");

            if (paintedCount > 0)
            {
                from.FixedParticles(0x373A, 10, 30, 5018, hue, 0, EffectLayer.Waist);
                from.PlaySound(0x5C);
            }
            else
            {
                from.SendMessage(38, "Nothing in this house needed painting.");
            }
        }

        /// <summary>
        /// Returns true if the item looks like a house wall or roof tile,
        /// based on tiledata flags and position inside the house.
        /// </summary>
        private static bool IsHouseWallOrRoof(Item item, BaseHouse house)
        {
            if (item == null || item.Deleted || house == null || house.Deleted)
                return false;

            if (item.Map != house.Map)
                return false;

            int dz = item.Z - house.Z;
            if (dz < -10 || dz > 60)
                return false;

            int itemID = item.ItemID & 0x3FFF;

            if (itemID < 0 || itemID >= TileData.ItemTable.Length)
                return false;

            ItemData data  = TileData.ItemTable[itemID];
            TileFlag flags = data.Flags;

            // Only repaint things that are flagged as walls or roofs
            if ((flags & (TileFlag.Wall | TileFlag.Roof)) == 0)
                return false;

            return true;
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    // -------------------------------------------------------
    // 25 earthy-tone house paint bottles
    // -------------------------------------------------------

    public class EarthRedHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public EarthRedHousePaint()
        {
            Name = "earth-red house paint bottle";
            Hue  = 2117; // earthy red
        }

        public EarthRedHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class EarthBrownHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public EarthBrownHousePaint()
        {
            Name = "earth-brown house paint bottle";
            Hue  = 2406; // medium brown
        }

        public EarthBrownHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class ClayOrangeHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public ClayOrangeHousePaint()
        {
            Name = "clay-orange house paint bottle";
            Hue  = 2208; // clay / orange-brown
        }

        public ClayOrangeHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class TerracottaHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public TerracottaHousePaint()
        {
            Name = "terracotta house paint bottle";
            Hue  = 2213; // terracotta-ish
        }

        public TerracottaHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class RustRedHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public RustRedHousePaint()
        {
            Name = "rust-red house paint bottle";
            Hue  = 2113; // rusty red
        }

        public RustRedHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class MahoganyHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public MahoganyHousePaint()
        {
            Name = "mahogany house paint bottle";
            Hue  = 2328; // dark reddish brown
        }

        public MahoganyHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class ChestnutHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public ChestnutHousePaint()
        {
            Name = "chestnut house paint bottle";
            Hue  = 2418; // warm chestnut
        }

        public ChestnutHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class UmberHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public UmberHousePaint()
        {
            Name = "umber house paint bottle";
            Hue  = 2408; // dark umber
        }

        public UmberHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class SandstoneHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public SandstoneHousePaint()
        {
            Name = "sandstone house paint bottle";
            Hue  = 2301; // sandy / tan
        }

        public SandstoneHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class DesertTanHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public DesertTanHousePaint()
        {
            Name = "desert-tan house paint bottle";
            Hue  = 2303; // pale tan
        }

        public DesertTanHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class PaleWheatHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public PaleWheatHousePaint()
        {
            Name = "pale-wheat house paint bottle";
            Hue  = 2305; // light wheat / beige
        }

        public PaleWheatHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class AutumnGoldHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public AutumnGoldHousePaint()
        {
            Name = "autumn-gold house paint bottle";
            Hue  = 2210; // gold/yellow
        }

        public AutumnGoldHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class AmberHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public AmberHousePaint()
        {
            Name = "amber house paint bottle";
            Hue  = 2212; // amber / warm yellow-orange
        }

        public AmberHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class OliveHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public OliveHousePaint()
        {
            Name = "olive house paint bottle";
            Hue  = 2010; // muted olive green
        }

        public OliveHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class MossGreenHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public MossGreenHousePaint()
        {
            Name = "moss-green house paint bottle";
            Hue  = 1420; // mossy green
        }

        public MossGreenHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class MarshGreenHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public MarshGreenHousePaint()
        {
            Name = "marsh-green house paint bottle";
            Hue  = 1423; // murky green
        }

        public MarshGreenHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class ForestGreenHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public ForestGreenHousePaint()
        {
            Name = "forest-green house paint bottle";
            Hue  = 1419; // dark forest green
        }

        public ForestGreenHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class PineGreenHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public PineGreenHousePaint()
        {
            Name = "pine-green house paint bottle";
            Hue  = 1418; // pine green
        }

        public PineGreenHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class SageGreenHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public SageGreenHousePaint()
        {
            Name = "sage-green house paint bottle";
            Hue  = 1425; // grey-green
        }

        public SageGreenHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class DeepBlueHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public DeepBlueHousePaint()
        {
            Name = "deep-blue house paint bottle";
            Hue  = 1266; // muted dark blue
        }

        public DeepBlueHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class StormBlueHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public StormBlueHousePaint()
        {
            Name = "storm-blue house paint bottle";
            Hue  = 1281; // blue-grey
        }

        public StormBlueHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class TealHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public TealHousePaint()
        {
            Name = "teal house paint bottle";
            Hue  = 1365; // teal / blue-green
        }

        public TealHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class SlateGreyHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public SlateGreyHousePaint()
        {
            Name = "slate-grey house paint bottle";
            Hue  = 1109; // slate grey
        }

        public SlateGreyHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class CharcoalHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public CharcoalHousePaint()
        {
            Name = "charcoal house paint bottle";
            Hue  = 1102; // dark charcoal
        }

        public CharcoalHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class DustyRoseHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public DustyRoseHousePaint()
        {
            Name = "dusty-rose house paint bottle";
            Hue  = 2110; // muted red/rose
        }

        public DustyRoseHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }

    public class BoneWhiteHousePaint : BaseHousePaintBottle
    {
        [Constructable]
        public BoneWhiteHousePaint()
        {
            Name = "bone-white house paint bottle";
            Hue  = 2307; // off-white / bone
        }

        public BoneWhiteHousePaint(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
        }
    }
}
