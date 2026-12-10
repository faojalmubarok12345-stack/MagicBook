using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using MagicBook.Menus;

namespace MagicBook
{
    internal sealed class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || Game1.activeClickableMenu is not null)
                return;

            // Membuka menu buku 5 halaman saat tombol aksi ditekan sambil memegang item "Magic Book"
            if (e.Button.IsActionButton() && Game1.player.CurrentItem?.Name == "Magic Book")
            {
                Game1.activeClickableMenu = new MagicBookMenu(this.Monitor);
            }
        }
    }
}
