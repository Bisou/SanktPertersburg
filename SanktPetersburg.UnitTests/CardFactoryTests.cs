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
        #region Craftsmen
        [TestMethod]
        public void We_can_create_lumberjack()
        {
            var lumberjack = CardFactory.CreateLumberjack();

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
            var goldMiner = CardFactory.CreateGoldMiner();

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
            var shepherd = CardFactory.CreateShepherd();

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
            var furTrapper = CardFactory.CreateFurTrapper();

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
            var shipBuilder = CardFactory.CreateShipBuilder();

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
            var newFarmer = CardFactory.CreateNewFarmer();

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
            var tzar = CardFactory.CreateTzar();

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
            var craftsmenDrawPile = CardFactory.CreateCraftsmenDrawPile();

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
            var market = CardFactory.CreateMarket();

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
            var customs = CardFactory.CreateCustoms();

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
            var firehouse = CardFactory.CreateFirehouse();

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
            var hospital = CardFactory.CreateHospital();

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
            var library = CardFactory.CreateLibrary();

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
            var theater = CardFactory.CreateTheater();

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
            var academy = CardFactory.CreateAcademy();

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
            var potjemkinVillage = CardFactory.CreatePotjemkinVillage();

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
            var warehouse = CardFactory.CreateWarehouse();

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
            var inn = CardFactory.CreateInn();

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
            var observatory = CardFactory.CreateObservatory();

            Check.That(observatory).IsInstanceOf<Observatory>();
            Check.That(observatory.Name).IsEqualTo(CardNames.Observatory);
            Check.That(observatory.Price).IsEqualTo(6);
            Check.That(observatory.Points).IsEqualTo(1);
            Check.That(observatory.Coins).IsEqualTo(0);
            Check.That(observatory.IsDiscounted).IsFalse();
            Check.That(observatory.HasBeenUsed).IsFalse();
        }

        [TestMethod]
        public void We_can_create_the_buildings_draw_pile()
        {
            var buildingsDrawPile = CardFactory.CreateBuildingsDrawPile();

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
            var writer = CardFactory.CreateWriter();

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
            var administrator = CardFactory.CreateAdministrator();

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
            var warehouseManager = CardFactory.CreateWarehouseManager();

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
            var secretary = CardFactory.CreateSecretary();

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
            var controler = CardFactory.CreateControler();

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
            var judge = CardFactory.CreateJudge();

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
            var mistressOfCeremonies = CardFactory.CreateMistressOfCeremonies();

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
            var noblesDrawPile = CardFactory.CreateNoblesDrawPile();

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

        #region Upgraded Buildings
        [TestMethod]
        public void We_can_create_mariinskiy_theatre()
        {
            var theatre = CardFactory.CreateMariinskiyTheatre();

            Check.That(theatre).IsInstanceOf<UpgradedBuilding>();
            Check.That(theatre).InheritsFrom<Building>();
            Check.That(theatre.Name).IsEqualTo(CardNames.MariinskiyTheatre);
            Check.That(theatre.Price).IsEqualTo(10);
            Check.That(theatre.Points).IsEqualTo(0);
            Check.That(theatre.Coins).IsEqualTo(0);
            Check.That(theatre.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_bank()
        {
            var bank = CardFactory.CreateBank();

            Check.That(bank).IsInstanceOf<UpgradedBuilding>();
            Check.That(bank).InheritsFrom<Building>();
            Check.That(bank.Name).IsEqualTo(CardNames.Bank);
            Check.That(bank.Price).IsEqualTo(13);
            Check.That(bank.Points).IsEqualTo(1);
            Check.That(bank.Coins).IsEqualTo(5);
            Check.That(bank.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_peterhof_palace()
        {
            var palace = CardFactory.CreatePeterhofPalace();

            Check.That(palace).IsInstanceOf<UpgradedBuilding>();
            Check.That(palace).InheritsFrom<Building>();
            Check.That(palace.Name).IsEqualTo(CardNames.PeterhofPalace);
            Check.That(palace.Price).IsEqualTo(14);
            Check.That(palace.Points).IsEqualTo(2);
            Check.That(palace.Coins).IsEqualTo(4);
            Check.That(palace.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_saint_isaacs_cathedral()
        {
            var cathedral = CardFactory.CreateSaintIsaacsCathedral();

            Check.That(cathedral).IsInstanceOf<UpgradedBuilding>();
            Check.That(cathedral).InheritsFrom<Building>();
            Check.That(cathedral.Name).IsEqualTo(CardNames.SaintIsaacsCathedral);
            Check.That(cathedral.Price).IsEqualTo(15);
            Check.That(cathedral.Points).IsEqualTo(3);
            Check.That(cathedral.Coins).IsEqualTo(3);
            Check.That(cathedral.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_harbor()
        {
            var harbor = CardFactory.CreateHarbor();

            Check.That(harbor).IsInstanceOf<UpgradedBuilding>();
            Check.That(harbor).InheritsFrom<Building>();
            Check.That(harbor.Name).IsEqualTo(CardNames.Harbor);
            Check.That(harbor.Price).IsEqualTo(16);
            Check.That(harbor.Points).IsEqualTo(2);
            Check.That(harbor.Coins).IsEqualTo(5);
            Check.That(harbor.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_church_of_the_savior_on_blood()
        {
            var church = CardFactory.CreateChurchOfTheSaviorOnBlood();

            Check.That(church).IsInstanceOf<UpgradedBuilding>();
            Check.That(church).InheritsFrom<Building>();
            Check.That(church.Name).IsEqualTo(CardNames.ChurchOfTheSaviorOnBlood);
            Check.That(church.Price).IsEqualTo(16);
            Check.That(church.Points).IsEqualTo(4);
            Check.That(church.Coins).IsEqualTo(2);
            Check.That(church.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_catherine_palace()
        {
            var palace = CardFactory.CreateCatherinePalace();

            Check.That(palace).IsInstanceOf<UpgradedBuilding>();
            Check.That(palace).InheritsFrom<Building>();
            Check.That(palace.Name).IsEqualTo(CardNames.CatherinePalace);
            Check.That(palace.Price).IsEqualTo(17);
            Check.That(palace.Points).IsEqualTo(5);
            Check.That(palace.Coins).IsEqualTo(1);
            Check.That(palace.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_smolny_cloister()
        {
            var cloister = CardFactory.CreateSmolnyCloister();

            Check.That(cloister).IsInstanceOf<UpgradedBuilding>();
            Check.That(cloister).InheritsFrom<Building>();
            Check.That(cloister.Name).IsEqualTo(CardNames.SmolnyCloister);
            Check.That(cloister.Price).IsEqualTo(17);
            Check.That(cloister.Points).IsEqualTo(3);
            Check.That(cloister.Coins).IsEqualTo(4);
            Check.That(cloister.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_hermitage()
        {
            var hermitage = CardFactory.CreateHermitage();

            Check.That(hermitage).IsInstanceOf<UpgradedBuilding>();
            Check.That(hermitage).InheritsFrom<Building>();
            Check.That(hermitage.Name).IsEqualTo(CardNames.Hermitage);
            Check.That(hermitage.Price).IsEqualTo(18);
            Check.That(hermitage.Points).IsEqualTo(4);
            Check.That(hermitage.Coins).IsEqualTo(3);
            Check.That(hermitage.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_winter_palace()
        {
            var palace = CardFactory.CreateWinterPalace();

            Check.That(palace).IsInstanceOf<UpgradedBuilding>();
            Check.That(palace).InheritsFrom<Building>();
            Check.That(palace.Name).IsEqualTo(CardNames.WinterPalace);
            Check.That(palace.Price).IsEqualTo(19);
            Check.That(palace.Points).IsEqualTo(5);
            Check.That(palace.Coins).IsEqualTo(2);
            Check.That(palace.IsDiscounted).IsFalse();
        }
        #endregion

        #region Upgraded Nobles
        [TestMethod]
        public void We_can_create_abbot()
        {
            var abbot = CardFactory.CreateAbbot();

            Check.That(abbot).IsInstanceOf<UpgradedNoble>();
            Check.That(abbot).InheritsFrom<Noble>();
            Check.That(abbot.Name).IsEqualTo(CardNames.Abbot);
            Check.That(abbot.Price).IsEqualTo(6);
            Check.That(abbot.Points).IsEqualTo(1);
            Check.That(abbot.Coins).IsEqualTo(1);
            Check.That(abbot.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_herald()
        {
            var herald = CardFactory.CreateHerald();

            Check.That(herald).IsInstanceOf<UpgradedNoble>();
            Check.That(herald).InheritsFrom<Noble>();
            Check.That(herald.Name).IsEqualTo(CardNames.Herald);
            Check.That(herald.Price).IsEqualTo(8);
            Check.That(herald.Points).IsEqualTo(0);
            Check.That(herald.Coins).IsEqualTo(4);
            Check.That(herald.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_lady_in_waiting()
        {
            var ladyInWaiting = CardFactory.CreateLadyInWaiting();

            Check.That(ladyInWaiting).IsInstanceOf<UpgradedNoble>();
            Check.That(ladyInWaiting).InheritsFrom<Noble>();
            Check.That(ladyInWaiting.Name).IsEqualTo(CardNames.LadyInWaiting);
            Check.That(ladyInWaiting.Price).IsEqualTo(8);
            Check.That(ladyInWaiting.Points).IsEqualTo(2);
            Check.That(ladyInWaiting.Coins).IsEqualTo(0);
            Check.That(ladyInWaiting.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_senator()
        {
            var senator = CardFactory.CreateSenator();

            Check.That(senator).IsInstanceOf<UpgradedNoble>();
            Check.That(senator).InheritsFrom<Noble>();
            Check.That(senator.Name).IsEqualTo(CardNames.Senator);
            Check.That(senator.Price).IsEqualTo(12);
            Check.That(senator.Points).IsEqualTo(2);
            Check.That(senator.Coins).IsEqualTo(2);
            Check.That(senator.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_builder()
        {
            var builder = CardFactory.CreateBuilder();

            Check.That(builder).IsInstanceOf<UpgradedNoble>();
            Check.That(builder).InheritsFrom<Noble>();
            Check.That(builder.Name).IsEqualTo(CardNames.Builder);
            Check.That(builder.Price).IsEqualTo(10);
            Check.That(builder.Points).IsEqualTo(0);
            Check.That(builder.Coins).IsEqualTo(5);
            Check.That(builder.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_patriarch()
        {
            var patriarch = CardFactory.CreatePatriarch();

            Check.That(patriarch).IsInstanceOf<UpgradedNoble>();
            Check.That(patriarch).InheritsFrom<Noble>();
            Check.That(patriarch.Name).IsEqualTo(CardNames.Patriarch);
            Check.That(patriarch.Price).IsEqualTo(16);
            Check.That(patriarch.Points).IsEqualTo(4);
            Check.That(patriarch.Coins).IsEqualTo(0);
            Check.That(patriarch.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_tax_collector()
        {
            var taxCollector = CardFactory.CreateTaxCollector();

            Check.That(taxCollector).IsInstanceOf<UpgradedNoble>();
            Check.That(taxCollector).InheritsFrom<Noble>();
            Check.That(taxCollector.Name).IsEqualTo(CardNames.TaxCollector);
            Check.That(taxCollector.Price).IsEqualTo(17);
            Check.That(taxCollector.Points).IsEqualTo(0);
            Check.That(taxCollector.Coins).IsEqualTo(0);
            Check.That(taxCollector.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_admiral()
        {
            var admiral = CardFactory.CreateAdmiral();

            Check.That(admiral).IsInstanceOf<UpgradedNoble>();
            Check.That(admiral).InheritsFrom<Noble>();
            Check.That(admiral.Name).IsEqualTo(CardNames.Admiral);
            Check.That(admiral.Price).IsEqualTo(18);
            Check.That(admiral.Points).IsEqualTo(3);
            Check.That(admiral.Coins).IsEqualTo(3);
            Check.That(admiral.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_foreign_minister()
        {
            var foreignMinister = CardFactory.CreateForeignMinister();

            Check.That(foreignMinister).IsInstanceOf<UpgradedNoble>();
            Check.That(foreignMinister).InheritsFrom<Noble>();
            Check.That(foreignMinister.Name).IsEqualTo(CardNames.ForeignMinister);
            Check.That(foreignMinister.Price).IsEqualTo(20);
            Check.That(foreignMinister.Points).IsEqualTo(4);
            Check.That(foreignMinister.Coins).IsEqualTo(2);
            Check.That(foreignMinister.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_tzarina()
        {
            var tzarina = CardFactory.CreateTzarina();

            Check.That(tzarina).IsInstanceOf<UpgradedNoble>();
            Check.That(tzarina).InheritsFrom<Noble>();
            Check.That(tzarina.Name).IsEqualTo(CardNames.Tzarina);
            Check.That(tzarina.Price).IsEqualTo(24);
            Check.That(tzarina.Points).IsEqualTo(6);
            Check.That(tzarina.Coins).IsEqualTo(0);
            Check.That(tzarina.IsDiscounted).IsFalse();
        }
        #endregion

        #region Upgraded Craftsmen
        [TestMethod]
        public void We_can_create_carpenter()
        {
            var carpenter = CardFactory.CreateCarpenter();

            Check.That(carpenter).IsInstanceOf<UpgradedCraftsman>();
            Check.That(carpenter).InheritsFrom<Craftsman>();
            Check.That(carpenter.Name).IsEqualTo(CardNames.Carpenter);
            Check.That(carpenter.Price).IsEqualTo(4);
            Check.That(carpenter.Points).IsEqualTo(0);
            Check.That(carpenter.Coins).IsEqualTo(3);
            Check.That(carpenter.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_goldsmith()
        {
            var goldsmith = CardFactory.CreateGoldsmith();

            Check.That(goldsmith).IsInstanceOf<UpgradedCraftsman>();
            Check.That(goldsmith).InheritsFrom<Craftsman>();
            Check.That(goldsmith.Name).IsEqualTo(CardNames.Goldsmith);
            Check.That(goldsmith.Price).IsEqualTo(6);
            Check.That(goldsmith.Points).IsEqualTo(0);
            Check.That(goldsmith.Coins).IsEqualTo(3);
            Check.That(goldsmith.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_weaver()
        {
            var weaver = CardFactory.CreateWeaver();

            Check.That(weaver).IsInstanceOf<UpgradedCraftsman>();
            Check.That(weaver).InheritsFrom<Craftsman>();
            Check.That(weaver.Name).IsEqualTo(CardNames.Weaver);
            Check.That(weaver.Price).IsEqualTo(8);
            Check.That(weaver.Points).IsEqualTo(0);
            Check.That(weaver.Coins).IsEqualTo(6);
            Check.That(weaver.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_fur_shop()
        {
            var furShop = CardFactory.CreateFurShop();

            Check.That(furShop).IsInstanceOf<UpgradedCraftsman>();
            Check.That(furShop).InheritsFrom<Craftsman>();
            Check.That(furShop.Name).IsEqualTo(CardNames.FurShop);
            Check.That(furShop.Price).IsEqualTo(10);
            Check.That(furShop.Points).IsEqualTo(2);
            Check.That(furShop.Coins).IsEqualTo(3);
            Check.That(furShop.IsDiscounted).IsFalse();
        }

        [TestMethod]
        public void We_can_create_dockyard()
        {
            var dockyard = CardFactory.CreateDockyard();

            Check.That(dockyard).IsInstanceOf<UpgradedCraftsman>();
            Check.That(dockyard).InheritsFrom<Craftsman>();
            Check.That(dockyard.Name).IsEqualTo(CardNames.Dockyard);
            Check.That(dockyard.Price).IsEqualTo(12);
            Check.That(dockyard.Points).IsEqualTo(1);
            Check.That(dockyard.Coins).IsEqualTo(6);
            Check.That(dockyard.IsDiscounted).IsFalse();
        }

        #endregion

        [TestMethod]
        public void We_can_create_the_upgrades_draw_pile()
        {
            var upgradesDrawPile = CardFactory.CreateUpgradesDrawPile();

            Check.That(upgradesDrawPile).IsInstanceOf<DrawPile>();
            Check.That(upgradesDrawPile.Count).IsEqualTo(30);
            Check.That(upgradesDrawPile.Cards.OfType<UpgradedCraftsman>()).HasSize(10);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Carpenter))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Goldsmith))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Weaver))).IsEqualTo(2);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.FurShop))).IsEqualTo(3);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Dockyard))).IsEqualTo(2);
            Check.That(upgradesDrawPile.Cards.OfType<UpgradedBuilding>()).HasSize(10);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.MariinskiyTheatre))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Bank))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.PeterhofPalace))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.SaintIsaacsCathedral))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Harbor))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.ChurchOfTheSaviorOnBlood))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.CatherinePalace))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.SmolnyCloister))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Hermitage))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.WinterPalace))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.OfType<UpgradedNoble>()).HasSize(10);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Abbot))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Herald))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.LadyInWaiting))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Senator))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Builder))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Patriarch))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.TaxCollector))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Admiral))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.ForeignMinister))).IsEqualTo(1);
            Check.That(upgradesDrawPile.Cards.Count(x => x.Name.Equals(CardNames.Tzarina))).IsEqualTo(1);
        }

        //TODO: upgrade draw pile + upgrade cards + check that upgrade cards are nobles... 
        //pioche upgrade: 30 cartes
        [TestMethod, Ignore]
        public void Potjemkin_village_is_worth_6_for_upgrade()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Mariinskiy_theatre_scores_1_coin_per_noble()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Tax_collector_scores_1_coin_per_craftsman()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Carpenter_gives_a_1_coin_discount_for_buildings()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Carpenter_can_only_upgrade_a_lumberjack_or_a_tzar()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Goldsmith_gives_a_1_coin_discount_for_nobles()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Goldsmith_can_only_upgrade_a_gold_miner_or_a_tzar()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Weaver_can_only_upgrade_a_shepherd_or_a_tzar()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Fur_shop_can_only_upgrade_a_fur_trapper_or_a_tzar()
        {
            throw new NotImplementedException();
        }

        [TestMethod, Ignore]
        public void Dockyard_can_only_upgrade_a_ship_builder_or_a_tzar()
        {
            throw new NotImplementedException();
        }


    }
}
