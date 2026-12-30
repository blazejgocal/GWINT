using GWINT.Core.Enums;

namespace GWINT.Core.Models;

public class Card
{
    public int Id { get; }
    public string Name { get; }
    public Faction Faction { get; }
    public CardType Type { get; }
    public int? BaseStrength { get; }
    public IReadOnlyList<RowType> AllowedRows { get; }
    public Ability Ability { get; }
    public int? RelatedCardId { get; }
    public bool IsHero { get; }

    public Card(int id, string name, Faction faction, CardType type, int? baseStrength,
        IReadOnlyList<RowType> allowedRows, Ability ability, int? relatedCardId, bool isHero)
    {
        Id = id;
        Name = name;
        Faction = faction;
        Type = type;
        BaseStrength = baseStrength;
        AllowedRows = new List<RowType>(allowedRows).AsReadOnly();
        Ability = ability;
        RelatedCardId = relatedCardId;
        IsHero = isHero;
    }
    
}
