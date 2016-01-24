using SanktPetersburg.Core.Cards;

namespace SanktPetersburg.Core
{
    internal static class CardFactory
    {
        #region Craftsmen
        internal static Card CreateLumberjack()
        {
            return new Craftsman
            {
                Price = 3,
                Points = 0,
                Coins = 3,
                Name = Names.Lumberjack
            };
        }

        internal static Card CreateGoldMiner()
        {
            return new Craftsman
            {
                Price = 4,
                Points = 0,
                Coins = 3,
                Name = Names.GoldMiner
            };
        }

        internal static Card CreateShepherd()
        {
            return new Craftsman
            {
                Price = 5,
                Points = 0,
                Coins = 3,
                Name = Names.Shepherd
            };
        }

        internal static Card CreateFurTrapper()
        {
            return new Craftsman
            {
                Price = 6,
                Points = 0,
                Coins = 3,
                Name = Names.FurTrapper
            };
        }

        internal static Card CreateShipBuilder()
        {
            return new Craftsman
            {
                Price = 7,
                Points = 0,
                Coins = 3,
                Name = Names.ShipBuilder
            };
        }

        internal static Card CreateNewFarmer()
        {
            return new Craftsman
            {
                Price = 9,
                Points = 1,
                Coins = 3,
                Name = Names.NewFarmer
            };
        }

        internal static Card CreateTzar()
        {
            return new Craftsman
            {
                Price = 8,
                Points = 0,
                Coins = 3,
                Name = Names.Tzar
            };
        }

