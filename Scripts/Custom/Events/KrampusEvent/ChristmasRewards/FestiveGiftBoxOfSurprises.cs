using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    #region Festive Gift Box of Surprises

    public class FestiveGiftBoxOfSurprises : Item
    {
        private static readonly TimeSpan UseCooldown = TimeSpan.FromSeconds(10.0);

        private DateTime m_NextUse;
        private int m_Uses = 5;

        [CommandProperty(AccessLevel.GameMaster)]
        public int UsesRemaining
        {
            get => m_Uses;
            set { m_Uses = value; InvalidateProperties(); }
        }

        [Constructable]
        public FestiveGiftBoxOfSurprises() : base(0x232A)
        {
            Name = "Festive Gift Box of Surprises";
            Hue = 2117;
            LootType = LootType.Blessed;
            Weight = 2.0;

            m_NextUse = DateTime.UtcNow;
        }

        public FestiveGiftBoxOfSurprises(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (!IsChildOf(from.Backpack))
            {
                from.SendMessage(38, "You must have the gift box in your backpack to open it.");
                return;
            }

            if (m_Uses <= 0)
            {
                from.SendMessage(38, "This festive gift box is empty.");
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (now < m_NextUse)
            {
                TimeSpan wait = m_NextUse - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "You should wait {0} more second{1} before opening another surprise.",
                    (int)wait.TotalSeconds,
                    (int)wait.TotalSeconds == 1 ? "" : "s");
                return;
            }

            m_NextUse = now + UseCooldown;

            Item reward = CreateRandomReward();

            if (reward == null)
            {
                from.SendMessage(38, "You rummage in the box, but find only crumpled wrapping paper.");
                return;
            }

            if (!from.AddToBackpack(reward))
            {
                reward.MoveToWorld(from.Location, from.Map);
                from.SendMessage(68, "You drop your surprise at your feet!");
            }
            else
            {
                from.SendMessage(68, "You pull {0} from the festive box!", reward.Name ?? "a surprise");
            }

            from.FixedParticles(0x375A, 10, 20, 5029, 2117, 0, EffectLayer.Waist);
            from.PlaySound(0x2E6);

            m_Uses--;

            if (m_Uses <= 0)
            {
                from.SendMessage(38, "The gift box crumples after the last present is taken.");
                Delete();
            }
            else
            {
                InvalidateProperties();
            }
        }

        private Item CreateRandomReward()
        {
            switch (Utility.Random(3))
            {
                case 0:
                    return new FestiveCandyBundle(Utility.RandomMinMax(3, 7));
                case 1:
                    return new MiniHolidayTreeDeco();
                case 2:
                    return new ToyTrainSetDeco();
            }

            return null;
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Contains random Christmas surprises.");
            list.Add("Uses remaining: {0}", m_Uses);
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);

            writer.Write(0); // version
            writer.Write(m_NextUse);
            writer.Write(m_Uses);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);

            int version = reader.ReadInt();
            m_NextUse = reader.ReadDateTime();
            m_Uses = reader.ReadInt();
        }
    }

    #endregion

    #region Gift Box Reward Items

    public class FestiveCandyBundle : Item
    {
        [Constructable]
        public FestiveCandyBundle() : this(1)
        {
        }

        [Constructable]
        public FestiveCandyBundle(int amount) : base(0x2BDD)
        {
            Name = "Festive Candy Bundle";
            Hue = 2117;
            Stackable = true;
            Amount = amount;
            LootType = LootType.Blessed;
            Weight = 0.1;
        }

        public FestiveCandyBundle(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A bundle of sweet holiday treats.");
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

    public class MiniHolidayTreeDeco : Item
    {
        [Constructable]
        public MiniHolidayTreeDeco() : base(0x0CEB)
        {
            Name = "Mini Holiday Tree";
            Hue = 1167;
            LootType = LootType.Blessed;
            Weight = 5.0;
        }

        public MiniHolidayTreeDeco(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A tiny tree decorated for the holidays.");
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

    public class ToyTrainSetDeco : Item
    {
        [Constructable]
        public ToyTrainSetDeco() : base(0x1A7F)
        {
            Name = "Toy Train Set";
            Hue = 2117;
            LootType = LootType.Blessed;
            Weight = 3.0;
        }

        public ToyTrainSetDeco(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A small toy train that delights children of all ages.");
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

    #region Sleigh Rider's Spurs

    public class SleighRidersSpurs : BaseShoes
    {
        private static readonly TimeSpan UseCooldown = TimeSpan.FromSeconds(20.0);
        private static readonly TimeSpan SpeedDuration = TimeSpan.FromSeconds(3.0);
        private const int DexBoostAmount = 50;

        private DateTime m_NextUse;

        [CommandProperty(AccessLevel.GameMaster)]
        public DateTime NextUse
        {
            get => m_NextUse;
            set => m_NextUse = value;
        }

        [Constructable]
        public SleighRidersSpurs() : base(0x170B)
        {
            Name = "Sleigh Rider's Spurs";
            Hue = 2117;
            LootType = LootType.Blessed;
            Weight = 1.0;

            m_NextUse = DateTime.UtcNow;
        }

        public SleighRidersSpurs(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (Parent != from)
            {
                from.SendMessage(38, "You must be wearing the spurs to kick up the pace.");
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (now < m_NextUse)
            {
                TimeSpan wait = m_NextUse - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "Your spurs need a moment to cool ({0} seconds left).", (int)wait.TotalSeconds);
                return;
            }

            m_NextUse = now + UseCooldown;

            if (from.GetStatMod("SleighRidersSpursDexBoost") != null)
                from.RemoveStatMod("SleighRidersSpursDexBoost");

            from.AddStatMod(
                new StatMod(
                    StatType.Dex,
                    "SleighRidersSpursDexBoost",
                    DexBoostAmount,
                    SpeedDuration
                )
            );

            from.SendMessage(68, "You spur onward with a burst of speed!");
            from.FixedParticles(0x37B9, 10, 20, 5044, 2117, 0, EffectLayer.Waist);
            from.PlaySound(0x1F2);
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Grants a 3-second burst of speed on activation.");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);

            writer.Write(0); // version
            writer.Write(m_NextUse);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);

            int version = reader.ReadInt();
            m_NextUse = reader.ReadDateTime();
        }
    }

    #endregion
}
