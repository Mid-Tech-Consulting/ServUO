using System;
using System.Collections.Generic;
using System.IO;
using Server;
using Server.Commands;
using Server.Items;
using Server.Mobiles;
using Server.Multis;
using Server.Regions;

namespace Server.Custom.Events.KrampusEvent
{
    public class KrampusEvent
    {
        public static readonly string SavePath = Path.Combine("Saves/Misc", "DecemberKrampusEvent.bin");

        public static bool Enabled { get; set; } = false;
        public static int TokensPerKill { get; set; } = 200;
        public static int KrampusPerFacet { get; set; } = 5;

        public static readonly List<EventKrampus> ActiveKrampus = new List<EventKrampus>();
        private static Timer m_SpawnTimer;

        // Forest Bounding Rectangles (same hunting grounds as the November Turkey Event)
        private static readonly Rectangle2D[] FeluccaForests = new Rectangle2D[]
        {
            new Rectangle2D(550, 750, 600, 600),   // Yew Deep Forest
            new Rectangle2D(2300, 400, 500, 500),  // Minoc / Vesper Woods
            new Rectangle2D(1400, 1900, 500, 600), // Britain / Trinsic Forests
            new Rectangle2D(900, 2000, 400, 500),  // Skara Brae Woods
            new Rectangle2D(600, 2400, 600, 500)   // Spiritwood
        };

        private static readonly Rectangle2D[] TokunoForests = new Rectangle2D[]
        {
            new Rectangle2D(900, 150, 400, 500),   // Isamu Jima
            new Rectangle2D(650, 950, 400, 350),   // Makoto Jima
            new Rectangle2D(150, 550, 500, 400)    // Homare Jima
        };

        private static readonly Rectangle2D[] MalasForests = new Rectangle2D[]
        {
            new Rectangle2D(700, 400, 1200, 500),  // Northern Wilds
            new Rectangle2D(1800, 800, 600, 600),  // Grimswind / Corrupted Forest
            new Rectangle2D(900, 1300, 800, 500)   // Southern Forest
        };

        public static void Configure()
        {
            EventSink.WorldSave += OnSave;
            EventSink.WorldLoad += OnLoad;
        }

        public static void Initialize()
        {
            CommandSystem.Register("KrampusEvent", AccessLevel.Player, OnKrampusEventCommand);
            CommandSystem.Register("DecemberEvent", AccessLevel.Player, OnKrampusEventCommand);
            CommandSystem.Register("KrampusAdmin", AccessLevel.Player, OnKrampusEventCommand);
            CommandSystem.Register("KrampusRewards", AccessLevel.Player, OnKrampusRewardsCommand);
            CommandSystem.Register("KrampusReward", AccessLevel.Player, OnKrampusRewardsCommand);
            CommandSystem.Register("DecemberRewards", AccessLevel.Player, OnKrampusRewardsCommand);
            CommandSystem.Register("GetMistletoe", AccessLevel.Counselor, OnGetMistletoeCommand);
            CommandSystem.Register("GiveMistletoe", AccessLevel.Counselor, OnGetMistletoeCommand);

            m_SpawnTimer = Timer.DelayCall(TimeSpan.FromSeconds(5.0), TimeSpan.FromSeconds(30.0), CheckSpawns);
        }

        [Usage("KrampusEvent")]
        [Description("Opens the December Krampus Event admin control panel.")]
        public static void OnKrampusEventCommand(CommandEventArgs e)
        {
            if (e.Mobile.AccessLevel < AccessLevel.Counselor)
            {
                e.Mobile.SendMessage(0x22, "You must be a staff member (Counselor or higher) to use this command. Your current rank is {0}.", e.Mobile.AccessLevel);
                return;
            }

            e.Mobile.CloseGump(typeof(KrampusEventAdminGump));
            e.Mobile.SendGump(new KrampusEventAdminGump());
        }

        [Usage("KrampusRewards")]
        [Description("Opens the December Krampus Event rewards turn-in menu.")]
        public static void OnKrampusRewardsCommand(CommandEventArgs e)
        {
            if (e.Mobile != null)
            {
                e.Mobile.CloseGump(typeof(KrampusRewardGump));
                e.Mobile.SendGump(new KrampusRewardGump(e.Mobile));
            }
        }

        [Usage("GetMistletoe [amount]")]
        [Description("Gives Festive Mistletoe to your backpack for testing (default 5,000).")]
        public static void OnGetMistletoeCommand(CommandEventArgs e)
        {
            int amount = 5000;
            if (e.Length > 0)
            {
                int.TryParse(e.GetString(0), out amount);
                if (amount <= 0)
                    amount = 5000;
            }

            if (e.Mobile != null && e.Mobile.Backpack != null)
            {
                e.Mobile.AddToBackpack(new MistletoeToken(amount));
                e.Mobile.SendMessage(0x35, "Added {0:N0} Festive Mistletoe to your backpack for testing.", amount);
                e.Mobile.PlaySound(0x2E6);
            }
        }

