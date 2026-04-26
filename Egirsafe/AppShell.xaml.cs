using Egirsafe.Views;

namespace Egirsafe
{
    public partial class AppShell : TabbedPage
    {
        public AppShell(
            MainPage mainPage,
            MapPage mapPage,
            WasteCollectionPage wastePage,
            WheelPage wheelPage,
            PassportPage passportPage,
            ProfilePage profilePage)
        {
            InitializeComponent();

            AddTab(mainPage,     "Ana",      "\U0001F3E0"); // 🏠
            AddTab(mapPage,      "Kesfet",   "\U0001F5FA"); // 🗺
            AddTab(wastePage,    "Topla",    "\U0001F4F7"); // 📷
            AddTab(wheelPage,    "Cark",     "\U0001F3AF"); // 🎯
            AddTab(passportPage, "Pasaport", "\U0001F3AB"); // 🎫
            AddTab(profilePage,  "Profil",   "\U0001F464"); // 👤
        }

        private void AddTab(Page page, string title, string glyph)
        {
            page.Title = title;
            page.IconImageSource = new FontImageSource
            {
                Glyph = glyph,
                Size = 22
            };
            Children.Add(page);
        }
    }
}
