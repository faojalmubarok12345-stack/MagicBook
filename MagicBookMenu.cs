using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValley.TerrainFeatures;
using SObject = StardewValley.Object;

namespace MagicBook.Menus
{
    internal sealed class MagicBookMenu : IClickableMenu
    {
        private readonly IMonitor _monitor;
        private int _currentPage = 1;
        private const int TotalPages = 5;

        private ClickableTextureComponent? _prevPageButton;
        private ClickableTextureComponent? _nextPageButton;
        private ClickableComponent? _castSpellButton;

        private static readonly string[] PageTitles =
        {
            "Halaman 1: Kebun Dewa OP",
            "Halaman 2: Tambang Cataclysm OP",
            "Halaman 3: Black Hole Magnet OP",
            "Halaman 4: God Mode & Sonic Dash OP",
            "Halaman 5: Chaos & Boost OP"
        };

        private static readonly string[] PageDescriptions =
        {
            "Siram petak sekitar, percepat tumbuh tanaman, dan munculkan percikan cahaya.",
            "Hancurkan batu, bijih, dan rintangan di area sekitar dalam sekali rapal.",
            "Sedot semua item yang jatuh di sekitar langsung ke tas pemain.",
            "Penuhi Health & Stamina seketika + aktifkan buff kecepatan super.",
            "Pesta efek visual/suara meriah + bonus Gold OP buat seru-seruan."
        };

        public MagicBookMenu(IMonitor monitor)
            : base(
                x: (Game1.uiViewport.Width - 740) / 2,
                y: (Game1.uiViewport.Height - 500) / 2,
                width: 740,
                height: 500,
                showUpperRightCloseButton: true
            )
        {
            _monitor = monitor;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            int buttonSize = 64;
            int margin = 24;

            // Panah kiri bawah (halaman sebelumnya)
            _prevPageButton = new ClickableTextureComponent(
                new Rectangle(
                    this.xPositionOnScreen + margin,
                    this.yPositionOnScreen + this.height - buttonSize - margin,
                    buttonSize,
                    buttonSize
                ),
                Game1.mouseCursors,
                new Rectangle(352, 495, 12, 11),
                4f
            );

            // Panah kanan bawah (halaman berikutnya)
            _nextPageButton = new ClickableTextureComponent(
                new Rectangle(
                    this.xPositionOnScreen + this.width - buttonSize - margin,
                    this.yPositionOnScreen + this.height - buttonSize - margin,
                    buttonSize,
                    buttonSize
                ),
                Game1.mouseCursors,
                new Rectangle(365, 495, 12, 11),
                4f
            );

            // Tombol rapal mantra di tengah bawah
            int castWidth = 260;
            int castHeight = 64;
            _castSpellButton = new ClickableComponent(
                new Rectangle(
                    this.xPositionOnScreen + (this.width - castWidth) / 2,
                    this.yPositionOnScreen + this.height - castHeight - margin,
                    castWidth,
                    castHeight
                ),
                "CastSpell"
            );
        }

        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            base.receiveLeftClick(x, y, playSound);

            if (_prevPageButton?.containsPoint(x, y) == true)
            {
                _currentPage = _currentPage > 1 ? _currentPage - 1 : TotalPages;
                Game1.playSound("shwip");
                return;
            }

            if (_nextPageButton?.containsPoint(x, y) == true)
            {
                _currentPage = _currentPage < TotalPages ? _currentPage + 1 : 1;
                Game1.playSound("shwip");
                return;
            }

            if (_castSpellButton?.containsPoint(x, y) == true)
            {
                CastCurrentPageSpell();
            }
        }

        private void CastCurrentPageSpell()
        {
            switch (_currentPage)
            {
                case 1:
                    CastPage1NatureOP();
                    break;
                case 2:
                    CastPage2MiningCataclysmOP();
                    break;
                case 3:
                    CastPage3BlackHoleMagnetOP();
                    break;
                case 4:
                    CastPage4GodModeSonicOP();
                    break;
                case 5:
                    CastPage5ChaosBoostOP();
                    break;
            }
        }