        public static int GetAliveCount(Map map)
        {
            if (map == null)
                return 0;

            int count = 0;
            for (int i = 0; i < ActiveKrampus.Count; i++)
            {
                EventKrampus k = ActiveKrampus[i];
                if (k != null && !k.Deleted && k.Alive && k.Map == map)
                    count++;
            }
            return count;
        }

        public static void RegisterAlive(EventKrampus krampus)
        {
            if (krampus != null && !krampus.Deleted && !ActiveKrampus.Contains(krampus))
            {
                ActiveKrampus.Add(krampus);
            }
        }

        public static void OnKrampusKilled(EventKrampus krampus)
        {
            bool removed = krampus != null && ActiveKrampus.Remove(krampus);

            if (Enabled && (removed || krampus == null))
            {
                Timer.DelayCall(TimeSpan.FromSeconds(15.0), CheckSpawns);
            }
        }

        public static void CheckSpawns()
        {
            if (!Enabled)
                return;

            ActiveKrampus.RemoveAll(k => k == null || k.Deleted || !k.Alive);

            SpawnForFacet(Map.Felucca, FeluccaForests);
            SpawnForFacet(Map.Tokuno, TokunoForests);
            SpawnForFacet(Map.Malas, MalasForests);
        }

        private static void SpawnForFacet(Map map, Rectangle2D[] zones)
        {
            if (map == null || zones == null || zones.Length == 0)
                return;

            int current = GetAliveCount(map);
            int needed = KrampusPerFacet - current;

            for (int i = 0; i < needed; i++)
            {
                Point3D loc = FindForestLocation(map, zones);
                if (loc != Point3D.Zero)
                {
                    EventKrampus krampus = new EventKrampus();
                    krampus.MoveToWorld(loc, map);
                    krampus.Home = loc;
                    krampus.RangeHome = 30;

                    ActiveKrampus.Add(krampus);
                }
            }
        }

        public static Point3D FindForestLocation(Map map, Rectangle2D[] zones)
        {
            if (map == null || zones == null || zones.Length == 0)
                return Point3D.Zero;

            for (int attempt = 0; attempt < 250; attempt++)
            {
                Rectangle2D zone = zones[Utility.Random(zones.Length)];
                int x = Utility.RandomMinMax(zone.X, zone.X + zone.Width);
                int y = Utility.RandomMinMax(zone.Y, zone.Y + zone.Height);
                int z = map.GetAverageZ(x, y);

                if (!map.CanSpawnMobile(x, y, z))
                    continue;

                Point3D loc = new Point3D(x, y, z);
                Region reg = Region.Find(loc, map);

                if (reg.IsPartOf<GuardedRegion>() || reg.IsPartOf<HouseRegion>() || reg.IsPartOf<DungeonRegion>())
                    continue;

                if (BaseHouse.FindHouseAt(loc, map, 16) != null)
                    continue;

                return loc;
            }

            return Point3D.Zero;
        }

        public static void RespawnAll()
        {
            Enabled = true;
            CleanupKrampus();
            CheckSpawns();
        }

        public static void CleanupKrampus()
        {
            List<EventKrampus> toDelete = new List<EventKrampus>(ActiveKrampus);
            ActiveKrampus.Clear();

            for (int i = toDelete.Count - 1; i >= 0; i--)
            {
                EventKrampus k = toDelete[i];
                if (k != null && !k.Deleted)
                {
                    k.Delete();
                }
            }
        }

        private static void OnSave(WorldSaveEventArgs e)
        {
            try
            {
                string dir = Path.GetDirectoryName(SavePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                using (FileStream fs = new FileStream(SavePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write((int)1); // version
                    bw.Write(Enabled);
                    bw.Write(TokensPerKill);
                    bw.Write(KrampusPerFacet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving KrampusEvent: {0}", ex);
            }
        }

        private static void OnLoad()
        {
            if (!File.Exists(SavePath))
                return;

            try
            {
                using (FileStream fs = new FileStream(SavePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    int version = br.ReadInt32();
                    Enabled = br.ReadBoolean();
                    TokensPerKill = br.ReadInt32();
                    KrampusPerFacet = br.ReadInt32();

                    if (TokensPerKill <= 0)
                        TokensPerKill = 200;

                    if (KrampusPerFacet <= 0)
                        KrampusPerFacet = 5;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading KrampusEvent: {0}", ex);
            }
        }
    }
}
