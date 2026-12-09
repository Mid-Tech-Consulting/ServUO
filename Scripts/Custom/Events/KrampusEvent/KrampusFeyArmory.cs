using System;
using Server;
using Server.Items;

namespace Server.Custom.Events.KrampusEvent
{
    public static class KrampusFeyHelper
    {
        // 1153: Winter Frost Blue/Teal
        public const int WeaponHue = 1153;
        // 1167: Fey Evergreen
        public const int SpellbookHue = 1167;

        public static void ApplyTurkeySpecFey(BaseWeapon wep)
        {
            wep.Slayer = SlayerName.Fey;
            wep.WeaponAttributes.HitLeechMana = 100;
            wep.WeaponAttributes.HitLeechHits = 100;
            wep.WeaponAttributes.HitLeechStam = 50;
            wep.WeaponAttributes.HitLowerDefend = 50;
            wep.WeaponAttributes.HitLightning = 70;

            wep.Attributes.Brittle = 1;
            wep.NegativeAttributes.Brittle = 1;

            wep.MaxHitPoints = 255;
            wep.HitPoints = 255;

            ApplyFeyElements(wep);
        }

        public static void ApplyHalloweenSpecFey(BaseWeapon wep)
        {
            wep.Slayer = SlayerName.Fey;

            wep.WeaponAttributes.HitLightning = 70;
            wep.WeaponAttributes.HitLeechMana = 50;
            wep.WeaponAttributes.HitLowerAttack = 60;
            wep.WeaponAttributes.HitLowerDefend = 60;

            if (wep is BaseRanged ranged)
                ranged.Velocity = 60;

            wep.Attributes.SpellChanneling = 1;
            wep.Attributes.CastSpeed = 1;
            wep.Attributes.WeaponSpeed = 40;
            wep.Attributes.WeaponDamage = 60;

            wep.MaxHitPoints = 255;
            wep.HitPoints = 255;

            ApplyFeyElements(wep);
        }

        public static void ApplyFeyElements(BaseWeapon wep)
        {
            wep.AosElementDamages.Physical = 0;
            wep.AosElementDamages.Fire = 100;
            wep.AosElementDamages.Cold = 0;
            wep.AosElementDamages.Poison = 0;
            wep.AosElementDamages.Energy = 0;

            wep.WeaponAttributes.HitFireArea = 50;
            wep.WeaponAttributes.HitColdArea = 0;
            wep.WeaponAttributes.HitEnergyArea = 0;
            wep.WeaponAttributes.HitPoisonArea = 0;
            wep.WeaponAttributes.HitPhysicalArea = 0;
        }
    }

    #region Turkey-Spec Weapons (Fey Slayer Only)

    public class KrampusFeyDoubleAxe : DoubleAxe
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeyDoubleAxe()
        {
            Name = "Winter's Wrath Double Axe (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyTurkeySpecFey(this);
        }

        public KrampusFeyDoubleAxe(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class KrampusFeyPaladinHammer : WarHammer
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeyPaladinHammer()
        {
            Name = "Winter's Wrath Paladin Hammer (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyTurkeySpecFey(this);
        }

        public KrampusFeyPaladinHammer(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class KrampusFeyLajatang : Lajatang
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeyLajatang()
        {
            Name = "Winter's Wrath Lajatang (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyTurkeySpecFey(this);
        }

        public KrampusFeyLajatang(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class KrampusFeyGargishTalwar : GargishTalwar
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeyGargishTalwar()
        {
            Name = "Winter's Wrath Gargish Talwar (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyTurkeySpecFey(this);
        }

        public KrampusFeyGargishTalwar(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    #endregion

    #region Halloween-Spec Bow, Soul Glaive, and 64-Spellbook (Fey Slayer Only)

    public class KrampusFeyCompositeBow : CompositeBow
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeyCompositeBow()
        {
            Name = "Frostbite Composite Bow (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyHalloweenSpecFey(this);
        }

        public KrampusFeyCompositeBow(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
            list.Add("<BASEFONT COLOR=#7FFFD4>Frostbite Fey Artifact Spec</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class KrampusFeySoulGlaive : SoulGlaive
    {
        public override bool IsArtifact => true;
        public override int InitMinHits => 255;
        public override int InitMaxHits => 255;

        [Constructable]
        public KrampusFeySoulGlaive()
        {
            Name = "Frostbite Soul Glaive (Fey Slayer)";
            Hue = KrampusFeyHelper.WeaponHue;
            KrampusFeyHelper.ApplyHalloweenSpecFey(this);
        }

        public KrampusFeySoulGlaive(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
            list.Add("<BASEFONT COLOR=#7FFFD4>Frostbite Fey Thrower Spec</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    public class KrampusFeySpellbook : Spellbook
    {
        [Constructable]
        public KrampusFeySpellbook() : base(ulong.MaxValue) // Full 64 Magery Spells
        {
            Name = "Grimoire of the Winter Fey (Fey Slayer)";
            Hue = KrampusFeyHelper.SpellbookHue;
            LootType = LootType.Blessed;

            Slayer = SlayerName.Fey;

            Attributes.SpellDamage = 50;
            Attributes.CastSpeed = 1;
            Attributes.CastRecovery = 1;
            Attributes.RegenMana = 2;
        }

        public KrampusFeySpellbook(Serial serial) : base(serial) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.GetProperties(list);
            list.Add("<BASEFONT COLOR=#00FF7F>December Krampus Event 2026</BASEFONT>");
            list.Add("<BASEFONT COLOR=#00FF00>Full 64 Magery Spells</BASEFONT>");
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            reader.ReadInt();
        }
    }

    #endregion
}
