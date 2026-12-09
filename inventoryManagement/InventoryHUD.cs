using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3902sprint0
{
    // Draws the ITEM box beside the SWORD box, like the item and sword boxes in
    // Zelda's HUD. It shows the item chosen on the inventory screen, which the
    // use-item key activates. The box flashes white when the item is used and
    // blue when it comes off cooldown, and the item is faded while recharging.
    public class InventoryHUD
    {
        private const string Label = "ITEM";
        private const int LabelHeight = 35;
        private const int BoxSize = 70;
        private const float FlashSeconds = 0.2f;

        // To the right of the SWORD box drawn by CurrentSwordHUD.
        private static readonly Vector2 LabelPosition = new Vector2(160, 120);
        private static readonly Color BoxColor = Color.Black * 0.5f;
        private static readonly Color UsedFlashColor = Color.White;
        private static readonly Color ReadyFlashColor = Color.Blue;

        private readonly Inventory inventory;
        private readonly Texture2D pixel;
        private readonly SpriteFont font;

        private float flashTimer;
        private Color flashColor;

        // The selected item and whether it was off cooldown last frame.
        private IItem watchedItem;
        private bool watchedItemWasReady;

        public InventoryHUD(Inventory inventory, Texture2D pixel, SpriteFont font)
        {
            this.inventory = inventory;
            this.pixel = pixel;
            this.font = font;
        }

        // Called when the selected item is used.
        public void FlashItemBox()
        {
            Flash(UsedFlashColor);
        }

        public void Update(GameTime gameTime)
        {
            if (flashTimer > 0)
            {
                flashTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            }

            FlashWhenSelectedItemIsReady();
        }

        // Selecting a different item on the inventory screen does not flash.
        private void FlashWhenSelectedItemIsReady()
        {
            IItem selected = inventory.SelectedItem;
            bool ready = selected != null && selected.IsOffCooldown;

            if (selected == watchedItem && ready && !watchedItemWasReady)
            {
                Flash(ReadyFlashColor);
            }

            watchedItem = selected;
            watchedItemWasReady = ready;
        }

        private void Flash(Color color)
        {
            flashColor = color;
            flashTimer = FlashSeconds;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(font, Label, LabelPosition, Color.White);

            Rectangle box = new Rectangle(
                (int)LabelPosition.X,
                (int)LabelPosition.Y + LabelHeight,
                BoxSize,
                BoxSize);

            spriteBatch.Draw(pixel, box, flashTimer > 0 ? flashColor : BoxColor);

            if (inventory.SelectedItem != null)
            {
                ItemIcon.Draw(spriteBatch, inventory.SelectedItem, box);
            }
        }
    }
}
