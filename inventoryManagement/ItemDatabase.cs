using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.Xna.Framework.MathHelper;

namespace _3902sprint0
{
    public class ItemDatabase
    {
        public List<IItem> Items = new List<IItem>();

        public List<IItem> RefusedItems = new List<IItem>();

        public ItemDatabase(Texture2D magicSwordTexture, Texture2D fireScrollTexture, fireballManager fireballManager, Texture2D shieldOfInvulnerabilityTexture, Texture2D robeOfInvisibilityTexture,
            Texture2D panaceaTexture, Texture2D magicArmorTexture, Texture2D deckOfCardsTexture,
            Texture2D boomerangTexture, BoomerangManager boomerangManager)
        {
            Items.Add(new MagicSword(magicSwordTexture));
            Items.Add(new FireScrollBlast(fireScrollTexture, fireballManager));
            Items.Add(new ShieldOfInvulnerability(shieldOfInvulnerabilityTexture));
            Items.Add(new FireScrollDart(fireScrollTexture, fireballManager));
            Items.Add(new MagicAttackSword(magicSwordTexture));
            Items.Add(new RobeOfInvisibility(robeOfInvisibilityTexture));
            Items.Add(new PanaceaBottle(panaceaTexture));
            Items.Add(new MagicArmor(magicArmorTexture));
            Items.Add(new DeckOfCards(deckOfCardsTexture, fireballManager));
            Items.Add(new BoomerangItem(boomerangTexture, boomerangManager));
        }

        public IItem RandomItem()
        {
            Random random = new Random();

            int result = random.Next(0, Items.Count);

            return Items[result];
        }
    }
}
