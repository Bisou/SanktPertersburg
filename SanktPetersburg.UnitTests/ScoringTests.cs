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
    public class ScoringTests
    {
        private readonly Scoring scoring = new Scoring();

        
        #region Craftsmen Scoring
        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_when_we_have_no_card()
        {
            var playerWithNoCard = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };

            playerWithNoCard = scoring.ProcessScoringPhase(playerWithNoCard, GamePhases.Craftsmen);

            Check.That(playerWithNoCard.Coins).IsEqualTo(4);
            Check.That(playerWithNoCard.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_cards_in_hand()
        {
            var playerWithOnlyCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateShepherd() }
            };

            playerWithOnlyCardsInHand = scoring.ProcessScoringPhase(playerWithOnlyCardsInHand, GamePhases.Craftsmen);

            Check.That(playerWithOnlyCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithOnlyCardsInHand.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_building_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateTheater(), CardFactory.CreateLibrary() },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessScoringPhase(playerWithBuildings, GamePhases.Craftsmen);

            Check.That(playerWithBuildings.Coins).IsEqualTo(4);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_nothing_for_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateJudge(), CardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessScoringPhase(playerWithNobles, GamePhases.Craftsmen);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_coins_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateShepherd() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Craftsmen);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(10);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_points_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateNewFarmer(), CardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Craftsmen);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(10);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(8);
        }

        [TestMethod]
        public void Craftsmen_scoring_earns_coins_and_points_for_upgraded_craftsmen_cards()
        {
            var playerWithUpgradedCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWeaver(), CardFactory.CreateDockyard() },
                CardsInHand = new List<Card>()
            };

            playerWithUpgradedCraftsmen = scoring.ProcessScoringPhase(playerWithUpgradedCraftsmen, GamePhases.Craftsmen);

            Check.That(playerWithUpgradedCraftsmen.Coins).IsEqualTo(16);
            Check.That(playerWithUpgradedCraftsmen.VictoryPoints).IsEqualTo(7);
        }
        
        #endregion

        #region Buildings Scoring
        [TestMethod]
        public void Buildings_scoring_earns_nothing_when_we_have_no_card()
        {
            var playerWithNoCard = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };

            playerWithNoCard = scoring.ProcessScoringPhase(playerWithNoCard, GamePhases.Buildings);

            Check.That(playerWithNoCard.Coins).IsEqualTo(4);
            Check.That(playerWithNoCard.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Buildings_scoring_earns_nothing_for_cards_in_hand()
        {
            var playerWithOnlyCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateLibrary() }
            };

            playerWithOnlyCardsInHand = scoring.ProcessScoringPhase(playerWithOnlyCardsInHand, GamePhases.Buildings);

            Check.That(playerWithOnlyCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithOnlyCardsInHand.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Buildings_scoring_earns_nothing_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateGoldMiner(), CardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Buildings);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(4);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Buildings_scoring_earns_nothing_for_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateJudge(), CardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessScoringPhase(playerWithNobles, GamePhases.Buildings);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Buildings_scoring_earns_coins_for_buildings_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMarket(), new Building{ Coins = 6, Name = "Fake Building"} },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessScoringPhase(playerWithBuildings, GamePhases.Buildings);

            Check.That(playerWithBuildings.Coins).IsEqualTo(10);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(7);
        }

        [TestMethod]
        public void Buildings_scoring_earns_points_for_buildings_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateAcademy() },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessScoringPhase(playerWithBuildings, GamePhases.Buildings);

            Check.That(playerWithBuildings.Coins).IsEqualTo(4);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(14);
        }
        
        [TestMethod]
        public void Buildings_scoring_earns_coins_and_points_for_upgraded_buildings_cards()
        {
            var playerWithUpgradedBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateBank() },
                CardsInHand = new List<Card>()
            };

            playerWithUpgradedBuildings = scoring.ProcessScoringPhase(playerWithUpgradedBuildings, GamePhases.Buildings);

            Check.That(playerWithUpgradedBuildings.Coins).IsEqualTo(9);
            Check.That(playerWithUpgradedBuildings.VictoryPoints).IsEqualTo(7);
        }
        
        [TestMethod]
        public void An_observatory_used_this_turn_does_not_score()
        {
            var playerWithObservatory = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateObservatory() },
                CardsInHand = new List<Card>()
            };
            (playerWithObservatory.Cards.Single() as Observatory).HasBeenUsed = true;

            playerWithObservatory = scoring.ProcessScoringPhase(playerWithObservatory, GamePhases.Buildings);

            Check.That(playerWithObservatory.Coins).IsEqualTo(4);
            Check.That(playerWithObservatory.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void An_observatory_unused_this_turn_does_score()
        {
            var playerWithObservatory = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateObservatory() },
                CardsInHand = new List<Card>()
            };

            playerWithObservatory = scoring.ProcessScoringPhase(playerWithObservatory, GamePhases.Buildings);

            Check.That(playerWithObservatory.Coins).IsEqualTo(4);
            Check.That(playerWithObservatory.VictoryPoints).IsEqualTo(7);
        }

        [TestMethod]
        public void Warehouse_allows_to_pay_to_score_points_during_buildings_scoring()
        {
            var playerWithWarehouse = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };

            scoring.InitializeWarehouseScoring(() => 2);

            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);

            Check.That(playerWithWarehouse.Coins).IsEqualTo(0);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(8);
        }

        [TestMethod]
        public void Warehouse_payment_can_go_up_to_5_points()
        {
            var playerWithWarehouse = new Player
            {
                Coins = 12,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };

            scoring.InitializeWarehouseScoring(() => 5);

            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);

            Check.That(playerWithWarehouse.Coins).IsEqualTo(2);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(11);
        }

        [TestMethod]
        public void Warehouse_payment_is_limited_to_5_points()
        {
            var callsToAskForCoinsToSpendInWarehouse = 0;
            var playerWithWarehouse = new Player
            {
                Coins = 14,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };
            scoring.InitializeWarehouseScoring(() =>
            {
                callsToAskForCoinsToSpendInWarehouse++;
                if (callsToAskForCoinsToSpendInWarehouse <= 1)
                {
                    return 6;
                }
                return 4;
            });
           
            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);

            Check.That(playerWithWarehouse.Coins).IsEqualTo(6);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(10);
            Check.That(callsToAskForCoinsToSpendInWarehouse).IsEqualTo(2);
        }
        
        [TestMethod]
        public void With_2_warehouses_payment_can_go_up_to_20_coins()
        {
            var playerWithWarehouse = new Player
            {
                Coins = 25,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse(), CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };

            scoring.InitializeWarehouseScoring(() => 10);

            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);
            Check.That(playerWithWarehouse.Coins).IsEqualTo(5);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(16);
        }
        
        [TestMethod]
        public void With_2_warehouses_payment_is_limited_to_20_coins()
        {
            var callsToAskForCoinsToSpendInWarehouse = 0;
            var playerWithWarehouse = new Player
            {
                Coins = 25,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse(), CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };
            scoring.InitializeWarehouseScoring(() =>
            {
                callsToAskForCoinsToSpendInWarehouse++;
                if (callsToAskForCoinsToSpendInWarehouse <= 1)
                {
                    return 11;
                }
                return 8;
            });

            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);

            Check.That(playerWithWarehouse.Coins).IsEqualTo(9);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(14);
            Check.That(callsToAskForCoinsToSpendInWarehouse).IsEqualTo(2);
        }
        
        [TestMethod]
        public void Without_enough_coins_player_cannot_use_his_warehouse()
        {
            var callsToAskForCoinsToSpendInWarehouse = 0;
            var playerWithWarehouse = new Player
            {
                Coins = 2,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWarehouse() },
                CardsInHand = new List<Card>()
            };
            scoring.InitializeWarehouseScoring(() =>
            {
                callsToAskForCoinsToSpendInWarehouse++;
                if (callsToAskForCoinsToSpendInWarehouse <= 1)
                {
                    return 4;
                }
                return 0;
            });

            playerWithWarehouse = scoring.ProcessScoringPhase(playerWithWarehouse, GamePhases.Buildings);
            Check.That(playerWithWarehouse.Coins).IsEqualTo(2);
            Check.That(playerWithWarehouse.VictoryPoints).IsEqualTo(6);
            Check.That(callsToAskForCoinsToSpendInWarehouse).IsEqualTo(2);
        }
        
        [TestMethod]
        public void Without_warehouse_player_cannot_pay_to_score_points()
        {
            var playerWithoutWarehouse = new Player
            {
                Coins = 2,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateAcademy() },
                CardsInHand = new List<Card>()
            };
            var warehouseScoringHasBeenTriggered = false;

            scoring.InitializeWarehouseScoring(() =>
            {
                warehouseScoringHasBeenTriggered = true;
                return 1;
            });

            playerWithoutWarehouse = scoring.ProcessScoringPhase(playerWithoutWarehouse, GamePhases.Buildings);

            Check.That(playerWithoutWarehouse.Coins).IsEqualTo(2);
            Check.That(playerWithoutWarehouse.VictoryPoints).IsEqualTo(13);
            Check.That(warehouseScoringHasBeenTriggered).IsFalse();
        }

        [TestMethod]
        public void Mariinskiy_theatre_scores_1_coin_per_noble()
        {
            var playerWithTheater = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMariinskiyTheatre(), CardFactory.CreateAbbot(), CardFactory.CreateAdministrator(), CardFactory.CreateBuilder(), CardFactory.CreateWriter(), CardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithTheater = scoring.ProcessScoringPhase(playerWithTheater, GamePhases.Buildings);

            Check.That(playerWithTheater.Coins).IsEqualTo(9);
            Check.That(playerWithTheater.VictoryPoints).IsEqualTo(6); 
        }

        [TestMethod]
        public void Mariinskiy_theatre_scores_coins_only_for_nobles()
        {
            var playerWithTheater = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMariinskiyTheatre(), CardFactory.CreateLumberjack(), CardFactory.CreateWeaver(), CardFactory.CreatePotjemkinVillage() },
                CardsInHand = new List<Card>()
            };

            playerWithTheater = scoring.ProcessScoringPhase(playerWithTheater, GamePhases.Buildings);

            Check.That(playerWithTheater.Coins).IsEqualTo(4);
            Check.That(playerWithTheater.VictoryPoints).IsEqualTo(6); 
        }

        #endregion

        #region Nobles Scoring
        [TestMethod]
        public void Nobles_scoring_earns_nothing_when_we_have_no_card()
        {
            var playerWithNoCard = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };

            playerWithNoCard = scoring.ProcessScoringPhase(playerWithNoCard, GamePhases.Nobles);

            Check.That(playerWithNoCard.Coins).IsEqualTo(4);
            Check.That(playerWithNoCard.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Nobles_scoring_earns_nothing_for_cards_in_hand()
        {
            var playerWithOnlyCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateMistressOfCeremonies() }
            };

            playerWithOnlyCardsInHand = scoring.ProcessScoringPhase(playerWithOnlyCardsInHand, GamePhases.Nobles);

            Check.That(playerWithOnlyCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithOnlyCardsInHand.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Nobles_scoring_earns_nothing_for_craftsmen_cards()
        {
            var playerWithCraftsmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateGoldMiner(), CardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftsmen = scoring.ProcessScoringPhase(playerWithCraftsmen, GamePhases.Nobles);

            Check.That(playerWithCraftsmen.Coins).IsEqualTo(4);
            Check.That(playerWithCraftsmen.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Nobles_scoring_earns_nothing_for_buildings_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMarket(), CardFactory.CreateAcademy() },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessScoringPhase(playerWithBuildings, GamePhases.Nobles);

            Check.That(playerWithBuildings.Coins).IsEqualTo(4);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Nobles_scoring_earns_coins_for_nobles_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessScoringPhase(playerWithNobles, GamePhases.Nobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(11);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(9);
        }

        [TestMethod]
        public void Nobles_scoring_earns_points_for_nobles_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateSecretary(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessScoringPhase(playerWithNobles, GamePhases.Nobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(14);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(9);
        }

        [TestMethod]
        public void Nobles_scoring_earns_coins_and_points_for_upgraded_nobles_cards()
        {
            var playerWithUpgradedNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateAbbot(), CardFactory.CreatePatriarch() },
                CardsInHand = new List<Card>()
            };

            playerWithUpgradedNobles = scoring.ProcessScoringPhase(playerWithUpgradedNobles, GamePhases.Nobles);

            Check.That(playerWithUpgradedNobles.Coins).IsEqualTo(5);
            Check.That(playerWithUpgradedNobles.VictoryPoints).IsEqualTo(11);
        }
        
        [TestMethod]
        public void Tax_collector_scores_1_coin_per_craftsman()
        {
            var playerWithTaxCollector = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateTaxCollector(), CardFactory.CreateLumberjack(), CardFactory.CreateDockyard(), CardFactory.CreateGoldsmith(), CardFactory.CreateCarpenter(), CardFactory.CreateTzar(), CardFactory.CreateFurShop(), CardFactory.CreateFurShop(), CardFactory.CreateLumberjack() },
                CardsInHand = new List<Card>()
            };

            playerWithTaxCollector = scoring.ProcessScoringPhase(playerWithTaxCollector, GamePhases.Nobles);

            Check.That(playerWithTaxCollector.Coins).IsEqualTo(12);
            Check.That(playerWithTaxCollector.VictoryPoints).IsEqualTo(6);
        }
        
        [TestMethod]
        public void Tax_collector_scores_coins_only_for_craftsmen()
        {
            var playerWithTaxCollector = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateTaxCollector(), CardFactory.CreateWriter(), CardFactory.CreateAcademy(), CardFactory.CreateBank() },
                CardsInHand = new List<Card>()
            };

            playerWithTaxCollector = scoring.ProcessScoringPhase(playerWithTaxCollector, GamePhases.Nobles);

            Check.That(playerWithTaxCollector.Coins).IsEqualTo(5);
            Check.That(playerWithTaxCollector.VictoryPoints).IsEqualTo(6);
        }
        #endregion

        #region Final Scoring
        
        [TestMethod]
        public void Final_scoring_earns_nothing_for_craftmen_cards()
        {
            var playerWithCraftmen = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateNewFarmer() },
                CardsInHand = new List<Card>()
            };

            playerWithCraftmen = scoring.ProcessFinalScoringPhase(playerWithCraftmen);

            Check.That(playerWithCraftmen.Coins).IsEqualTo(4);
            Check.That(playerWithCraftmen.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Final_scoring_earns_nothing_for_buildings_cards()
        {
            var playerWithBuildings = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateAcademy(), CardFactory.CreateMarket() },
                CardsInHand = new List<Card>()
            };

            playerWithBuildings = scoring.ProcessFinalScoringPhase(playerWithBuildings);

            Check.That(playerWithBuildings.Coins).IsEqualTo(4);
            Check.That(playerWithBuildings.VictoryPoints).IsEqualTo(6);
        }

        [TestMethod]
        public void Final_scoring_earns_1_point_for_1_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(7);
        }

        [TestMethod]
        public void Final_scoring_earns_no_more_points_for_having_many_times_the_same_noble_card()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateWriter(), CardFactory.CreateWriter() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(7);
        }
        
        [TestMethod]
        public void Final_scoring_earns_3_points_for_2_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateSecretary() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(9);
        }

        [TestMethod]
        public void Final_scoring_earns_6_points_for_3_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateSecretary(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(12);
        }

        [TestMethod]
        public void Final_scoring_earns_10_points_for_4_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(16);
        }

        [TestMethod]
        public void Final_scoring_earns_15_points_for_5_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(21);
        }

        [TestMethod]
        public void Final_scoring_earns_21_points_for_6_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(27);
        }

        [TestMethod]
        public void Final_scoring_earns_28_points_for_7_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateControler(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(34);
        }

        [TestMethod]
        public void Final_scoring_earns_36_points_for_8_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateControler(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies(), CardFactory.CreateAbbot() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(42);
        }

        [TestMethod]
        public void Final_scoring_earns_45_points_for_9_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateControler(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies(), CardFactory.CreateAbbot(), CardFactory.CreateHerald() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(51);
        }

        [TestMethod]
        public void Final_scoring_earns_55_points_for_10_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateControler(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies(), CardFactory.CreateAbbot(), CardFactory.CreateHerald(), CardFactory.CreateAdmiral() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(61);
        }
        
        [TestMethod]
        public void Final_scoring_earns_55_points_for_11_different_noble_cards()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateWriter(), CardFactory.CreateAdministrator(), CardFactory.CreateSecretary(), CardFactory.CreateWarehouseManager(), CardFactory.CreateControler(), CardFactory.CreateJudge(), CardFactory.CreateMistressOfCeremonies(), CardFactory.CreateAbbot(), CardFactory.CreateHerald(), CardFactory.CreateAdmiral(), CardFactory.CreateForeignMinister() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(61);
        }
        
        [TestMethod]
        public void Final_scoring_earns_no_coins()
        {
            var playerWithNobles = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card> { CardFactory.CreateMistressOfCeremonies() },
                CardsInHand = new List<Card>()
            };

            playerWithNobles = scoring.ProcessFinalScoringPhase(playerWithNobles);

            Check.That(playerWithNobles.Coins).IsEqualTo(4);
            Check.That(playerWithNobles.VictoryPoints).IsEqualTo(7);
        }

        [TestMethod]
        public void Final_scoring_earns_1_point_for_every_10_coins()
        {
            var playerWithCoins = new Player
            {
                Coins = 24,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card>()
            };

            playerWithCoins = scoring.ProcessFinalScoringPhase(playerWithCoins);

            Check.That(playerWithCoins.Coins).IsEqualTo(4);
            Check.That(playerWithCoins.VictoryPoints).IsEqualTo(8);
        }

        [TestMethod]
        public void Final_scoring_removes_5_points_per_card_in_hand()
        {
            var playerWithCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 25,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateMarket(), CardFactory.CreateSecretary() }
            };

            playerWithCardsInHand = scoring.ProcessFinalScoringPhase(playerWithCardsInHand);

            Check.That(playerWithCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithCardsInHand.VictoryPoints).IsEqualTo(10);
        }

        [TestMethod]
        public void Final_score_cannot_be_negative()
        {
            var playerWithCardsInHand = new Player
            {
                Coins = 4,
                VictoryPoints = 6,
                Cards = new List<Card>(),
                CardsInHand = new List<Card> { CardFactory.CreateLumberjack(), CardFactory.CreateMarket() }
            };

            playerWithCardsInHand = scoring.ProcessFinalScoringPhase(playerWithCardsInHand);

            Check.That(playerWithCardsInHand.Coins).IsEqualTo(4);
            Check.That(playerWithCardsInHand.VictoryPoints).IsEqualTo(0);
        }

        #endregion

    }
}
