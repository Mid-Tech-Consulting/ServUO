using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Items
{
    #region Christmas Dragon Wand

    public class ChristmasDragonWand : Item
    {
        private static readonly TimeSpan DragonDuration = TimeSpan.FromSeconds(15.0);
        private static readonly TimeSpan DragonCooldown = TimeSpan.FromSeconds(255.0);

        private static readonly Dictionary<Mobile, DateTime> _nextCast =
            new Dictionary<Mobile, DateTime>();

        private static readonly Dictionary<Mobile, List<ResistanceMod>> _activeResists =
            new Dictionary<Mobile, List<ResistanceMod>>();

        [Constructable]
        public ChristmasDragonWand() : base(0xDF2)
        {
            Name = "Christmas Dragon Wand";
            Hue = 2117;
            LootType = LootType.Blessed;
            Weight = 1.0;

            Layer = Layer.OneHanded;
        }

        public ChristmasDragonWand(Serial serial) : base(serial)
        {
        }

        public override bool CanEquip(Mobile m)
        {
            return base.CanEquip(m);
        }

        public override void OnDoubleClick(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            if (from.FindItemOnLayer(Layer.OneHanded) != this)
            {
                from.SendMessage(38, "You must wield the Christmas Dragon Wand to use its magic.");
                return;
            }

            from.CloseGump(typeof(DragonFormGump));
            from.SendGump(new DragonFormGump(this, from));
        }

        public static void TryCastDragonForm(Mobile from, ChristmasDragonWand wand)
        {
            if (from == null || from.Deleted || wand == null || wand.Deleted)
                return;

            if (from.FindItemOnLayer(Layer.OneHanded) != wand)
            {
                from.SendMessage(38, "The wand must be in your hand to cast Dragon Form.");
                return;
            }

            DateTime now = DateTime.UtcNow;
            DateTime next;

            if (_nextCast.TryGetValue(from, out next) && now < next)
            {
                TimeSpan wait = next - now;
                if (wait < TimeSpan.Zero)
                    wait = TimeSpan.Zero;

                from.SendMessage(38, "You must wait {0} more seconds before using this again.", (int)wait.TotalSeconds);
                return;
            }

            if (_activeResists.ContainsKey(from) || from.BodyMod != 0)
            {
                from.SendMessage(38, "You are already transformed.");
                return;
            }

            _nextCast[from] = now + DragonCooldown;
            ApplyDragonForm(from);
        }

        private static void ApplyDragonForm(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            from.PublicOverheadMessage(MessageType.Emote, 0x3B2, false, "*transforms into a dragon!*");

            from.BodyMod = 0x31;
            from.HueMod = 1914;

            var mods = new List<ResistanceMod>
            {
                new ResistanceMod(ResistanceType.Physical, 150),
                new ResistanceMod(ResistanceType.Fire, 150),
                new ResistanceMod(ResistanceType.Cold, 150),
                new ResistanceMod(ResistanceType.Poison, 150),
                new ResistanceMod(ResistanceType.Energy, 150)
            };

            foreach (var r in mods)
                from.AddResistanceMod(r);

            _activeResists[from] = mods;

            from.FixedParticles(0x36BD, 20, 20, 5044, 1914, 0, EffectLayer.Waist);
            from.PlaySound(0x16A);

            Timer.DelayCall(DragonDuration, () => RevertDragonForm(from));
        }

        private static void RevertDragonForm(Mobile from)
        {
            if (from == null || from.Deleted)
                return;

            List<ResistanceMod> mods;
            if (_activeResists.TryGetValue(from, out mods))
            {
                foreach (var r in mods)
                    from.RemoveResistanceMod(r);

                _activeResists.Remove(from);
            }

            from.BodyMod = 0;
            from.HueMod = -1;

            from.PublicOverheadMessage(MessageType.Emote, 0x3B2, false, "*returns to normal*");
            from.FixedParticles(0x375A, 10, 15, 5029, 2117, 0, EffectLayer.Waist);
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);

            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("Casts Dragon Form (15 seconds, 255s cooldown).");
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

    #region Dragon Form Gump

    public class DragonFormGump : Gump
    {
        private readonly ChristmasDragonWand m_Wand;

        public DragonFormGump(ChristmasDragonWand wand, Mobile from)
            : base(100, 100)
        {
            m_Wand = wand;

            Closable = true;
            Dragable = true;

            AddPage(0);

            AddBackground(0, 0, 120, 80, 9270);
            AddImage(10, 10, 0x15E9);

            AddLabel(40, 12, 2117, "Dragon");
            AddLabel(40, 27, 2117, "Form");

            AddButton(40, 50, 0xF7, 0xF8, 1, GumpButtonType.Reply, 0);
            AddLabel(62, 50, 0x34, "Cast");
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;

            if (from == null || from.Deleted || m_Wand == null || m_Wand.Deleted)
                return;

            if (info.ButtonID == 1)
            {
                ChristmasDragonWand.TryCastDragonForm(from, m_Wand);
            }
        }
    }

    #endregion
}
