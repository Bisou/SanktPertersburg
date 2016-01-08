using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class DrawPileTests
    {
        private DrawPile drawPile;
        private bool eventRaised;

        public DrawPileTests()
        {
            drawPile = CardFactory.CreateCraftsmenDrawPile();
            eventRaised = false;
        }

        [TestMethod]
        public void We_can_draw_a_card()
        {
            var numberOfCardsToDraw = drawPile.Count;

            var card = drawPile.DrawCard();
            
            Check.That(card).IsNotNull();
            Check.That(drawPile.Count).IsEqualTo(numberOfCardsToDraw - 1);
        }

        [TestMethod]
        public void We_draw_a_random_card()
        {
            var cardNames = new List<string>();
            for (var i = 0; i < 100; i++)
            {
                var card = drawPile.DrawCard();
                cardNames.Add(card.Name);
                drawPile.AddCard(card);
            }
            
            Check.That(cardNames.Distinct().Count()).IsNotEqualTo(1);
        }

        [TestMethod]
        public void We_can_draw_from_a_small_pile()
        {
            drawPile = new DrawPile();
            drawPile.AddCard(CardFactory.CreateTzar());

            var card = drawPile.DrawCard();

            Check.That(card).IsNotNull();
            Check.That(card.Name).IsEqualTo(Names.Tzar);
        }
        
        [TestMethod]
        public void We_cannot_draw_from_an_empty_pile()
        {
            drawPile = new DrawPile();

            Check.ThatCode(() => drawPile.DrawCard()).Throws<ApplicationException>();
        }

        [TestMethod]
        public void Drawing_the_last_card_raises_the_is_empty_event()
        {
            drawPile = new DrawPile();
            drawPile.AddCard(CardFactory.CreateLumberjack());
            drawPile.IsEmpty += CatchIsEmptyEvent;

            drawPile.DrawCard();

            Check.That(eventRaised).IsTrue();
        }

        private void CatchIsEmptyEvent(object sender, EventArgs e)
        {
            eventRaised = true;
        }
    }
}
