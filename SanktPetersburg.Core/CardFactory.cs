using System;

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
                Name = CardNames.Lumberjack
            };
        }

        internal static Card CreateGoldMiner()
        {
            return new Craftsman
            {
                Price = 4,
                Points = 0,
                Coins = 3,
                Name = CardNames.GoldMiner
            };
        }

        internal static Card CreateShepherd()
        {
            return new Craftsman
            {
                Price = 5,
                Points = 0,
                Coins = 3,
                Name = CardNames.Shepherd
            };
        }

        internal static Card CreateFurTrapper()
        {
            return new Craftsman
            {
                Price = 6,
                Points = 0,
                Coins = 3,
                Name = CardNames.FurTrapper
            };
        }

        internal static Card CreateShipBuilder()
        {
            return new Craftsman
            {
                Price = 7,
                Points = 0,
                Coins = 3,
                Name = CardNames.ShipBuilder
            };
        }

        internal static Card CreateNewFarmer()
        {
            return new Craftsman
            {
                Price = 9,
                Points = 1,
                Coins = 3,
                Name = CardNames.NewFarmer
            };
        }

        internal static Card CreateTzar()
        {
            return new Craftsman
            {
                Price = 8,
                Points = 0,
                Coins = 3,
                Name = CardNames.Tzar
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
                Name = CardNames.Market
            };
        }

        internal static Card CreateCustoms()
        {
            return new Building
            {
                Price = 8,
                Points = 2,
                Coins = 0,
                Name = CardNames.Customs
            };
        }

        internal static Card CreateFirehouse()
        {
            return new Building
            {
                Price = 11,
                Points = 3,
                Coins = 0,
                Name = CardNames.Firehouse
            };
        }

        internal static Card CreateHospital()
        {
            return new Building
            {
                Price = 14,
                Points = 4,
                Coins = 0,
                Name = CardNames.Hospital
            };
        }

        internal static Card CreateLibrary()
        {
            return new Building
            {
                Price = 17,
                Points = 5,
                Coins = 0,
                Name = CardNames.Library
            };
        }

        internal static Card CreateTheater()
        {
            return new Building
            {
                Price = 20,
                Points = 6,
                Coins = 0,
                Name = CardNames.Theater
            };
        }

        internal static Card CreateAcademy()
        {
            return new Building
            {
                Price = 23,
                Points = 7,
                Coins = 0,
                Name = CardNames.Academy
            };
        }

        internal static Card CreatePotjemkinVillage()
        {
            return new Building
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = CardNames.PotjemkinVillage
            };
        }

        internal static Card CreateInn()
        {
            return new Building
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = CardNames.Inn
            };
        }

        internal static Card CreateWarehouse()
        {
            return new Building
            {
                Price = 1,
                Points = 0,
                Coins = 0,
                Name = CardNames.Warehouse
            };
        }

        internal static Observatory CreateObservatory()
        {
            return new Observatory
            {
                Price = 6,
                Points = 1,
                Coins = 0,
                Name = CardNames.Observatory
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
                Name = CardNames.Writer
            };
        }

        internal static Card CreateAdministrator()
        {
            return new Noble
            {
                Price = 7,
                Points = 0,
                Coins = 2,
                Name = CardNames.Administrator
            };
        }

        internal static Card CreateWarehouseManager()
        {
            return new Noble
            {
                Price = 10,
                Points = 0,
                Coins = 3,
                Name = CardNames.WarehouseManager
            };
        }

        internal static Card CreateSecretary()
        {
            return new Noble
            {
                Price = 12,
                Points = 0,
                Coins = 4,
                Name = CardNames.Secretary
            };
        }

        internal static Card CreateControler()
        {
            return new Noble
            {
                Price = 14,
                Points = 1,
                Coins = 4,
                Name = CardNames.Controller
            };
        }

        internal static Card CreateJudge()
        {
            return new Noble
            {
                Price = 16,
                Points = 2,
                Coins = 5,
                Name = CardNames.Judge
            };
        }

        internal static Card CreateMistressOfCeremonies()
        {
            return new Noble
            {
                Price = 18,
                Points = 3,
                Coins = 6,
                Name = CardNames.MistressOfCeremonies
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

        internal static Card CreateBank()
        {
            return new UpgradedBuilding
            {
                Price = 13,
                Points = 1,
                Coins = 5,
                Name = CardNames.Bank
            }; 
        }
    }
}
