using System;
using System.Collections.Generic;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Custom.Events.KrampusEvent
{
    public class KrampusRewardEntry
    {
        public Type ItemType { get; set; }
        public string Name { get; set; }
        public int Cost { get; set; }
        public int ItemID { get; set; }
        public int Hue { get; set; }
        public string Description { get; set; }
        public bool IsSantaApron { get; set; }
        public bool IsRandomPaint { get; set; }

        public KrampusRewardEntry(Type itemType, string name, int cost, int itemID, int hue, string description,
            bool isSantaApron = false, bool isRandomPaint = false)
        {
            ItemType = itemType;
            Name = name;
            Cost = cost;
            ItemID = itemID;
            Hue = hue;
            Description = description;
            IsSantaApron = isSantaApron;
            IsRandomPaint = isRandomPaint;
        }
    }

    public class KrampusRewardGump : Gump
    {
        private readonly Mobile m_From;
        private readonly int m_Tab;

        private const int GumpWidth = 650;

        // Tab 0: Fey Armory (Turkey weapons + Halloween bow/glaive/spellbook, all Fey Slayer)
        public static readonly List<KrampusRewardEntry> FeyArmoryRewards = new List<KrampusRewardEntry>
        {
            new KrampusRewardEntry(typeof(KrampusFeyDoubleAxe), "Winter's Wrath Double Axe (Fey Slayer)", 1000, 0xF4B, KrampusFeyHelper.WeaponHue,
                "Fey Slayer Double Axe: 100% HML, 100% HLL, 50% HSL, 50% HLD, 70% Lightning, 100% Fire, 50% Fire Area, Brittle."),

            new KrampusRewardEntry(typeof(KrampusFeyPaladinHammer), "Winter's Wrath Paladin Hammer (Fey Slayer)", 1000, 0x1439, KrampusFeyHelper.WeaponHue,
                "Fey Slayer War Hammer: 100% HML, 100% HLL, 50% HSL, 50% HLD, 70% Lightning, 100% Fire, 50% Fire Area, Brittle."),

            new KrampusRewardEntry(typeof(KrampusFeyLajatang), "Winter's Wrath Lajatang (Fey Slayer)", 1000, 0x27A7, KrampusFeyHelper.WeaponHue,
                "Fey Slayer Lajatang: 100% HML, 100% HLL, 50% HSL, 50% HLD, 70% Lightning, 100% Fire, 50% Fire Area, Brittle."),

            new KrampusRewardEntry(typeof(KrampusFeyGargishTalwar), "Winter's Wrath Gargish Talwar (Fey Slayer)", 1000, 0x908, KrampusFeyHelper.WeaponHue,
                "Fey Slayer Gargish Talwar: 100% HML, 100% HLL, 50% HSL, 50% HLD, 70% Lightning, 100% Fire, 50% Fire Area, Brittle."),

            new KrampusRewardEntry(typeof(KrampusFeyCompositeBow), "Frostbite Composite Bow (Fey Slayer)", 1000, 0x26C2, KrampusFeyHelper.WeaponHue,
                "Fey Slayer Bow: 70% Lightning, 50% Mana Leech, 60% HLA/HLD, 60 Velocity, SC, FC 1, 40% SSI, 60% DI, 100% Fire, 50% Fire Area."),

            new KrampusRewardEntry(typeof(KrampusFeySoulGlaive), "Frostbite Soul Glaive (Fey Slayer)", 1000, 0x090A, KrampusFeyHelper.WeaponHue,
                "Fey Slayer Thrower: 70% Lightning, 50% Mana Leech, 60% HLA/HLD, 60 Velocity, SC, FC 1, 40% SSI, 60% DI, 100% Fire, 50% Fire Area."),

            new KrampusRewardEntry(typeof(KrampusFeySpellbook), "Grimoire of the Winter Fey (Fey Slayer)", 1000, 0xEFA, KrampusFeyHelper.SpellbookHue,
                "Fey Slayer Spellbook: Full 64 Magery Spells, 50% Spell Damage, FC 1, FCR 1, MR 2, Blessed.")
        };

        // Tab 1: Holiday Gear & Gifts (Christmas items, no pets)
        public static readonly List<KrampusRewardEntry> HolidayGearRewards = new List<KrampusRewardEntry>
        {
            new KrampusRewardEntry(typeof(MythicSantaGiftSack), "Mythic Santa Gift Apron", 2500, 0x153B, 1157,
                "Blessed Waist Apron: +15 Hits, Regen Hits/Mana 4, Luck 500, LRC 20%. Double-click while worn every 24h to conjure gifts! (Gargish for Gargoyles).", true, false),

            new KrampusRewardEntry(typeof(ChristmasDragonWand), "Christmas Dragon Wand", 1500, 0xDF2, 2117,
                "Blessed wand that transforms you into a dragon for 15 seconds with +150 All Resists (255s cooldown)."),

            new KrampusRewardEntry(typeof(SleighRidersSpurs), "Sleigh Rider's Spurs", 600, 0x170B, 2117,
                "Blessed festive boots. Double-click while worn for a 3-second +50 Dex speed burst (20s cooldown)."),

            new KrampusRewardEntry(typeof(ElfSparkleBoots), "Elf Sparkle Shoes", 500, 0x170B, 1153,
                "Blessed winter boots with Night Sight that emit holiday sparkles around your feet while worn."),

            new KrampusRewardEntry(typeof(ChristmasAngelBox), "Christmas Angel Box", 400, 0x46A7, 0x47E,
                "Opens into an Angel Gift Box container with a chance at rare and ultra-rare holiday hues."),

            new KrampusRewardEntry(typeof(FestiveGiftBoxOfSurprises), "Festive Gift Box of Surprises", 300, 0x232A, 2117,
                "Blessed surprise box (5 uses) dispensing Festive Candy Bundles, Mini Holiday Trees, and Toy Train Sets."),

            new KrampusRewardEntry(typeof(SnowyHolidaySnowglobe), "Snowy Holiday Snowglobe", 250, 0xE2F, 1150,
                "Blessed collectible snowglobe that swirls winter snow flurries when shaken."),

            new KrampusRewardEntry(typeof(CandyCaneOfVigor), "Candy Cane of Vigor", 200, 0x2BDD, 2117,
                "Blessed 10-charge candy cane that restores Hits & Stamina and cures minor poison (30s cooldown).")
        };

        // Tab 2: House & Deco (Christmas addons & deco)
        public static readonly List<KrampusRewardEntry> HouseDecoRewards = new List<KrampusRewardEntry>
        {
            new KrampusRewardEntry(typeof(LargeSleighAddonDeed), "Large Sleigh Deed", 1500, 0x14F0, 33,
                "Grand holiday sleigh house addon complete with garlands and Christmas lights."),

            new KrampusRewardEntry(typeof(ChristmasTreeAddonDeed), "Christmas Tree Deed", 1000, 0x14F0, 2128,
                "Classic Christmas tree house addon decorated with sparkling gem lights and wrapped presents."),

            new KrampusRewardEntry(typeof(TreeWithPresentsAddonDeed), "Tree With Presents Deed", 1000, 0x14F0, 1167,
                "Festive holiday tree house addon surrounded by colorful presents."),

            new KrampusRewardEntry(typeof(HolidaySpiritStatue), "Holiday Spirit Statue", 800, 0x1223, 2117,
                "Interactive house statue: bursts with holiday fireworks and heals nearby visitors when locked down."),

            new KrampusRewardEntry(null, "Holiday House Paint (Random Color)", 500, 0xE26, 2117,
                "Receives a random permanent house wall paint bottle (26 possible earthy & festive colors).", false, true),

            new KrampusRewardEntry(typeof(EvergreenWreathDecoration), "Evergreen Wreath", 400, 0x1508, 1167,
                "Blessed evergreen wreath decoration strung with twinkling red and green lights."),

            new KrampusRewardEntry(typeof(SnowyGiftBox), "Snowy Gift Box", 400, 0x9AA, 1152,
                "Icy-blue storage box that shimmers with ambient winter sparkles and chimes.")
        };

        private static readonly Type[] HousePaintPool = new Type[]
        {
            typeof(EarthRedHousePaint), typeof(EarthBrownHousePaint), typeof(ClayOrangeHousePaint),
            typeof(TerracottaHousePaint), typeof(RustRedHousePaint), typeof(MahoganyHousePaint),
            typeof(ChestnutHousePaint), typeof(UmberHousePaint), typeof(SandstoneHousePaint),
            typeof(DesertTanHousePaint), typeof(PaleWheatHousePaint), typeof(AutumnGoldHousePaint),
            typeof(AmberHousePaint), typeof(OliveHousePaint), typeof(MossGreenHousePaint),
            typeof(MarshGreenHousePaint), typeof(ForestGreenHousePaint), typeof(PineGreenHousePaint),
            typeof(SageGreenHousePaint), typeof(DeepBlueHousePaint), typeof(StormBlueHousePaint),
            typeof(TealHousePaint), typeof(SlateGreyHousePaint), typeof(CharcoalHousePaint),
            typeof(DustyRoseHousePaint), typeof(BoneWhiteHousePaint)
        };

        public KrampusRewardGump(Mobile from, int tab = 0) : base(55, 40)
        {
            m_From = from;
            m_Tab = Math.Max(0, Math.Min(2, tab));

            if (from == null)
                return;

            int tokens = CountTokens(from);
            int packTokens = CountBackpackTokens(from);
            int bankTokens = CountBankTokens(from);

            List<KrampusRewardEntry> currentList;
            switch (m_Tab)
            {
                case 0: currentList = FeyArmoryRewards; break;
                case 1: currentList = HolidayGearRewards; break;
                default: currentList = HouseDecoRewards; break;
            }

            int startY = 108;
            int itemH = 56;
            int gumpHeight = Math.Max(300, startY + (currentList.Count * (itemH + 2)) + 44);

            AddPage(0);
            AddBackground(0, 0, GumpWidth, gumpHeight, 9270);
            AddBackground(15, 15, GumpWidth - 30, 55, 9390);

            AddHtml(25, 20, GumpWidth - 50, 25, "<BASEFONT COLOR=#006644 size=6><CENTER><b>December Krampus Event Rewards</b></CENTER></BASEFONT>", false, false);

            string tokenText = bankTokens > 0
                ? String.Format("<BASEFONT COLOR=#222222><CENTER>Your Festive Mistletoe: <BASEFONT COLOR=#006600><b>{0:N0}</b></BASEFONT> ({1:N0} pack, {2:N0} bank)</CENTER></BASEFONT>", tokens, packTokens, bankTokens)
                : String.Format("<BASEFONT COLOR=#222222><CENTER>Your Festive Mistletoe: <BASEFONT COLOR=#006600><b>{0:N0}</b></BASEFONT></CENTER></BASEFONT>", tokens);

            AddHtml(25, 45, GumpWidth - 50, 20, tokenText, false, false);

            // Navigation Tabs
            int tabY = 76;
            int btnWidth = 105;
            int htmlWidth = 140;
            string[] tabNames = { "Fey Armory", "Holiday Gear & Gifts", "House & Deco" };
            int[] tabX = { 85, 272, 460 };

            for (int i = 0; i < tabNames.Length; i++)
            {
                int x = tabX[i];
                bool active = (m_Tab == i);

                AddButton(x, tabY, 0x98D, 0x98D, 1 + i, GumpButtonType.Reply, 0);

                string color = active ? "#00FF7F" : "#FFFFFF";
                int htmlX = x - ((htmlWidth - btnWidth) / 2);
                AddHtml(htmlX, tabY + 2, htmlWidth, 20, String.Format("<BASEFONT COLOR={0}><CENTER><b>{1}</b></CENTER></BASEFONT>", color, tabNames[i]), false, false);
            }

            for (int i = 0; i < currentList.Count; i++)
            {
                KrampusRewardEntry entry = currentList[i];
                int entryY = startY + (i * (itemH + 2));
                bool canAfford = tokens >= entry.Cost;

                AddBackground(15, entryY, GumpWidth - 30, itemH, 9390);

                int itemArt = entry.ItemID;
                if (entry.IsSantaApron && from.Race == Race.Gargoyle)
                    itemArt = 0x50D8;

                AddItem(32, entryY + 10, itemArt, entry.Hue);

                string displayName = entry.Name;
                if (entry.IsSantaApron && from.Race == Race.Gargoyle)
                    displayName = "Gargish Mythic Santa Gift Apron";

                AddHtml(85, entryY + 4, 360, 18, String.Format("<BASEFONT COLOR=#005533><b>{0}</b></BASEFONT>", displayName), false, false);
                AddHtml(85, entryY + 22, 360, 32, String.Format("<BASEFONT COLOR=#222222 size=1>{0}</BASEFONT>", entry.Description), false, false);

                AddHtml(450, entryY + 18, 118, 20, String.Format("<BASEFONT COLOR={0}><b>{1:N0} Mistletoe</b></BASEFONT>", canAfford ? "#005500" : "#B22222", entry.Cost), false, false);

                AddButton(575, entryY + 15, 0xFB7, 0xFB9, 100 + i, GumpButtonType.Reply, 0);
            }

            AddButton(GumpWidth / 2 - 40, gumpHeight - 34, 0x995, 0x996, 0, GumpButtonType.Reply, 0);
        }

        public static int CountTokens(Mobile from)
        {
            return CountBackpackTokens(from) + CountBankTokens(from);
        }

        public static int CountBackpackTokens(Mobile from)
        {
            if (from == null || from.Backpack == null)
                return 0;

            return from.Backpack.GetAmount(typeof(MistletoeToken));
        }

        public static int CountBankTokens(Mobile from)
        {
            if (from == null || from.BankBox == null)
                return 0;

            return from.BankBox.GetAmount(typeof(MistletoeToken));
        }

        public static bool ConsumeTokens(Mobile from, int amount)
        {
            if (from == null || amount <= 0)
                return false;

            int packCount = CountBackpackTokens(from);
            int bankCount = CountBankTokens(from);

            if (packCount + bankCount < amount)
                return false;

            if (packCount >= amount)
            {
                return from.Backpack.ConsumeTotal(typeof(MistletoeToken), amount);
            }

            int remainder = amount - packCount;

            if (packCount > 0)
            {
                from.Backpack.ConsumeTotal(typeof(MistletoeToken), packCount);
            }

            if (from.BankBox != null && remainder > 0)
            {
                return from.BankBox.ConsumeTotal(typeof(MistletoeToken), remainder);
            }

            return true;
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (sender == null || sender.Mobile == null)
                return;

            Mobile from = sender.Mobile;

            switch (info.ButtonID)
            {
                case 0: return;
                case 1: from.SendGump(new KrampusRewardGump(from, 0)); return;
                case 2: from.SendGump(new KrampusRewardGump(from, 1)); return;
                case 3: from.SendGump(new KrampusRewardGump(from, 2)); return;
            }

            int index = info.ButtonID - 100;
            List<KrampusRewardEntry> currentList;
            switch (m_Tab)
            {
                case 0: currentList = FeyArmoryRewards; break;
                case 1: currentList = HolidayGearRewards; break;
                default: currentList = HouseDecoRewards; break;
            }

            if (index < 0 || index >= currentList.Count)
                return;

            KrampusRewardEntry selected = currentList[index];

            if (from.Backpack == null)
                return;

            int tokens = CountTokens(from);
            if (tokens < selected.Cost)
            {
                from.SendMessage(0x22, "You need {0:N0} Festive Mistletoe for that, but only have {1:N0}.", selected.Cost, tokens);
                from.SendGump(new KrampusRewardGump(from, m_Tab));
                return;
            }

            if (!ConsumeTokens(from, selected.Cost))
            {
                from.SendMessage(0x22, "Could not consume the required Festive Mistletoe.");
                from.SendGump(new KrampusRewardGump(from, m_Tab));
                return;
            }

            Item reward = null;
            try
            {
                if (selected.IsSantaApron && from.Race == Race.Gargoyle)
                {
                    reward = new GargishMythicSantaGiftSack();
                }
                else if (selected.IsRandomPaint)
                {
                    Type paintType = HousePaintPool[Utility.Random(HousePaintPool.Length)];
                    reward = Activator.CreateInstance(paintType) as Item;
                }
                else if (selected.ItemType != null)
                {
                    reward = Activator.CreateInstance(selected.ItemType) as Item;
                }
            }
            catch
            {
            }

            if (reward == null)
            {
                from.AddToBackpack(new MistletoeToken(selected.Cost));
                from.SendMessage(0x22, "An error occurred creating your reward. Your Festive Mistletoe has been refunded.");
                from.SendGump(new KrampusRewardGump(from, m_Tab));
                return;
            }

            from.AddToBackpack(reward);
            from.PlaySound(0x5B4);
            from.FixedParticles(0x376A, 9, 32, 5030, 1153, 0, EffectLayer.Waist);
            from.SendMessage(0x35, "Congratulations! You have claimed {0}!", reward.Name ?? selected.Name);

            from.SendGump(new KrampusRewardGump(from, m_Tab));
        }
    }
}
