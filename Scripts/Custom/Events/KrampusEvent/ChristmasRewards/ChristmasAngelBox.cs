using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    #region Christmas Angel Box (random hued reward)

    public class ChristmasAngelBox : Item
    {
        private static readonly int[] UltraRareHues = new int[]
        {
            1914,
            2117,
            1975,
            1969
        };

        private static readonly int[] RareHues = new int[]
        {
            1915,
            1916,
            1917
        };

        private static readonly int[] UncommonHues = new int[]
        {
            1153,
            1157,
            1167,
            1281,
            2001
        };

        private static readonly int[] CommonHues = new int[]
        {
            2002,
            2003,
            2004,
            33,
            37
        };

        [Constructable]
        public ChristmasAngelBox() : base(0x46A7)
        {
            Name = "Christmas Angel Box";
            Hue = 0x47E;
            LootType = LootType.Regular;
            Weight = 1.0;
        }

        public ChristmasAngelBox(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (!IsChildOf(from.Backpack))
            {
                from.SendMessage(38, "The Christmas Angel Box must be in your backpack to open it.");
                return;
            }

            int roll = Utility.Random(1000);
            int chosenHue;

            if (roll < 5)
            {
                chosenHue = UltraRareHues[Utility.Random(UltraRareHues.Length)];
            }
            else if (roll < 50)
            {
                chosenHue = RareHues[Utility.Random(RareHues.Length)];
            }
            else if (roll < 250)
            {
                chosenHue = UncommonHues[Utility.Random(UncommonHues.Length)];
            }
            else
            {
                chosenHue = CommonHues[Utility.Random(CommonHues.Length)];
            }

            AngelGiftBox reward = new AngelGiftBox();
            reward.Hue = chosenHue;

            if (from.Backpack != null)
                from.Backpack.DropItem(reward);
            else
                reward.MoveToWorld(from.Location, from.Map);

            from.SendMessage(68, "The Christmas Angel Box dissolves into motes of light, leaving an Angel Gift Box behind.");
            from.PlaySound(0x5C3);

            Delete();
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Opens into a randomly hued Angel Gift Box.");
            list.Add("Ultra rare, rare, uncommon and common hues.");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    #endregion

    #region Angel Gift Box (reward container)

    public class AngelGiftBox : Bag
    {
        [Constructable]
        public AngelGiftBox() : base(0x46A7)
        {
            Name = "Angel Gift Box";
            LootType = LootType.Regular;
            Weight = 1.0;
        }

        public AngelGiftBox(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A rare Angel Gift Box.");
            list.Add("A special container from the Christmas event.");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }

    #endregion
}
