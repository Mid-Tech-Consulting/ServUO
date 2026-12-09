using System;
using Server;
using Server.Gumps;
using Server.Items;
using Server.Mobiles;
using Server.Network;

namespace Server.Custom.Events.KrampusEvent
{
    public class KrampusEventAdminGump : Gump
    {
        private const int GumpWidth = 520;
        private const int GumpHeight = 500;
        private const int EntriesPerPage = 5;

        private readonly int m_Page;

        public KrampusEventAdminGump(int page = 0) : base(100, 100)
        {
            KrampusEvent.ActiveKrampus.RemoveAll(k => k == null || k.Deleted || !k.Alive);
            var list = KrampusEvent.ActiveKrampus;

            int totalPages = Math.Max(1, (list.Count + EntriesPerPage - 1) / EntriesPerPage);
            m_Page = Math.Max(0, Math.Min(page, totalPages - 1));

            AddPage(0);
            AddBackground(0, 0, GumpWidth, GumpHeight, 9270);
            AddBackground(15, 15, GumpWidth - 30, 55, 9390);

            AddHtml(25, 20, GumpWidth - 50, 25, "<BASEFONT COLOR=#006644 size=6><CENTER><b>December Krampus Event Control</b></CENTER></BASEFONT>", false, false);
            string statusStr = KrampusEvent.Enabled ? "<BASEFONT COLOR=#008000><b>ENABLED</b></BASEFONT>" : "<BASEFONT COLOR=#B22222><b>DISABLED</b></BASEFONT>";
            AddHtml(25, 45, GumpWidth - 50, 20, String.Format("<BASEFONT COLOR=#222222><CENTER>Event Status: {0} | <b>{1}</b> per Facet (15s Respawn)</CENTER></BASEFONT>", statusStr, KrampusEvent.KrampusPerFacet), false, false);

            int startY = 80;

            // Toggle Button
            AddBackground(15, startY, GumpWidth - 30, 40, 9390);
            AddButton(25, startY + 8, KrampusEvent.Enabled ? 0xFA5 : 0xFB7, KrampusEvent.Enabled ? 0xFA7 : 0xFB9, 1, GumpButtonType.Reply, 0);
            AddHtml(65, startY + 10, 180, 20, String.Format("<BASEFONT COLOR=#222222><b>{0} Event</b></BASEFONT>", KrampusEvent.Enabled ? "Disable" : "Enable"), false, false);

            // Respawn All Button
            AddButton(250, startY + 8, 0xFA5, 0xFA7, 2, GumpButtonType.Reply, 0);
            AddHtml(290, startY + 10, 100, 20, "<BASEFONT COLOR=#222222><b>Respawn All</b></BASEFONT>", false, false);

            // Cleanup All Button
            AddButton(395, startY + 8, 0xFA5, 0xFA7, 3, GumpButtonType.Reply, 0);
            AddHtml(435, startY + 10, 80, 20, "<BASEFONT COLOR=#B22222><b>Kill All</b></BASEFONT>", false, false);

            // Give Reward Stone button
            int stoneRowY = startY + 46;
            AddBackground(15, stoneRowY, GumpWidth - 30, 36, 9390);
            AddButton(25, stoneRowY + 6, 0xFB7, 0xFB9, 4, GumpButtonType.Reply, 0);
            AddHtml(65, stoneRowY + 8, 420, 20, "<BASEFONT COLOR=#222222><b>Get December Krampus Reward Stone</b> (Movable stone in pack)</BASEFONT>", false, false);

            // Mistletoe Test Row
            int tokenRowY = stoneRowY + 42;
            AddBackground(15, tokenRowY, GumpWidth - 30, 36, 9390);
            AddButton(25, tokenRowY + 6, 0xFB7, 0xFB9, 5, GumpButtonType.Reply, 0);
            AddHtml(65, tokenRowY + 8, 180, 20, "<BASEFONT COLOR=#005500><b>+5,000 Mistletoe</b> (Test)</BASEFONT>", false, false);

            AddButton(265, tokenRowY + 6, 0xFB7, 0xFB9, 6, GumpButtonType.Reply, 0);
            AddHtml(305, tokenRowY + 8, 190, 20, "<BASEFONT COLOR=#005500><b>+10,000 Mistletoe</b> (Test)</BASEFONT>", false, false);

            // Live Krampus Counts Header + Per-Facet Count Adjuster
            int listY = tokenRowY + 44;
            AddHtml(20, listY, 290, 20, String.Format("<BASEFONT COLOR=#00FF7F><b>Active World Krampus ({0} Total):</b></BASEFONT>", list.Count), false, false);
            AddHtml(315, listY, 130, 20, String.Format("<BASEFONT COLOR=#FFFFFF>Per Facet: <b>{0}</b></BASEFONT>", KrampusEvent.KrampusPerFacet), false, false);
            AddButton(445, listY + 1, 0x15E3, 0x15E7, 7, GumpButtonType.Reply, 0);
            AddButton(475, listY + 1, 0x15E1, 0x15E5, 8, GumpButtonType.Reply, 0);

            int felCount = KrampusEvent.GetAliveCount(Map.Felucca);
            int tokunoCount = KrampusEvent.GetAliveCount(Map.Tokuno);
            int malasCount = KrampusEvent.GetAliveCount(Map.Malas);
            int perFacet = KrampusEvent.KrampusPerFacet;

            int statRowY = listY + 22;
            AddBackground(15, statRowY, GumpWidth - 30, 30, 9390);
            AddHtml(25, statRowY + 6, 470, 20, String.Format("<BASEFONT COLOR=#222222>Felucca: <b>{0}/{3}</b>   |   Tokuno: <b>{1}/{3}</b>   |   Malas: <b>{2}/{3}</b></BASEFONT>", felCount, tokunoCount, malasCount, perFacet), false, false);

            // Active Krampus list (paginated with teleport buttons)
            int entriesY = statRowY + 36;
            int startIndex = m_Page * EntriesPerPage;
            int endIndex = Math.Min(startIndex + EntriesPerPage, list.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                EventKrampus k = list[i];
                if (k == null || k.Deleted)
                    continue;

                int rowY = entriesY + ((i - startIndex) * 26);
                AddBackground(15, rowY, GumpWidth - 30, 24, 9390);

                AddButton(25, rowY + 2, 0xFA5, 0xFA7, 100 + i, GumpButtonType.Reply, 0);
                string mapName = k.Map != null ? k.Map.Name : "Unknown";
                AddHtml(65, rowY + 2, 420, 20, String.Format("<BASEFONT COLOR=#222222><b>{0}</b> at ({1}, {2}, {3}) [{4}] - {5:N0}/{6:N0} HP</BASEFONT>", k.Name, k.X, k.Y, k.Z, mapName, k.Hits, k.HitsMax), false, false);
            }

            if (totalPages > 1)
            {
                int navY = entriesY + (EntriesPerPage * 26) + 6;
                if (m_Page > 0)
                    AddButton(190, navY + 2, 0x15E3, 0x15E7, 9, GumpButtonType.Reply, 0);

                AddHtml(215, navY, 90, 20, String.Format("<BASEFONT COLOR=#FFFFFF><CENTER>Page {0}/{1}</CENTER></BASEFONT>", m_Page + 1, totalPages), false, false);

                if (m_Page + 1 < totalPages)
                    AddButton(310, navY + 2, 0x15E1, 0x15E5, 10, GumpButtonType.Reply, 0);
            }

            AddButton(GumpWidth / 2 - 40, GumpHeight - 32, 0x995, 0x996, 0, GumpButtonType.Reply, 0);
        }

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            if (sender == null || sender.Mobile == null)
                return;

