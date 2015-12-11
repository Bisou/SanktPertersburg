using System;

namespace SanktPetersburg.Core
{
    public class CardFactory
    {
        #region Craftsmen
        internal Card CreateLumberjack()
        {
            return new Craftsman
            {
                Price = 3,
                Points = 0,
                Coins = 3,
                Name = CardNames.Lumberjack
            };
        }

        internal Card CreateGoldMiner()
        {
            return new Craftsman
            {
                Price = 4,
                Points = 0,
                Coins = 3,
                Name = CardNames.GoldMiner
            };
        }

        internal Card CreateShepherd()
        {
            return new Craftsman
            {
                Price = 5,
                Points = 0,
                Coins = 3,
                Name = CardNames.Shepherd
            };
        }

        internal Card CreateFurTrapper()
        {
            return new Craftsman
            {
                Price = 6,
                Points = 0,
                Coins = 3,
                Name = CardNames.FurTrapper
            };
        }

        internal Card CreateShipBuilder()
        {
            return new Craftsman
            {
                Price = 7,
                Points = 0,
                Coins = 3,
                Name = CardNames.ShipBuilder
            };
        }

        internal Card CreateNewFarmer()
        {
            return new Craftsman
            {
                Price = 9,
                Points = 1,
                Coins = 3,
                Name = CardNames.NewFarmer
            };
        }

        public Card CreateTzar()
        {
            return new Craftsman
            {
                Price = 8,
                Points = 0,
                Coins = 3,
                Name = CardNames.Tzar
            };
        }

        public DrawPile CreateCraftsmenDrawPile()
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
        public Card CreateMarket()
        {
            return new Building
            {
                Price = 5,
                Points = 1,
                Coins = 0,
                Name = CardNames.Market
            };
        }

        public Card CreateCustoms()
        {
            return new Building
            {
                Price = 8,
                Points = 2,
                Coins = 0,
                Name = CardNames.Customs
            };
        }

        public Card CreateFirehouse()
        {
            return new Building
            {
                Price = 11,
                Points = 3,
                Coins = 0,
                Name = CardNames.Firehouse
            };
        }

        public Card CreateHospital()
        {
            return new Building
            {
                Price = 14,
                Points = 4,
                Coins = 0,
                Name = CardNames.Hospital
            };
        }

        public Card CreateLibrary()
        {
            return new Building
            {
                Price = 17,
                Points = 5,
                Coins = 0,
                Name = CardNames.Library
            };
        }

        public Card CreateTheater()
        {
            return new Building
            {
                Price = 20,
                Points = 6,
                Coins = 0,
                Name = CardNames.Theater
            };
        }

        public Card CreateAcademy()
        {
            return new Building
            {
                Price = 23,
                Points = 7,
                Coins = 0,
                Name = CardNames.Academy
            };
        }

        public Card CreatePotjemkinVillage()
        {
            return new Building
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = CardNames.PotjemkinVillage
            };
        }

        public Card CreateInn()
        {
            return new Building
            {
                Price = 2,
                Points = 0,
                Coins = 0,
                Name = CardNames.Inn
            };
        }

        public Card CreateWarehouse()
        {
            return new Building
            {
                Price = 1,
                Points = 0,
                Coins = 0,
                Name = CardNames.Warehouse
            };
        }

        public Observatory CreateObservatory()
        {
            return new Observatory
            {
                Price = 6,
                Points = 1,
                Coins = 0,
                Name = CardNames.Observatory
            };
        }

        public DrawPile CreateBuildingsDrawPile()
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
        public Card CreateWriter()
        {
            return new Noble
            {
                Price = 4,
                Points = 0,
                Coins = 1,
                Name = CardNames.Writer
            };
        }

        public Card CreateAdministrator()
        {
            return new Noble
            {
                Price = 7,
                Points = 0,
                Coins = 2,
                Name = CardNames.Administrator
            };
        }

        public Card CreateWarehouseManager()
        {
            return new Noble
            {
                Price = 10,
                Points = 0,
                Coins = 3,
                Name = CardNames.WarehouseManager
            };
        }

        public Card CreateSecretary()
        {
            return new Noble
            {
                Price = 12,
                Points = 0,
                Coins = 4,
                Name = CardNames.Secretary
            };
        }

        public Card CreateControler()
        {
            return new Noble
            {
                Price = 14,
                Points = 1,
                Coins = 4,
                Name = CardNames.Controller
            };
        }

        public Card CreateJudge()
        {
            return new Noble
            {
                Price = 16,
                Points = 2,
                Coins = 5,
                Name = CardNames.Judge
            };
        }

        public Card CreateMistressOfCeremonies()
        {
            return new Noble
            {
                Price = 18,
                Points = 3,
                Coins = 6,
                Name = CardNames.MistressOfCeremonies
            };
        }

        public DrawPile CreateNoblesDrawPile()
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
    }
}
