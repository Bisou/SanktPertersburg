namespace SanktPetersburg.Core.Cards
{
    [Equals, ToString]
    public class Warehouse : Building
    {
        public override string NiceToString()
        {
            return string.Format("{0}, allows to buy points for 2 coins each during Building scoring (max 5 points)", base.NiceToString());
        }

        //TODO: move special scoring from scoring class to here???
        //it may bring more issues (callback initialization, behaviour when one player has both warehouses)
    }
}
