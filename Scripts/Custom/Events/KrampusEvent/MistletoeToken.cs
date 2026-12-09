using System;
using Server;

namespace Server.Items
{
    public class MistletoeToken : Item
    {
        [Constructable]
        public MistletoeToken() : this(1)
        {
        }

        [Constructable]
        public MistletoeToken(int amount) : base(0x2375)
        {
            Stackable = true;
            Amount = amount;
            Name = "festive mistletoe";
            Hue = 1153; // Winter Frost Blue/Teal
            Weight = 0.01;
        }

        public MistletoeToken(Serial serial) : base(serial)
        {
        }

        public override void AddNameProperty(ObjectPropertyList list)
        {
            if (Amount > 1)
            {
                list.Add(String.Format("{0:N0} festive mistletoe", Amount));
            }
            else
            {
                list.Add("festive mistletoe");
            }
        }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event Currency</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
