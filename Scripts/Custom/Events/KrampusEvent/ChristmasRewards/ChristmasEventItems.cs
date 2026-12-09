using System;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    /// <summary>
    /// Shared colored "Event Item" label for Christmas reward items.
    /// </summary>
    public static class ChristmasEventLabels
    {
        public const string EventItemColored =
            "<BASEFONT COLOR=#FF0000>E</BASEFONT>" +
            "<BASEFONT COLOR=#00FF00>v</BASEFONT>" +
            "<BASEFONT COLOR=#FF0000>e</BASEFONT>" +
            "<BASEFONT COLOR=#00FF00>n</BASEFONT>" +
            "<BASEFONT COLOR=#FF0000>t</BASEFONT>" +
            " " +
            "<BASEFONT COLOR=#00FF00>I</BASEFONT>" +
            "<BASEFONT COLOR=#FF0000>t</BASEFONT>" +
            "<BASEFONT COLOR=#00FF00>e</BASEFONT>" +
            "<BASEFONT COLOR=#FF0000>m</BASEFONT>";
    }

    #region Candy Cane of Vigor

    public class CandyCaneOfVigor : Item
    {
        private static readonly TimeSpan UseCooldown = TimeSpan.FromSeconds(30.0);

        private DateTime m_NextUse;
        private int m_Charges = 10;

        [CommandProperty(AccessLevel.GameMaster)]
        public int Charges
        {
            get => m_Charges;
            set { m_Charges = value; InvalidateProperties(); }
        }

        [Constructable]
        public CandyCaneOfVigor() : base(0x2BDD)
        {
            Name = "Candy Cane of Vigor";
            Hue = 2117; // Festive red
            Stackable = false;
            LootType = LootType.Blessed;
            Weight = 1.0;
            m_NextUse = DateTime.UtcNow;
        }

        public CandyCaneOfVigor(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendMessage(38, "The candy cane must be in your backpack to nibble on it.");
                return;
            }

            if (m_Charges <= 0)
            {
                from.SendMessage(38, "This candy cane has been eaten down to the stick.");
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (now < m_NextUse)
            {
                TimeSpan wait = m_NextUse - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "You feel too sugared up already ({0} seconds left).", (int)wait.TotalSeconds);
                return;
            }

            m_NextUse = now + UseCooldown;
            m_Charges--;

            int heal = Utility.RandomMinMax(10, 20);
            int stam = Utility.RandomMinMax(15, 25);

            from.Hits = Math.Min(from.HitsMax, from.Hits + heal);
            from.Stam = Math.Min(from.StamMax, from.Stam + stam);

            if (from.Poison != null && from.Poison.Level <= 2)
                from.CurePoison(from);

            from.SendMessage(68, "You crunch the festive candy cane and feel a burst of energy!");
            from.FixedParticles(0x375A, 10, 15, 5029, 2117, 0, EffectLayer.Waist);
            from.PlaySound(0x3A);

            InvalidateProperties();
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Uses remaining: {0}", m_Charges);
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);

            writer.Write(0); // version
            writer.Write(m_NextUse);
            writer.Write(m_Charges);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);

            int version = reader.ReadInt();
            m_NextUse = reader.ReadDateTime();
            m_Charges = reader.ReadInt();
        }
    }

    #endregion

    #region Evergreen Wreath Decoration

    public class EvergreenWreathDecoration : Item
    {
        private static readonly TimeSpan UseCooldown = TimeSpan.FromSeconds(10.0);
        private DateTime m_NextUse;

        [Constructable]
        public EvergreenWreathDecoration() : base(0x1508)
        {
            Name = "Evergreen Wreath";
            Hue = 1167;
            LootType = LootType.Blessed;
            Weight = 1.0;

            m_NextUse = DateTime.UtcNow;
        }

        public EvergreenWreathDecoration(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!from.InRange(GetWorldLocation(), 2))
            {
                from.SendMessage(38, "You are too far away to admire the wreath.");
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (now < m_NextUse)
            {
                TimeSpan wait = m_NextUse - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "The lights are still twinkling ({0} seconds left).", (int)wait.TotalSeconds);
                return;
            }

            m_NextUse = now + UseCooldown;

            Map map = Map;
            if (map == null || map == Map.Internal)
                return;

            for (int i = 0; i < 6; i++)
            {
                int dx = Utility.RandomMinMax(-1, 1);
                int dy = Utility.RandomMinMax(-1, 1);

                Point3D loc = new Point3D(X + dx, Y + dy, Z);

                Effects.SendLocationParticles(
                    EffectItem.Create(loc, map, EffectItem.DefaultDuration),
                    0x373A,
                    10,
                    20,
                    Utility.RandomBool() ? 2117 : 1167,
                    0,
                    5052,
                    0
                );
            }

            Effects.PlaySound(GetWorldLocation(), Map, 0x5C3);
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A festive wreath strung with twinkling lights.");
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

    #region Snowy Holiday Snowglobe

    public class SnowyHolidaySnowglobe : Item
    {
        private static readonly TimeSpan UseCooldown = TimeSpan.FromSeconds(10.0);
        private DateTime m_NextUse;

        [Constructable]
        public SnowyHolidaySnowglobe() : base(0xE2F)
        {
            Name = "Snowy Holiday Snowglobe";
            Hue = 1150;
            LootType = LootType.Blessed;
            Weight = 1.0;

            m_NextUse = DateTime.UtcNow;
        }

        public SnowyHolidaySnowglobe(Serial serial) : base(serial)
        {
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (!IsChildOf(from.Backpack) && RootParent != from)
            {
                from.SendMessage(38, "You must be holding the snowglobe to shake it.");
                return;
            }

            DateTime now = DateTime.UtcNow;

            if (now < m_NextUse)
            {
                TimeSpan wait = m_NextUse - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "The snow is still settling ({0} seconds left).", (int)wait.TotalSeconds);
                return;
            }

            m_NextUse = now + UseCooldown;

            from.PublicOverheadMessage(MessageType.Emote, 0x3B2, false, "*shakes the snowglobe, and snow flurries swirl around*");

            Map map = from.Map;
            if (map == null || map == Map.Internal)
                return;

            for (int i = 0; i < 8; i++)
            {
                int dx = Utility.RandomMinMax(-2, 2);
                int dy = Utility.RandomMinMax(-2, 2);

                Point3D loc = new Point3D(from.X + dx, from.Y + dy, from.Z);

                Effects.SendLocationParticles(
                    EffectItem.Create(loc, map, EffectItem.DefaultDuration),
                    0x3735,
                    10,
                    20,
                    1150,
                    0,
                    5052,
                    0
                );
            }

            from.PlaySound(0x10B);
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A festive snowglobe that conjures flurries when shaken.");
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

    #region Holiday Spirit Statue

    public class HolidaySpiritStatue : Item
    {
        private static readonly TimeSpan EffectCooldown = TimeSpan.FromSeconds(15.0);
        private DateTime m_NextEffect;

        public override bool HandlesOnMovement => true;

        [Constructable]
        public HolidaySpiritStatue() : base(0x1223)
        {
            Name = "Holiday Spirit Statue";
            Hue = 2117;
            LootType = LootType.Blessed;
            Weight = 10.0;

            m_NextEffect = DateTime.UtcNow;
        }

        public HolidaySpiritStatue(Serial serial) : base(serial)
        {
        }

        public override void OnMovement(Mobile m, Point3D oldLocation)
        {
            base.OnMovement(m, oldLocation);

            if (m == null || m.Deleted || m.Map != Map || Map == null || Map == Map.Internal)
                return;

            if (!m.Player || !m.Alive)
                return;

            if (Movable || !IsLockedDown)
                return;

            Point3D statueLoc = GetWorldLocation();

            if (!m.InRange(statueLoc, 4) || Utility.InRange(oldLocation, statueLoc, 4))
                return;

            DateTime now = DateTime.UtcNow;

            if (now < m_NextEffect)
                return;

            m_NextEffect = now + EffectCooldown;

            Map map = Map;

            PublicOverheadMessage(MessageType.Emote, 0x3B2, false, "*radiates a surge of holiday spirit!*");

            for (int i = 0; i < 10; i++)
            {
                int dx = Utility.RandomMinMax(-2, 2);
                int dy = Utility.RandomMinMax(-2, 2);

                Point3D loc = new Point3D(X + dx, Y + dy, Z);

                Effects.SendLocationParticles(
                    EffectItem.Create(loc, map, EffectItem.DefaultDuration),
                    0x36BD,
                    20,
                    20,
                    Utility.RandomList(2117, 1153, 1167, 1281),
                    0,
                    5052,
                    0
                );
            }

            foreach (Mobile mob in GetMobilesInRange(4))
            {
                if (!mob.Alive || mob.Map != Map || !mob.Player)
                    continue;

                int heal = Utility.RandomMinMax(3, 7);
                int stam = Utility.RandomMinMax(5, 10);

                mob.Hits = Math.Min(mob.HitsMax, mob.Hits + heal);
                mob.Stam = Math.Min(mob.StamMax, mob.Stam + stam);

                mob.PublicOverheadMessage(MessageType.Regular, 0x3F, false, "+" + heal.ToString());
            }

            Effects.PlaySound(Location, map, 0x1F2);
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Glows with festive power when visitors pass by.");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);

            writer.Write(0); // version
            writer.Write(m_NextEffect);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);

            int version = reader.ReadInt();
            m_NextEffect = reader.ReadDateTime();
        }
    }

    #endregion
}