        // Halaman 1: Kebun Dewa OP
        private void CastPage1NatureOP()
        {
            Farmer player = Game1.player;
            GameLocation location = player.currentLocation;
            if (location is null)
                return;

            int radius = 8;
            Vector2 center = player.Tile;
            int watered = 0;

            for (int x = (int)center.X - radius; x <= (int)center.X + radius; x++)
            {
                for (int y = (int)center.Y - radius; y <= (int)center.Y + radius; y++)
                {
                    Vector2 tile = new Vector2(x, y);

                    if (location.terrainFeatures.TryGetValue(tile, out var feature) && feature is HoeDirt dirt)
                    {
                        dirt.state.Value = HoeDirt.watered;
                        watered++;

                        if (dirt.crop is not null)
                        {
                            dirt.crop.growCompletely();
                        }
                    }

                    if ((Math.Abs(x) + Math.Abs(y)) % 2 == 0)
                    {
                        SpawnSparkle(location, tile);
                    }
                }
            }

            player.Stamina = player.MaxStamina;
            Game1.playSound("wand");
            Game1.addHUDMessage(new HUDMessage($"Kebun Dewa OP! {watered} petak tersiram & tanaman tumbuh.", HUDMessage.achievement_type));
        }

        // Halaman 2: Tambang Cataclysm OP
        private void CastPage2MiningCataclysmOP()
        {
            Farmer player = Game1.player;
            GameLocation location = player.currentLocation;
            if (location is null)
                return;

            int radius = 6;
            Vector2 center = player.Tile;
            int broken = 0;

            List<Vector2> toRemove = new List<Vector2>();
            foreach (var pair in location.Objects.Pairs)
            {
                Vector2 tile = pair.Key;
                SObject obj = pair.Value;

                if (Math.Abs(tile.X - center.X) <= radius && Math.Abs(tile.Y - center.Y) <= radius)
                {
                    if (obj.IsBreakableStone() || obj.Name.Contains("Stone") || obj.Name.Contains("Node") || obj.Name.Contains("Twig") || obj.Name.Contains("Weeds"))
                    {
                        toRemove.Add(tile);
                        broken++;
                        SpawnExplosion(location, tile);
                    }
                }
            }

            foreach (Vector2 tile in toRemove)
            {
                location.Objects.Remove(tile);
            }

            Game1.playSound("explosion");
            Game1.addHUDMessage(new HUDMessage($"Tambang Cataclysm OP! {broken} rintangan/batu hancur.", HUDMessage.achievement_type));
        }

        // Halaman 3: Black Hole Magnet OP
        private void CastPage3BlackHoleMagnetOP()
        {
            Farmer player = Game1.player;
            GameLocation location = player.currentLocation;
            if (location is null)
                return;

            int pulled = 0;
            for (int i = location.debris.Count - 1; i >= 0; i--)
            {
                var debris = location.debris[i];
                if (debris.Chunks.Count > 0)
                {
                    foreach (var chunk in debris.Chunks)
                    {
                        chunk.position.Value = player.getStandingPosition();
                    }
                    SpawnSparkle(location, player.Tile);
                    pulled++;
                }
            }

            Game1.playSound("vacuum");
            Game1.addHUDMessage(new HUDMessage($"Black Hole Magnet OP! {pulled} tumpukan item ditarik.", HUDMessage.achievement_type));
        }

