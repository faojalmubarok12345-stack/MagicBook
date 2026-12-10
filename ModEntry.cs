using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Objects;
using MagicBook.Menus;
using SObject = StardewValley.Object;

namespace MagicBook
{
    internal sealed class ModEntry : Mod
    {
        private const string ItemId = "Zall.MagicBook_Item";
        private const string QualifiedItemId = "(O)" + ItemId;
        private const string BookTextureKey = "Zall.MagicBook/BookSprite";

        public override void Entry(IModHelper helper)
        {
            helper.Events.Content.AssetRequested += OnAssetRequested;
            helper.Events.GameLoop.DayStarted += OnDayStarted;
            helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            // Memuat gambar book.png dari folder assets/
            if (e.NameWithoutLocale.IsEquivalentTo(BookTextureKey))
            {
                e.LoadFromModFile<Texture2D>("assets/book.png", AssetLoadPriority.Medium);
                return;
            }

            // Mendaftarkan item Magic Book dengan gambar book.png
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
            {
                e.Edit(asset =>
                {
                    var data = asset.AsDictionary<string, ObjectData>().Data;
                    if (!data.ContainsKey(ItemId))
                    {
                        data[ItemId] = new ObjectData
                        {
                            Name = "Magic Book",
                            DisplayName = "Magic Book",
                            Description = "Buku sihir 5 halaman super OP milik Zall. Pegang lalu tekan tombol Y untuk membuka halaman mantra.",
                            Type = "Basic",
                            Category = SObject.artisanGoodsCategory,
                            Price = 0,
                            Texture = BookTextureKey,
                            SpriteIndex = 0,
                            Edibility = -300
                        };
                    }
                });
            }
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            EnsureMagicBookInInventory();
        }

        private void EnsureMagicBookInInventory()
        {
            Farmer player = Game1.player;
            if (player is null)
                return;

            if (!player.Items.ContainsId(QualifiedItemId))
            {
                Item book = ItemRegistry.Create(QualifiedItemId, 1);
                player.addItemToInventoryBool(book, makeActiveObject: false);
            }
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || Game1.activeClickableMenu is not null)
                return;

            Farmer player = Game1.player;

            // Cek tombol Y dari virtual keyboard saat memegang item Magic Book
            if (e.Button == SButton.Y && player.CurrentItem?.QualifiedItemId == QualifiedItemId)
            {
                this.Helper.Input.Suppress(e.Button);
                Game1.activeClickableMenu = new MagicBookMenu(this.Monitor);
            }
        }
    }
}
