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
            Check.That(lumberjack.IsDiscounted).IsFalse();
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
            Check.That(goldMiner.IsDiscounted).IsFalse();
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
            Check.That(shepherd.IsDiscounted).IsFalse();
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
            Check.That(furTrapper.IsDiscounted).IsFalse();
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
            Check.That(shipBuilder.IsDiscounted).IsFalse();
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
            Check.That(newFarmer.IsDiscounted).IsFalse();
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
            Check.That(tzar.IsDiscounted).IsFalse();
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
        [TestMethod]
        public void We_can_create_market()
        {
            var market = cardFactory.CreateMarket();

            Check.That(market).IsInstanceOf<Building>();
            Check.That(market.Name).IsEqualTo(CardNames.Market);
            Check.That(market.Price).IsEqualTo(5);
            Check.That(market.Points).IsEqualTo(1);
            Check.That(market.Coins).IsEqualTo(0);
            Check.That(market.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_customs()
        {
            var customs = cardFactory.CreateCustoms();

            Check.That(customs).IsInstanceOf<Building>();
            Check.That(customs.Name).IsEqualTo(CardNames.Customs);
            Check.That(customs.Price).IsEqualTo(8);
            Check.That(customs.Points).IsEqualTo(2);
            Check.That(customs.Coins).IsEqualTo(0);
            Check.That(customs.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_firehouse()
        {
            var firehouse = cardFactory.CreateFirehouse();

            Check.That(firehouse).IsInstanceOf<Building>();
            Check.That(firehouse.Name).IsEqualTo(CardNames.Firehouse);
            Check.That(firehouse.Price).IsEqualTo(11);
            Check.That(firehouse.Points).IsEqualTo(3);
            Check.That(firehouse.Coins).IsEqualTo(0);
            Check.That(firehouse.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_hospital()
        {
            var hospital = cardFactory.CreateHospital();

            Check.That(hospital).IsInstanceOf<Building>();
            Check.That(hospital.Name).IsEqualTo(CardNames.Hospital);
            Check.That(hospital.Price).IsEqualTo(14);
            Check.That(hospital.Points).IsEqualTo(4);
            Check.That(hospital.Coins).IsEqualTo(0);
            Check.That(hospital.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_library()
        {
            var library = cardFactory.CreateLibrary();

            Check.That(library).IsInstanceOf<Building>();
            Check.That(library.Name).IsEqualTo(CardNames.Library);
            Check.That(library.Price).IsEqualTo(17);
            Check.That(library.Points).IsEqualTo(5);
            Check.That(library.Coins).IsEqualTo(0);
            Check.That(library.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_theater()
        {
            var theater = cardFactory.CreateTheater();

            Check.That(theater).IsInstanceOf<Building>();
            Check.That(theater.Name).IsEqualTo(CardNames.Theater);
            Check.That(theater.Price).IsEqualTo(20);
            Check.That(theater.Points).IsEqualTo(6);
            Check.That(theater.Coins).IsEqualTo(0);
            Check.That(theater.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_academy()
        {
            var academy = cardFactory.CreateAcademy();

            Check.That(academy).IsInstanceOf<Building>();
            Check.That(academy.Name).IsEqualTo(CardNames.Academy);
            Check.That(academy.Price).IsEqualTo(23);
            Check.That(academy.Points).IsEqualTo(7);
            Check.That(academy.Coins).IsEqualTo(0);
            Check.That(academy.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_potjemkin_village()
        {
            var potjemkinVillage = cardFactory.CreatePotjemkinVillage();

            Check.That(potjemkinVillage).IsInstanceOf<Building>();
            Check.That(potjemkinVillage.Name).IsEqualTo(CardNames.PotjemkinVillage);
            Check.That(potjemkinVillage.Price).IsEqualTo(2);
            Check.That(potjemkinVillage.Points).IsEqualTo(0);
            Check.That(potjemkinVillage.Coins).IsEqualTo(0);
            Check.That(potjemkinVillage.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_warehouse()
        {
            var warehouse = cardFactory.CreateWarehouse();

            Check.That(warehouse).IsInstanceOf<Building>();
            Check.That(warehouse.Name).IsEqualTo(CardNames.Warehouse);
            Check.That(warehouse.Price).IsEqualTo(1);
            Check.That(warehouse.Points).IsEqualTo(0);
            Check.That(warehouse.Coins).IsEqualTo(0);
            Check.That(warehouse.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_inn()
        {
            var inn = cardFactory.CreateInn();

            Check.That(inn).IsInstanceOf<Building>();
            Check.That(inn.Name).IsEqualTo(CardNames.Inn);
            Check.That(inn.Price).IsEqualTo(2);
            Check.That(inn.Points).IsEqualTo(0);
            Check.That(inn.Coins).IsEqualTo(0);
            Check.That(inn.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_observatory()
        {
            var observatory = cardFactory.CreateObservatory();

            Check.That(observatory).IsInstanceOf<Building>();
            Check.That(observatory.Name).IsEqualTo(CardNames.Observatory);
            Check.That(observatory.Price).IsEqualTo(6);
            Check.That(observatory.Points).IsEqualTo(1);
            Check.That(observatory.Coins).IsEqualTo(0);
            Check.That(observatory.IsDiscounted).IsFalse();
        }

        [TestMethod]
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
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Theater))).HasSize(2);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Academy))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.PotjemkinVillage))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Warehouse))).HasSize(2);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Inn))).HasSize(1);
            Check.That(buildingsDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Observatory))).HasSize(2);
        }
        #endregion

        #region Nobles
        [TestMethod]
        public void We_can_create_writer()
        {
            var writer = cardFactory.CreateWriter();

            Check.That(writer).IsInstanceOf<Noble>();
            Check.That(writer.Name).IsEqualTo(CardNames.Writer);
            Check.That(writer.Price).IsEqualTo(4);
            Check.That(writer.Points).IsEqualTo(0);
            Check.That(writer.Coins).IsEqualTo(1);
            Check.That(writer.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_administrator()
        {
            var administrator = cardFactory.CreateAdministrator();

            Check.That(administrator).IsInstanceOf<Noble>();
            Check.That(administrator.Name).IsEqualTo(CardNames.Administrator);
            Check.That(administrator.Price).IsEqualTo(7);
            Check.That(administrator.Points).IsEqualTo(0);
            Check.That(administrator.Coins).IsEqualTo(2);
            Check.That(administrator.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_warehouse_manager()
        {
            var warehouseManager = cardFactory.CreateWarehouseManager();

            Check.That(warehouseManager).IsInstanceOf<Noble>();
            Check.That(warehouseManager.Name).IsEqualTo(CardNames.WarehouseManager);
            Check.That(warehouseManager.Price).IsEqualTo(10);
            Check.That(warehouseManager.Points).IsEqualTo(0);
            Check.That(warehouseManager.Coins).IsEqualTo(3);
            Check.That(warehouseManager.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_secretary()
        {
            var secretary = cardFactory.CreateSecretary();

            Check.That(secretary).IsInstanceOf<Noble>();
            Check.That(secretary.Name).IsEqualTo(CardNames.Secretary);
            Check.That(secretary.Price).IsEqualTo(12);
            Check.That(secretary.Points).IsEqualTo(0);
            Check.That(secretary.Coins).IsEqualTo(4);
            Check.That(secretary.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_controller()
        {
            var controler = cardFactory.CreateControler();

            Check.That(controler).IsInstanceOf<Noble>();
            Check.That(controler.Name).IsEqualTo(CardNames.Controller);
            Check.That(controler.Price).IsEqualTo(14);
            Check.That(controler.Points).IsEqualTo(1);
            Check.That(controler.Coins).IsEqualTo(4);
            Check.That(controler.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_judge()
        {
            var judge = cardFactory.CreateJudge();

            Check.That(judge).IsInstanceOf<Noble>();
            Check.That(judge.Name).IsEqualTo(CardNames.Judge);
            Check.That(judge.Price).IsEqualTo(16);
            Check.That(judge.Points).IsEqualTo(2);
            Check.That(judge.Coins).IsEqualTo(5);
            Check.That(judge.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_mistress_of_ceremonies()
        {
            var mistressOfCeremonies = cardFactory.CreateMistressOfCeremonies();

            Check.That(mistressOfCeremonies).IsInstanceOf<Noble>();
            Check.That(mistressOfCeremonies.Name).IsEqualTo(CardNames.MistressOfCeremonies);
            Check.That(mistressOfCeremonies.Price).IsEqualTo(18);
            Check.That(mistressOfCeremonies.Points).IsEqualTo(3);
            Check.That(mistressOfCeremonies.Coins).IsEqualTo(6);
            Check.That(mistressOfCeremonies.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_the_nobles_draw_pile()
        {
            var noblesDrawPile = cardFactory.CreateNoblesDrawPile();

            Check.That(noblesDrawPile).IsInstanceOf<DrawPile>();
            Check.That(noblesDrawPile.Count).IsEqualTo(27);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Writer))).HasSize(6);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Administrator))).HasSize(5);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.WarehouseManager))).HasSize(5);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Secretary))).HasSize(4);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Controller))).HasSize(3);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.Judge))).HasSize(2);
            Check.That(noblesDrawPile.Cards.Where(x => x.Name.Equals(CardNames.MistressOfCeremonies))).HasSize(2);
        }
        #endregion
        
        //TODO: upgrade draw pile + upgrade cards + check that upgrade cards are nobles... 
        //pioche upgrade: 30 cartes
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
        
    }
}
