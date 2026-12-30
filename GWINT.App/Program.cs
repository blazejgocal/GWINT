using GWINT.Core.Enums;
using GWINT.Core.Models;

namespace GWINT.App
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Card warrior = new Card(1, "Warrior", Faction.Skellige, CardType.Unit, 6, new List<RowType> { RowType.Melee }, Ability.None, null, false);
            Card storm = new Card(2, "Storm", Faction.Neutral, CardType.Special, null, new List<RowType> { }, Ability.FogAndRain, null, false);
            Card leader = new Card(3, "Leader", Faction.Skellige, CardType.Leader, null, new List<RowType> { }, Ability.KingBran, null, false);
            Console.WriteLine(warrior.Name + " " + warrior.BaseStrength);
            Console.WriteLine(storm.Name + " " + storm.Ability);
            Console.WriteLine(leader.Name + " " + leader.Faction + " " + leader.Ability);
        }
    }
}