        internal static DrawPile CreateCraftsmenDrawPile()
        {
            var drawPile = new DrawPile();
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateLumberjack());
            }
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateGoldMiner());
            }
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateShepherd());
            }
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateFurTrapper());
            }
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateShipBuilder());
            }
            drawPile.AddCard(CreateTzar());
            return drawPile;
        }
        #endregion

        #region Buildings
        internal static Card CreateMarket()
        {
            return new Building
            {
                Price = 5,
                Points = 1,
                Coins = 0,
                Name = Names.Market
            };
        }

        internal static Card CreateCustoms()
        {
            return new Building
            {
                Price = 8,
                Points = 2,
                Coins = 0,
                Name = Names.Customs
            };
        }

        internal static Card CreateFirehouse()
        {
            return new Building
            {
                Price = 11,
                Points = 3,
                Coins = 0,
                Name = Names.Firehouse
            };
        }

        internal static Card CreateHospital()
        {
            return new Building
            {
                Price = 14,
                Points = 4,
                Coins = 0,
                Name = Names.Hospital
            };
        }

        internal static Card CreateLibrary()
        {
            return new Building
            {
                Price = 17,
                Points = 5,
                Coins = 0,
                Name = Names.Library
            };
        }

        internal static Card CreateTheater()
        {
            return new Building
            {
                Price = 20,
                Points = 6,
                Coins = 0,
                Name = Names.Theater
            };
        }

        internal static Card CreateAcademy()
        {
            return new Building
            {
                Price = 23,
                Points = 7,
                Coins = 0,
                Name = Names.Academy
            };
        }

        internal static Card CreatePotjemkinVillage()
        {
            return new PotjemkinVillage
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = Names.PotjemkinVillage
            };
        }

        internal static Card CreateInn()
        {
            return new Building
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = Names.Inn
            };
        }

        internal static Card CreateWarehouse()
        {
            return new Warehouse
            {
                Price = 1,
                Points = 0,
                Coins = 0,
                Name = Names.Warehouse
            };
        }

        internal static Observatory CreateObservatory()
        {
            return new Observatory
            {
                Price = 6,
                Points = 1,
                Coins = 0,
                Name = Names.Observatory
            };
        }

        internal static DrawPile CreateBuildingsDrawPile()
        {
            var drawPile = new DrawPile();
            for (var i = 0; i < 5; i++)
            {
                drawPile.AddCard(CreateMarket());
            }
            for (var i = 0; i < 5; i++)
            {
                drawPile.AddCard(CreateCustoms());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateFirehouse());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateHospital());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateLibrary());
            }
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateTheater());
            }
            drawPile.AddCard(CreateAcademy());
            drawPile.AddCard(CreatePotjemkinVillage());
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateWarehouse());
            }
            drawPile.AddCard(CreateInn());
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateObservatory());
            }
            return drawPile;
        }
        #endregion

        #region Nobles
        internal static Card CreateWriter()
        {
            return new Noble
            {
                Price = 4,
                Points = 0,
                Coins = 1,
                Name = Names.Writer
            };
        }

        internal static Card CreateAdministrator()
        {
            return new Noble
            {
                Price = 7,
                Points = 0,
                Coins = 2,
                Name = Names.Administrator
            };
        }

        internal static Card CreateWarehouseManager()
        {
            return new Noble
            {
                Price = 10,
                Points = 0,
                Coins = 3,
                Name = Names.WarehouseManager
            };
        }

        internal static Card CreateSecretary()
        {
            return new Noble
            {
                Price = 12,
                Points = 0,
                Coins = 4,
                Name = Names.Secretary
            };
        }

        internal static Card CreateControler()
        {
            return new Noble
            {
                Price = 14,
                Points = 1,
                Coins = 4,
                Name = Names.Controller
            };
        }

        internal static Card CreateJudge()
        {
            return new Noble
            {
                Price = 16,
                Points = 2,
                Coins = 5,
                Name = Names.Judge
            };
        }

        internal static Card CreateMistressOfCeremonies()
        {
            return new Noble
            {
                Price = 18,
                Points = 3,
                Coins = 6,
                Name = Names.MistressOfCeremonies
            };
        }

        internal static DrawPile CreateNoblesDrawPile()
        {
            var drawPile = new DrawPile();
            for (var i = 0; i < 6; i++)
            {
                drawPile.AddCard(CreateWriter());
            }
            for (var i = 0; i < 5; i++)
            {
                drawPile.AddCard(CreateAdministrator());
            }
            for (var i = 0; i < 5; i++)
            {
                drawPile.AddCard(CreateWarehouseManager());
            }
            for (var i = 0; i < 4; i++)
            {
                drawPile.AddCard(CreateSecretary());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateControler());
            }
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateJudge());
            }
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateMistressOfCeremonies());
            }
            return drawPile;
        }
        #endregion

        #region Upgraded Craftsmen
        internal static Card CreateCarpenter()
        {
            return new Carpenter
            {
                Price = 4,
                Points = 0,
                Coins = 3,
                Name = Names.Carpenter
            };
        }

        internal static Card CreateGoldsmith()
        {
            return new Goldsmith
            {
                Price = 6,
                Points = 0,
                Coins = 3,
                Name = Names.Goldsmith
            };
        }

        internal static Card CreateWeaver()
        {
            return new Weaver
            {
                Price = 8,
                Points = 0,
                Coins = 6,
                Name = Names.Weaver
            };
        }

        internal static Card CreateFurShop()
        {
            return new FurShop
            {
                Price = 10,
                Points = 2,
                Coins = 3,
                Name = Names.FurShop
            };
        }

        internal static Card CreateDockyard()
        {
            return new Dockyard
            {
                Price = 12,
                Points = 1,
                Coins = 6,
                Name = Names.Dockyard
            };
        }
        #endregion
        
        #region Upgraded Buildings
        internal static Card CreateMariinskiyTheatre()
        {
            return new MariinskiyTheatre
            {
                Price = 10,
                Points = 0,
                Coins = 0,
                Name = Names.MariinskiyTheatre
            };
        }

        internal static Card CreateBank()
        {
            return new UpgradedBuilding
            {
                Price = 13,
                Points = 1,
                Coins = 5,
                Name = Names.Bank
            };
        }

        internal static Card CreatePeterhofPalace()
        {
            return new UpgradedBuilding
            {
                Price = 14,
                Points = 2,
                Coins = 4,
                Name = Names.PeterhofPalace
            };
        }

        internal static Card CreateSaintIsaacsCathedral()
        {
            return new UpgradedBuilding
            {
                Price = 15,
                Points = 3,
                Coins = 3,
                Name = Names.SaintIsaacsCathedral
            };
        }

        internal static Card CreateHarbor()
        {
            return new UpgradedBuilding
            {
                Price = 16,
                Points = 2,
                Coins = 5,
                Name = Names.Harbor
            };
        }

        internal static Card CreateChurchOfTheSaviorOnBlood()
        {
            return new UpgradedBuilding
            {
                Price = 16,
                Points = 4,
                Coins = 2,
                Name = Names.ChurchOfTheSaviorOnBlood
            };
        }

        internal static Card CreateCatherinePalace()
        {
            return new UpgradedBuilding
            {
                Price = 17,
                Points = 5,
                Coins = 1,
                Name = Names.CatherinePalace
            };
        }

        internal static Card CreateSmolnyCloister()
        {
            return new UpgradedBuilding
            {
                Price = 17,
                Points = 3,
                Coins = 4,
                Name = Names.SmolnyCloister
            };
        }

        internal static Card CreateHermitage()
        {
            return new UpgradedBuilding
            {
                Price = 18,
                Points = 4,
                Coins = 3,
                Name = Names.Hermitage
            };
        }

        internal static Card CreateWinterPalace()
        {
            return new UpgradedBuilding
            {
                Price = 19,
                Points = 5,
                Coins = 2,
                Name = Names.WinterPalace
            };
        }
        #endregion

        #region Upgraded Nobles
        internal static Card CreateAbbot()
        {
            return new UpgradedNoble
            {
                Price = 6,
                Points = 1,
                Coins = 1,
                Name = Names.Abbot
            };
        }

        internal static Card CreateHerald()
        {
            return new UpgradedNoble
            {
                Price = 8,
                Points = 0,
                Coins = 4,
                Name = Names.Herald
            };
        }

        internal static Card CreateLadyInWaiting()
        {
            return new UpgradedNoble
            {
                Price = 8,
                Points = 2,
                Coins = 0,
                Name = Names.LadyInWaiting
            };
        }

        internal static Card CreateSenator()
        {
            return new UpgradedNoble
            {
                Price = 12,
                Points = 2,
                Coins = 2,
                Name = Names.Senator
            };
        }

        internal static Card CreateBuilder()
        {
            return new UpgradedNoble
            {
                Price = 10,
                Points = 0,
                Coins = 5,
                Name = Names.Builder
            };
        }

        internal static Card CreatePatriarch()
        {
            return new UpgradedNoble
            {
                Price = 16,
                Points = 4,
                Coins = 0,
                Name = Names.Patriarch
            };
        }

        internal static Card CreateTaxCollector()
        {
            return new TaxCollector
            {
                Price = 17,
                Points = 0,
                Coins = 0,
                Name = Names.TaxCollector
            };
        }

        internal static Card CreateAdmiral()
        {
            return new UpgradedNoble
            {
                Price = 18,
                Points = 3,
                Coins = 3,
                Name = Names.Admiral
            };
        }

        internal static Card CreateForeignMinister()
        {
            return new UpgradedNoble
            {
                Price = 20,
                Points = 4,
                Coins = 2,
                Name = Names.ForeignMinister
            };
        }

        internal static Card CreateTzarina()
        {
            return new UpgradedNoble
            {
                Price = 24,
                Points = 6,
                Coins = 0,
                Name = Names.Tzarina
            };
        }
        #endregion


        internal static DrawPile CreateUpgradesDrawPile()
        {
            var drawPile = new DrawPile();
            drawPile.AddCard(CreateCarpenter());
            drawPile.AddCard(CreateGoldsmith());
            for (var i = 0; i < 2; i++)
            {
                drawPile.AddCard(CreateWeaver());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateFurShop());
            }
            for (var i = 0; i < 3; i++)
            {
                drawPile.AddCard(CreateDockyard());
            }

            drawPile.AddCard(CreateMariinskiyTheatre());
            drawPile.AddCard(CreateBank());
            drawPile.AddCard(CreatePeterhofPalace());
            drawPile.AddCard(CreateSaintIsaacsCathedral());
            drawPile.AddCard(CreateHarbor());
            drawPile.AddCard(CreateChurchOfTheSaviorOnBlood());
            drawPile.AddCard(CreateCatherinePalace());
            drawPile.AddCard(CreateSmolnyCloister());
            drawPile.AddCard(CreateHermitage());
            drawPile.AddCard(CreateWinterPalace());
            
            drawPile.AddCard(CreateAbbot());
            drawPile.AddCard(CreateHerald());
            drawPile.AddCard(CreateLadyInWaiting());
            drawPile.AddCard(CreateSenator());
            drawPile.AddCard(CreateBuilder());
            drawPile.AddCard(CreatePatriarch());
            drawPile.AddCard(CreateTaxCollector());
            drawPile.AddCard(CreateAdmiral());
            drawPile.AddCard(CreateForeignMinister());
            drawPile.AddCard(CreateTzarina());

            return drawPile;
        }
    }
}
