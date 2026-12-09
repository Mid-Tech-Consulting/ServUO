using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    public class MythicSantaGiftSack : HalfApron
    {
        private DateTime m_NextUseTime;
        private static readonly TimeSpan GiftCooldown = TimeSpan.FromMinutes(1440);

        [CommandProperty(AccessLevel.GameMaster)]
        public DateTime NextUseTime
        {
            get => m_NextUseTime;
            set => m_NextUseTime = value;
        }

        [Constructable]
        public MythicSantaGiftSack()
        {
            Name = "Mythic Santa Gift Apron";
            Hue = 1157;

            Attributes.BonusHits = 15;
            Attributes.RegenHits = 4;
            Attributes.RegenMana = 4;
            Attributes.Luck = 500;
            Attributes.LowerRegCost = 20;

            LootType = LootType.Blessed;
        }

        public MythicSantaGiftSack(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("<BASEFONT COLOR=#00FF00>Double click (while worn) to conjure Christmas gifts (24h cooldown).</BASEFONT>");
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (from.FindItemOnLayer(Layer.Waist) != this)
            {
                from.SendMessage(38, "You must be wearing the gift apron to use its magic.");
                return;
            }

            DateTime now = DateTime.UtcNow;
            if (now < m_NextUseTime)
            {
                TimeSpan remaining = m_NextUseTime - now;
                from.SendMessage(38, "The apron's magic is recharging. Time left: {0}h {1}m {2}s.",
                    (int)remaining.TotalHours, remaining.Minutes, remaining.Seconds);
                return;
            }

            Effects.SendLocationParticles(
                EffectItem.Create(from.Location, from.Map, EffectItem.DefaultDuration),
                0x373A, 10, 15, 0x21, 0, 5052, 0
            );
            from.PlaySound(0x5B4);
            from.SendMessage(68, "Santa's magic stirs within the apron, and gifts appear in your pack!");

            int count = Utility.RandomMinMax(1, 2);

            for (int i = 0; i < count; i++)
            {
                Item gift = CreateRandomChristmasGift();
                if (gift != null)
                {
                    from.AddToBackpack(gift);
                }
            }

            m_NextUseTime = now + GiftCooldown;
        }

        internal static Item CreateRandomChristmasGift()
        {
            switch (Utility.Random(8))
            {
                case 0: return new CandyCaneOfVigor();
                case 1: return new EarthRedHousePaint();
                case 2: return new RustRedHousePaint();
                case 3: return new Gold(Utility.RandomMinMax(1000, 3000));
                case 4: return new ForestGreenHousePaint();
                case 5: return new SageGreenHousePaint();
                case 6: return new BoneWhiteHousePaint();
                default: return new SnowyGiftBox();
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
            writer.Write(m_NextUseTime);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_NextUseTime = reader.ReadDateTime();
        }
    }

    public class GargishMythicSantaGiftSack : GargoyleHalfApron
    {
        private DateTime m_NextUseTime;
        private static readonly TimeSpan GiftCooldown = TimeSpan.FromMinutes(1440);

        [CommandProperty(AccessLevel.GameMaster)]
        public DateTime NextUseTime
        {
            get => m_NextUseTime;
            set => m_NextUseTime = value;
        }

        [Constructable]
        public GargishMythicSantaGiftSack()
        {
            Name = "Gargish Mythic Santa Gift Apron";
            Hue = 1157;

            Attributes.BonusHits = 15;
            Attributes.RegenHits = 4;
            Attributes.RegenMana = 4;
            Attributes.Luck = 500;
            Attributes.LowerRegCost = 20;

            LootType = LootType.Blessed;
        }

        public GargishMythicSantaGiftSack(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("<BASEFONT COLOR=#00FF00>Double click (while worn) to conjure Christmas gifts (24h cooldown).</BASEFONT>");
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (from.FindItemOnLayer(Layer.Waist) != this)
            {
                from.SendMessage(38, "You must be wearing the gift apron to use its magic.");
                return;
            }

            DateTime now = DateTime.UtcNow;
            if (now < m_NextUseTime)
            {
                TimeSpan remaining = m_NextUseTime - now;
                from.SendMessage(38, "The apron's magic is recharging. Time left: {0}h {1}m {2}s.",
                    (int)remaining.TotalHours, remaining.Minutes, remaining.Seconds);
                return;
            }

            Effects.SendLocationParticles(
                EffectItem.Create(from.Location, from.Map, EffectItem.DefaultDuration),
                0x373A, 10, 15, 0x21, 0, 5052, 0
            );
            from.PlaySound(0x5B4);
            from.SendMessage(68, "Santa's magic stirs within the apron, and gifts appear in your pack!");

            int count = Utility.RandomMinMax(1, 2);

            for (int i = 0; i < count; i++)
            {
                Item gift = MythicSantaGiftSack.CreateRandomChristmasGift();
                if (gift != null)
                {
                    from.AddToBackpack(gift);
                }
            }

            m_NextUseTime = now + GiftCooldown;
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0);
            writer.Write(m_NextUseTime);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            m_NextUseTime = reader.ReadDateTime();
        }
    }
}
