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
            drawPile.AddCards(CreateLumberjack(), 6);
            drawPile.AddCards(CreateGoldMiner(), 6);
            drawPile.AddCards(CreateShepherd(), 6);
            drawPile.AddCards(CreateFurTrapper(), 6);
            drawPile.AddCards(CreateShipBuilder(), 6);
            drawPile.AddCard(CreateTzar());
            return drawPile;
        }
        #endregion

        #region Buildings
        public Card CreateMarket()
        {
            throw new NotImplementedException();
        }

        public Card CreateCustoms()
        {
            throw new NotImplementedException();
        }

        public Card CreateFirehouse()
        {
            throw new NotImplementedException();
        }

        public Card CreateHospital()
        {
            throw new NotImplementedException();
        }

        public Card CreateLibrary()
        {
            throw new NotImplementedException();
        }

        public Card CreateTheater()
        {
            throw new NotImplementedException();
        }

        public Card CreateAcademy()
        {
            throw new NotImplementedException();
        }

        public Card CreatePotjemkinVillage()
        {
            throw new NotImplementedException();
        }

        public Card CreateInn()
        {
            throw new NotImplementedException();
        }

        public Card CreateWarehouse()
        {
            throw new NotImplementedException();
        }

        public Card CreateObservatory()
        {
            throw new NotImplementedException();
        }

        public DrawPile CreateBuildingsDrawPile()
        {
            throw new NotImplementedException();
        }
        #endregion

        #region Nobles
        public Card CreateWriter()
        {
            throw new NotImplementedException();
        }

        public Card CreateAdministrator()
        {
            throw new NotImplementedException();
        }

        public Card CreateWarehouseManager()
        {
            throw new NotImplementedException();
        }

        public Card CreateSecretary()
        {
            throw new NotImplementedException();
        }

        public Card CreateControler()
        {
            throw new NotImplementedException();
        }
        public Card CreateJudge()
        {
            throw new NotImplementedException();
        }

        public Card CreateMistressOfCeremonies()
        {
            throw new NotImplementedException();
        }
        #endregion

        public DrawPile CreateNoblesDrawPile()
        {
            throw new NotImplementedException();
        }
    }
}
