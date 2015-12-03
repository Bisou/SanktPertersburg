using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using SanktPetersburg.Core;

namespace SanktPetersburg.UnitTests
{
    [TestClass]
    public class CardFactoryTests
    {
        private readonly CardFactory cardFactory;

        public CardFactoryTests()
        {
            cardFactory = new CardFactory();
        }
        #region Craftsmen
        [TestMethod]
        public void We_can_create_lumberjack()
        {
            var lumberjack = cardFactory.CreateLumberjack();

            Check.That(lumberjack).IsInstanceOf<Craftsman>();
            Check.That(lumberjack.Name).IsEqualTo(CardNames.Lumberjack);
            Check.That(lumberjack.Price).IsEqualTo(3);
            Check.That(lumberjack.Points).IsEqualTo(0);
            Check.That(lumberjack.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_gold_miner()
        {
            var goldMiner = cardFactory.CreateGoldMiner();

            Check.That(goldMiner).IsInstanceOf<Craftsman>();
            Check.That(goldMiner.Name).IsEqualTo(CardNames.GoldMiner);
            Check.That(goldMiner.Price).IsEqualTo(4);
            Check.That(goldMiner.Points).IsEqualTo(0);
            Check.That(goldMiner.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_shepherd()
        {
            var shepherd = cardFactory.CreateShepherd();

            Check.That(shepherd).IsInstanceOf<Craftsman>();
            Check.That(shepherd.Name).IsEqualTo(CardNames.Shepherd);
            Check.That(shepherd.Price).IsEqualTo(5);
            Check.That(shepherd.Points).IsEqualTo(0);
            Check.That(shepherd.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_fur_trapper()
        {
            var furTrapper = cardFactory.CreateFurTrapper();

            Check.That(furTrapper).IsInstanceOf<Craftsman>();
            Check.That(furTrapper.Name).IsEqualTo(CardNames.FurTrapper);
            Check.That(furTrapper.Price).IsEqualTo(6);
            Check.That(furTrapper.Points).IsEqualTo(0);
            Check.That(furTrapper.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_ship_builder()
        {
            var shipBuilder = cardFactory.CreateShipBuilder();

            Check.That(shipBuilder).IsInstanceOf<Craftsman>();
            Check.That(shipBuilder.Name).IsEqualTo(CardNames.ShipBuilder);
            Check.That(shipBuilder.Price).IsEqualTo(7);
            Check.That(shipBuilder.Points).IsEqualTo(0);
            Check.That(shipBuilder.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_new_farmer()
        {
            var newFarmer = cardFactory.CreateNewFarmer();

            Check.That(newFarmer).IsInstanceOf<Craftsman>();
            Check.That(newFarmer.Name).IsEqualTo(CardNames.NewFarmer);
            Check.That(newFarmer.Price).IsEqualTo(9);
            Check.That(newFarmer.Points).IsEqualTo(1);
            Check.That(newFarmer.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_tzar()
        {
            var tzar = cardFactory.CreateTzar();

            Check.That(tzar).IsInstanceOf<Craftsman>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Tzar);
            Check.That(tzar.Price).IsEqualTo(8);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(3);
        }

        [TestMethod]
        public void We_can_create_the_craftmen_draw_pile()
        {
            var craftsmenDrawPile = cardFactory.CreateCraftsmenDrawPile();

            Check.That(craftsmenDrawPile).IsInstanceOf<DrawPile>();
            Check.That(craftsmenDrawPile.Count).IsEqualTo(31);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Lumberjack))).HasSize(6);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.GoldMiner))).HasSize(6);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Shepherd))).HasSize(6);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.FurTrapper))).HasSize(6);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.ShipBuilder))).HasSize(6);
            Check.That(craftsmenDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Tzar))).HasSize(1);
        }
        #endregion

        #region Buildings
        [TestMethod, Ignore]
        public void We_can_create_market()
        {
            var tzar = cardFactory.CreateMarket();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Market);
            Check.That(tzar.Price).IsEqualTo(5);
            Check.That(tzar.Points).IsEqualTo(1);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_customs()
        {
            var tzar = cardFactory.CreateCustoms();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Customs);
            Check.That(tzar.Price).IsEqualTo(8);
            Check.That(tzar.Points).IsEqualTo(2);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_firehouse()
        {
            var tzar = cardFactory.CreateFirehouse();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Firehouse);
            Check.That(tzar.Price).IsEqualTo(11);
            Check.That(tzar.Points).IsEqualTo(3);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_hospital()
        {
            var tzar = cardFactory.CreateHospital();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Hospital);
            Check.That(tzar.Price).IsEqualTo(14);
            Check.That(tzar.Points).IsEqualTo(4);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_library()
        {
            var tzar = cardFactory.CreateLibrary();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Library);
            Check.That(tzar.Price).IsEqualTo(17);
            Check.That(tzar.Points).IsEqualTo(5);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_theater()
        {
            var tzar = cardFactory.CreateTheater();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Theater);
            Check.That(tzar.Price).IsEqualTo(20);
            Check.That(tzar.Points).IsEqualTo(6);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_academy()
        {
            var tzar = cardFactory.CreateAcademy();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Academy);
            Check.That(tzar.Price).IsEqualTo(23);
            Check.That(tzar.Points).IsEqualTo(7);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_potjemkin_village()
        {
            var tzar = cardFactory.CreatePotjemkinVillage();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.PotjemkinVillage);
            Check.That(tzar.Price).IsEqualTo(2);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_warehouse()
        {
            var tzar = cardFactory.CreateWarehouse();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Warehouse);
            Check.That(tzar.Price).IsEqualTo(1);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_inn()
        {
            var tzar = cardFactory.CreateInn();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Inn);
            Check.That(tzar.Price).IsEqualTo(2);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void We_can_create_observatory()
        {
            var tzar = cardFactory.CreateObservatory();

            Check.That(tzar).IsInstanceOf<Building>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Observatory);
            Check.That(tzar.Price).IsEqualTo(6);
            Check.That(tzar.Points).IsEqualTo(1);
            Check.That(tzar.Coins).IsEqualTo(0);
        }

        [TestMethod, Ignore]
        public void Potjemkin_village_is_worth_6_for_upgrade()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Inn_allows_to_have_4_cards_in_hand()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Warehouse_allows_to_pay_to_score_points()
        {
            //TODO: warehouse, on paye 2 sous pour 1 point (max 5)
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Observatory_allows_to_draw_a_card()
        {
            //on peut garder et payer, jeter, ou prendre en main
            //dans ce cas, ça ne score pas
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void We_can_create_the_buildings_draw_pile()
        {
            var buildingsDrawPile = cardFactory.CreateBuildingsDrawPile();

            Check.That(buildingsDrawPile).IsInstanceOf<DrawPile>();
            Check.That(buildingsDrawPile.Count).IsEqualTo(28);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Market))).HasSize(5);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Customs))).HasSize(5);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Firehouse))).HasSize(3);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Hospital))).HasSize(3);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Library))).HasSize(3);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Theater))).HasSize(3);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Academy))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.PotjemkinVillage))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Warehouse))).HasSize(2);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Inn))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Observatory))).HasSize(2);
        }
        #endregion

        #region Nobles
        [TestMethod, Ignore]
        public void We_can_create_writer()
        {
            var tzar = cardFactory.CreateWriter();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Writer);
            Check.That(tzar.Price).IsEqualTo(4);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(1);
        }

        [TestMethod, Ignore]
        public void We_can_create_administrator()
        {
            var tzar = cardFactory.CreateAdministrator();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Administrator);
            Check.That(tzar.Price).IsEqualTo(7);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(2);
        }

        [TestMethod, Ignore]
        public void We_can_create_warehouse_manager()
        {
            var tzar = cardFactory.CreateWarehouseManager();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.WarehouseManager);
            Check.That(tzar.Price).IsEqualTo(10);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(3);
        }

        [TestMethod, Ignore]
        public void We_can_create_secretary()
        {
            var tzar = cardFactory.CreateSecretary();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Secretary);
            Check.That(tzar.Price).IsEqualTo(12);
            Check.That(tzar.Points).IsEqualTo(0);
            Check.That(tzar.Coins).IsEqualTo(4);
        }

        [TestMethod, Ignore]
        public void We_can_create_controller()
        {
            var tzar = cardFactory.CreateControler();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Controller);
            Check.That(tzar.Price).IsEqualTo(14);
            Check.That(tzar.Points).IsEqualTo(1);
            Check.That(tzar.Coins).IsEqualTo(4);
        }

        [TestMethod, Ignore]
        public void We_can_create_judge()
        {
            var tzar = cardFactory.CreateJudge();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.Judge);
            Check.That(tzar.Price).IsEqualTo(16);
            Check.That(tzar.Points).IsEqualTo(2);
            Check.That(tzar.Coins).IsEqualTo(5);
        }

        [TestMethod, Ignore]
        public void We_can_create_mistress_of_ceremonies()
        {
            var tzar = cardFactory.CreateMistressOfCeremonies();

            Check.That(tzar).IsInstanceOf<Noble>();
            Check.That(tzar.Name).IsEqualTo(CardNames.MistressOfCeremonies);
            Check.That(tzar.Price).IsEqualTo(18);
            Check.That(tzar.Points).IsEqualTo(4);
            Check.That(tzar.Coins).IsEqualTo(3);
        }


        [TestMethod, Ignore]
        public void We_can_create_the_nobles_draw_pile()
        {
            var buildingsDrawPile = cardFactory.CreateNoblesDrawPile();

            Check.That(buildingsDrawPile).IsInstanceOf<DrawPile>();
            Check.That(buildingsDrawPile.Count).IsEqualTo(27);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Writer))).HasSize(6);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Administrator))).HasSize(5);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.WarehouseManager))).HasSize(5);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Secretary))).HasSize(4);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Controller))).HasSize(3);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Judge))).HasSize(2);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.MistressOfCeremonies))).HasSize(2);
        }
        #endregion
        
        //TODO: upgrade draw pile + upgrade cards + check that upgrade cards are nobles... 
        //pioche upgrade: 30 cartes

        
    }
}
