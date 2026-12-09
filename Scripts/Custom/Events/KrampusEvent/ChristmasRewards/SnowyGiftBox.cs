using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
    public class SnowyGiftBox : WoodenBox
    {
        private Timer m_EffectTimer;

        [Constructable]
        public SnowyGiftBox()
        {
            Name = "a snowy gift box";
            Hue = 1152;
            LootType = LootType.Regular;
            Weight = 1.0;

            StartEffects();
        }

        public SnowyGiftBox(Serial serial) : base(serial)
        {
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add(ChristmasEventLabels.EventItemColored);
            list.Add("A special present from the December Krampus event");
        }

        private void StartEffects()
        {
            StopEffects();

            m_EffectTimer = Timer.DelayCall(
                TimeSpan.FromSeconds(30),
                TimeSpan.FromSeconds(30),
                () =>
                {
                    if (Deleted || Map == null || Map == Map.Internal)
                    {
                        StopEffects();
                        return;
                    }

                    Effects.SendLocationParticles(
                        EffectItem.Create(Location, Map, EffectItem.DefaultDuration),
                        0x376A,
                        9,
                        32,
                        Hue,
                        0,
                        5022,
                        0
                    );

                    Effects.PlaySound(Location, Map, 0x5C3);
                });
        }

        private void StopEffects()
        {
            if (m_EffectTimer != null)
            {
                m_EffectTimer.Stop();
                m_EffectTimer = null;
            }
        }

        public override void OnAfterDelete()
        {
            StopEffects();
            base.OnAfterDelete();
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

            StartEffects();
        }
    }
}