            Mobile from = sender.Mobile;

            if (from.AccessLevel < AccessLevel.Counselor)
                return;

            switch (info.ButtonID)
            {
                case 0:
                    return;

                case 1:
                    KrampusEvent.Enabled = !KrampusEvent.Enabled;
                    from.SendMessage(0x35, "December Krampus Event is now {0}.", KrampusEvent.Enabled ? "ENABLED" : "DISABLED");
                    if (KrampusEvent.Enabled)
                        KrampusEvent.CheckSpawns();
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 2:
                    bool wasEnabled = KrampusEvent.Enabled;
                    KrampusEvent.RespawnAll();
                    from.SendMessage(0x35, wasEnabled
                        ? "Respawned all Krampus across Felucca, Tokuno, and Malas forests."
                        : "Enabled event and spawned all Krampus across Felucca, Tokuno, and Malas forests.");
                    from.SendGump(new KrampusEventAdminGump(0));
                    break;

                case 3:
                    KrampusEvent.CleanupKrampus();
                    from.SendMessage(0x22, "Cleaned up all active event Krampus.");
                    from.SendGump(new KrampusEventAdminGump(0));
                    break;

                case 4:
                    from.AddToBackpack(new KrampusRewardStone());
                    from.SendMessage(0x35, "A December Krampus Reward Stone has been placed in your backpack. Move it or double-click it to target where to place it!");
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 5:
                    from.AddToBackpack(new MistletoeToken(5000));
                    from.SendMessage(0x35, "Added 5,000 Festive Mistletoe to your backpack for testing!");
                    from.PlaySound(0x2E6);
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 6:
                    from.AddToBackpack(new MistletoeToken(10000));
                    from.SendMessage(0x35, "Added 10,000 Festive Mistletoe to your backpack for testing!");
                    from.PlaySound(0x2E6);
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 7:
                    if (KrampusEvent.KrampusPerFacet > 1)
                    {
                        KrampusEvent.KrampusPerFacet--;
                        from.SendMessage(0x35, "Krampus per facet set to {0}.", KrampusEvent.KrampusPerFacet);
                    }
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 8:
                    if (KrampusEvent.KrampusPerFacet < 25)
                    {
                        KrampusEvent.KrampusPerFacet++;
                        if (KrampusEvent.Enabled)
                            KrampusEvent.CheckSpawns();
                        from.SendMessage(0x35, "Krampus per facet set to {0}.", KrampusEvent.KrampusPerFacet);
                    }
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;

                case 9:
                    from.SendGump(new KrampusEventAdminGump(Math.Max(0, m_Page - 1)));
                    break;

                case 10:
                    from.SendGump(new KrampusEventAdminGump(m_Page + 1));
                    break;

                default:
                    int index = info.ButtonID - 100;
                    if (index >= 0 && index < KrampusEvent.ActiveKrampus.Count)
                    {
                        EventKrampus target = KrampusEvent.ActiveKrampus[index];
                        if (target != null && !target.Deleted && target.Map != null)
                        {
                            from.MoveToWorld(target.Location, target.Map);
                            from.SendMessage(0x35, "Teleported to Krampus in {0}!", target.Map.Name);
                        }
                    }
                    from.SendGump(new KrampusEventAdminGump(m_Page));
                    break;
            }
        }
    }
}
