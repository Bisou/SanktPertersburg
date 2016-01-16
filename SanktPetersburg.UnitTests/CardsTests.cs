using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;
using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.UnitTests
{
    public class CardsTests
    {
        [TestMethod]
        public void Carpenter_gives_a_1_coin_discount_for_buildings()
        {
            var buildingToBuy = CardFactory.CreateMarket();
            var price = buildingToBuy.GetRealPrice(new List<Card> {CardFactory.CreateCarpenter()});
            Check.That(price).IsEqualTo(4);
        }

        [TestMethod]
        public void Carpenter_gives_no_discount_for_nobles()
        {
            var buildingToBuy = CardFactory.CreateAdministrator();
            var price = buildingToBuy.GetRealPrice(new List<Card> {CardFactory.CreateCarpenter()});
            Check.That(price).IsEqualTo(7);
        }

        [TestMethod]
        public void Carpenter_gives_no_discount_for_craftsmen()
        {
            var buildingToBuy = CardFactory.CreateLumberjack();
            var price = buildingToBuy.GetRealPrice(new List<Card> {CardFactory.CreateCarpenter()});
            Check.That(price).IsEqualTo(3);
        }

        [TestMethod]
        public void Goldsmith_gives_a_1_coin_discount_for_nobles()
        {
            var buildingToBuy = CardFactory.CreateAdministrator();
            var price = buildingToBuy.GetRealPrice(new List<Card> { CardFactory.CreateGoldsmith() });
            Check.That(price).IsEqualTo(6);
        }

        [TestMethod]
        public void Goldsmith_gives_no_discount_for_buildingss()
        {
            var buildingToBuy = CardFactory.CreateMarket();
            var price = buildingToBuy.GetRealPrice(new List<Card> { CardFactory.CreateGoldsmith() });
            Check.That(price).IsEqualTo(5);
        }

        [TestMethod]
        public void Goldsmith_gives_no_discount_for_craftsmen()
        {
            var buildingToBuy = CardFactory.CreateLumberjack();
            var price = buildingToBuy.GetRealPrice(new List<Card> { CardFactory.CreateGoldsmith() });
            Check.That(price).IsEqualTo(3);
        }

        //TODO: 2 different types. One for drawpile like the actual one and one for display (upgraded building = building)
        [TestMethod]
        public void A_craftsman_is_of_type_craftsmen()
        {
            var craftsman = CardFactory.CreateFurTrapper();

            Check.That(craftsman.CardType).IsEqualTo(CardTypes.Craftsmen);
        }

        [TestMethod]
        public void A_building_is_of_type_buildings()
        {
            var building = CardFactory.CreateMarket();
            
            Check.That(building.CardType).IsEqualTo(CardTypes.Buildings);
        }

        [TestMethod]
        public void A_noble_is_of_type_nobles()
        {
            var noble = CardFactory.CreateWarehouseManager();

            Check.That(noble.CardType).IsEqualTo(CardTypes.Nobles);
        }

        [TestMethod]
        public void An_upgraded_building_is_of_type_upgrades()
        {
            var upgradedBuilding = CardFactory.CreateBank();

            Check.That(upgradedBuilding.CardType).IsEqualTo(CardTypes.Upgrades);
        }

        [TestMethod]
        public void An_upgraded_craftsman_is_of_type_upgrades()
        {
            var upgradedCraftsman = CardFactory.CreateCarpenter();

            Check.That(upgradedCraftsman.CardType).IsEqualTo(CardTypes.Upgrades);
        }

        [TestMethod]
        public void An_upgraded_noble_is_of_type_upgrades()
        {
            var upgradedNoble = CardFactory.CreateLadyInWaiting();

            Check.That(upgradedNoble.CardType).IsEqualTo(CardTypes.Upgrades);
        }
    }
}