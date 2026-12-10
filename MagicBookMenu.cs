using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;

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

        public MagicBookMenu(IMonitor monitor)
            : base(
                x: (Game1.uiViewport.Width - 720) / 2,
                y: (Game1.uiViewport.Height - 480) / 2,
                width: 720,
                height: 480,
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
            int castWidth = 240;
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
            // Logika efek super OP tiap halaman (1 s.d. 5) akan kita isi di langkah berikutnya
            _monitor.Log($"Merapal mantra dari Halaman {_currentPage}/{TotalPages}", LogLevel.Info);
            Game1.playSound("wand");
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

            string title = $"Magic Book — Halaman {_currentPage}/{TotalPages}";
            Utility.drawTextWithShadow(
                b,
                title,
                Game1.dialogueFont,
                new Vector2(this.xPositionOnScreen + 36, this.yPositionOnScreen + 28),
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
