using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
    public class ElfSparkleBoots : Boots
    {
        private Timer m_SparkleTimer;

        [Constructable]
        public ElfSparkleBoots()
        {
            Name = "Elf Sparkle Shoes";
            Hue = 1153;
            LootType = LootType.Blessed;

            Attributes.NightSight = 1;
        }

        public ElfSparkleBoots(Serial serial) : base(serial)
        {
        }

        public override bool OnEquip(Mobile from)
        {
            bool result = base.OnEquip(from);

            if (result)
                StartSparkle(from);

            return result;
        }

        public override void OnRemoved(object parent)
        {
            base.OnRemoved(parent);
            StopSparkle();
        }

        public override void OnDelete()
        {
            StopSparkle();
            base.OnDelete();
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add(ChristmasEventLabels.EventItemColored);
        }

        private void StartSparkle(Mobile wearer)
        {
            StopSparkle();

            if (wearer == null || wearer.Deleted)
                return;

            m_SparkleTimer = Timer.DelayCall(
                TimeSpan.FromSeconds(1),
                TimeSpan.FromSeconds(10),
                () =>
                {
                    if (Deleted || !(Parent is Mobile mob) || mob.Deleted)
                    {
                        StopSparkle();
                        return;
                    }

                    Effects.SendLocationParticles(
                        EffectItem.Create(mob.Location, mob.Map, EffectItem.DefaultDuration),
                        0x376A,
                        9,
                        32,
                        Hue,
                        0,
                        5022,
                        0
                    );
                });
        }

        private void StopSparkle()
        {
            if (m_SparkleTimer != null)
            {
                m_SparkleTimer.Stop();
                m_SparkleTimer = null;
            }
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

            if (Parent is Mobile mob && !mob.Deleted)
                StartSparkle(mob);
        }
    }
}
