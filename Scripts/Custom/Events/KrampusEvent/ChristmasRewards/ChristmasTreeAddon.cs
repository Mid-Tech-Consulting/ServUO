using System;
using Server;
using Server.Items;

namespace Server.Items
{
    // ==========================================
    //  CHRISTMAS TREE ADDON (USES ITEMID 3286)
    // ==========================================
    public class ChristmasTreeAddon : BaseAddon
    {
        public override BaseAddonDeed Deed
        {
            get { return new ChristmasTreeAddonDeed(); }
        }

        [Constructable]
        public ChristmasTreeAddon()
        {
            // ------------------------------------------
            // CORE TREE – ItemID 3286 (Christmas tree art)
            // ------------------------------------------
            AddComponent(new AddonComponent(3286), 0, 0, 0);

            // ------------------------------------------
            // GEM "LIGHTS" ON THE TREE (DIFFERENT COLORS)
            // Using small gem art with different hues
            // ------------------------------------------
            AddGemLight(0, 0, 10, 2117); // deep red
            AddGemLight(0, 0, 15, 1167); // green
            AddGemLight(0, 0, 20, 1153); // white/icy
            AddGemLight(0, 0, 25, 1281); // blue-ish
            AddGemLight(0, 0, 30, 1173); // gold/yellow

            // A few slightly offset lights to make it feel wrapped
            AddGemLight(1, 0, 14, 2117);
            AddGemLight(-1, 0, 18, 1167);
            AddGemLight(0, 1, 22, 1153);
            AddGemLight(0, -1, 26, 1281);

            // ------------------------------------------
            // PRESENTS / GIFT BOXES AT THE BASE
            // ------------------------------------------
            AddPresent(0x232A, -1, 1, 0, 2117, "a red wrapped present");      // red
            AddPresent(0x232B,  1, 1, 0, 1167, "a green wrapped present");    // green
            AddPresent(0x232C, -1,-1, 0, 1153, "a winter gift box");          // white/icy
            AddPresent(0x232A,  1,-1, 0, 1281, "a blue wrapped present");     // blue
        }

        private void AddGemLight(int x, int y, int z, int hue)
        {
            // 0x1F13 = small gem style art (works nicely as a light)
            var gem = new AddonComponent(0x1F13)
            {
                Hue = hue,
                Name = "a sparkling tree light"
            };

            AddComponent(gem, x, y, z);
        }

        private void AddPresent(int itemID, int x, int y, int z, int hue, string name)
        {
            var box = new AddonComponent(itemID)
            {
                Hue = hue,
                Name = name
            };

            AddComponent(box, x, y, z);
        }

        public ChristmasTreeAddon(Serial serial) : base(serial)
        {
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

    // ==========================================
    //  DEED FOR CHRISTMAS TREE ADDON
    // ==========================================
    public class ChristmasTreeAddonDeed : BaseAddonDeed
    {
        public override BaseAddon Addon
        {
            get { return new ChristmasTreeAddon(); }
        }

        [Constructable]
        public ChristmasTreeAddonDeed()
        {
            Name = "a Christmas tree deed";
            Hue = 2128; // festive green
        }

        public ChristmasTreeAddonDeed(Serial serial) : base(serial)
        {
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
}