        // Halaman 4: God Mode & Sonic Dash OP
        private void CastPage4GodModeSonicOP()
        {
            Farmer player = Game1.player;
            player.health = player.maxHealth;
            player.Stamina = player.MaxStamina;

            // Buff kecepatan & efek OP (durasi sekitar 5 menit in-game / efek buff standar)
            player.applyBuff(new Buff(
                id: "Zall.MagicBook.SonicDash",
                source: "Magic Book",
                displaySource: "Magic Book",
                duration: 300000,
                displayName: "Sonic Dash OP",
                description: "Kecepatan gerak super ngebut & energi melimpah!",
                effects: new StardewValley.Buffs.BuffEffects()
                {
                    Speed = { 4f },
                    Defense = { 5f },
                    Attack = { 5f }
                }
            ));

            if (player.currentLocation is not null)
            {
                SpawnSparkle(player.currentLocation, player.Tile);
            }

            Game1.playSound("powerup");
            Game1.addHUDMessage(new HUDMessage("God Mode & Sonic Dash OP aktif!", HUDMessage.achievement_type));
        }

        // Halaman 5: Chaos & Boost OP
        private void CastPage5ChaosBoostOP()
        {
            Farmer player = Game1.player;
            GameLocation location = player.currentLocation;
            if (location is null)
                return;

            player.Money += 50000;

            Vector2 center = player.Tile;
            for (int x = -4; x <= 4; x++)
            {
                for (int y = -4; y <= 4; y++)
                {
                    if ((x + y) % 2 == 0)
                    {
                        SpawnExplosion(location, center + new Vector2(x, y));
                    }
                }
            }

            Game1.playSound("yoba");
            Game1.addHUDMessage(new HUDMessage("Chaos & Boost OP! +50.000g & pesta efek aktif!", HUDMessage.achievement_type));
        }

        private void SpawnSparkle(GameLocation location, Vector2 tile)
        {
            location.temporarySprites.Add(new TemporaryAnimatedSprite(
                "TileSheets\\animations",
                new Rectangle(0, 192, 64, 64),
                70f,
                4,
                0,
                tile * 64f,
                flicker: false,
                flipped: false
            ));
        }

        private void SpawnExplosion(GameLocation location, Vector2 tile)
        {
            location.temporarySprites.Add(new TemporaryAnimatedSprite(
                "TileSheets\\animations",
                new Rectangle(0, 128, 64, 64),
                60f,
                6,
                0,
                tile * 64f,
                flicker: false,
                flipped: false
            ));
        }

        public override void draw(SpriteBatch b)
        {
            b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);

            drawTextureBox(
                b,
                Game1.menuTexture,
                new Rectangle(0, 256, 60, 60),
                this.xPositionOnScreen,
                this.yPositionOnScreen,
                this.width,
                this.height,
                Color.White,
                1f,
                drawShadow: true
            );

            int index = _currentPage - 1;
            Utility.drawTextWithShadow(
                b,
                $"{PageTitles[index]} ({_currentPage}/{TotalPages})",
                Game1.dialogueFont,
                new Vector2(this.xPositionOnScreen + 36, this.yPositionOnScreen + 28),
                Game1.textColor
            );

            Utility.drawTextWithShadow(
                b,
                PageDescriptions[index],
                Game1.smallFont,
                new Vector2(this.xPositionOnScreen + 36, this.yPositionOnScreen + 90),
                Game1.textColor
            );

            _prevPageButton?.draw(b);
            _nextPageButton?.draw(b);

            if (_castSpellButton is not null)
            {
                drawTextureBox(
                    b,
                    Game1.menuTexture,
                    new Rectangle(0, 256, 60, 60),
                    _castSpellButton.bounds.X,
                    _castSpellButton.bounds.Y,
                    _castSpellButton.bounds.Width,
                    _castSpellButton.bounds.Height,
                    Color.Gold,
                    1f,
                    drawShadow: false
                );

                string label = $"Rapal Mantra {_currentPage}";
                Vector2 textSize = Game1.smallFont.MeasureString(label);
                Utility.drawTextWithShadow(
                    b,
                    label,
                    Game1.smallFont,
                    new Vector2(
                        _castSpellButton.bounds.X + (_castSpellButton.bounds.Width - textSize.X) / 2f,
                        _castSpellButton.bounds.Y + (_castSpellButton.bounds.Height - textSize.Y) / 2f
                    ),
                    Game1.textColor
                );
            }

            base.draw(b);
            drawMouse(b);
        }
    }
}
