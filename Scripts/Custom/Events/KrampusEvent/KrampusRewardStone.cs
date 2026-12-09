using System;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;
using Server.Targeting;

namespace Server.Custom.Events.KrampusEvent
{
    public class KrampusRewardStone : Item
    {
        [Constructable]
        public KrampusRewardStone() : base(0xEDC)
        {
            Movable = true; // Movable so GM can carry and place it
            Hue = 1153;     // Winter Frost Blue
            Name = "December Krampus Rewards";
        }

        public KrampusRewardStone(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F><b>December Krampus Rewards</b></BASEFONT>");
            list.Add("<BASEFONT COLOR=#C0C0C0>Turn in Festive Mistletoe for Fey Armory & Holiday Rewards</BASEFONT>");
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (IsChildOf(from.Backpack))
            {
                if (from.AccessLevel >= AccessLevel.Counselor)
                {
                    from.SendMessage(0x35, "Target the location on the ground where you want to place the December Krampus Reward Stone:");
                    from.Target = new PlaceStoneTarget(this);
                    return;
                }
            }

            if (!from.InRange(GetWorldLocation(), 3))
            {
                from.SendLocalizedMessage(500446); // That is too far away.
                return;
            }

            from.CloseGump(typeof(KrampusRewardGump));
            from.SendGump(new KrampusRewardGump(from));
        }

        private class PlaceStoneTarget : Target
        {
            private readonly KrampusRewardStone m_Stone;

            public PlaceStoneTarget(KrampusRewardStone stone) : base(12, true, TargetFlags.None)
            {
                m_Stone = stone;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (m_Stone == null || m_Stone.Deleted)
                    return;

                IPoint3D p = targeted as IPoint3D;
                if (p != null)
                {
                    Point3D loc = new Point3D(p);
                    m_Stone.MoveToWorld(loc, from.Map);
                    m_Stone.Movable = false;
                    from.SendMessage(0x35, "The December Krampus Reward Stone has been placed and locked down.");
                    Effects.SendLocationParticles(EffectItem.Create(loc, from.Map, EffectItem.DefaultDuration), 0x376A, 9, 32, 1153, 0, 5030, 0);
                    from.PlaySound(0x214);
                }
            }
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
