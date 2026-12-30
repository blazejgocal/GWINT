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
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator karty musi być większy od zera.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Nazwa karty nie może być pusta", nameof(name));
        }

        if (!Enum.IsDefined(faction))
        {
            throw new ArgumentOutOfRangeException(nameof(faction), "Nieprawidłowa frakcja karty");
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), "Nieprawidłowy typ karty");
        }

        if (!Enum.IsDefined(ability))
        {
            throw new ArgumentOutOfRangeException(nameof(ability), "Nieprawidłowa umiejętność karty");
        }

        if (type == CardType.Unit && !baseStrength.HasValue)
        {
            throw new ArgumentNullException(nameof(baseStrength), "Jednostka musi posiadać siłę bazową");
        }

        if (type == CardType.Unit && baseStrength < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(baseStrength), "Siła bazowa jednostki nie może być ujemna");
        }

        if (type != CardType.Unit && baseStrength.HasValue)
        {
            throw new ArgumentException("Tylko jednostka może posiadać siłę bazową", nameof(baseStrength));
        }

        if (allowedRows == null)
        {
            throw new ArgumentNullException(nameof(allowedRows), "Lista dozwolonych rzędów nie może być nullem");
        }

        if (type == CardType.Unit && (allowedRows.Count != 1 && allowedRows.Count != 2))
        {
            throw new ArgumentException("Jednostka musi posiadać jeden lub dwa dozwolone rzędy",  nameof(allowedRows));
        }

        if (type != CardType.Unit && allowedRows.Count > 0)
        {
            throw new ArgumentException("Tylko jednostka może posiadać dozwolone rzędy", nameof(allowedRows));
        }

        if (allowedRows.Count != allowedRows.Distinct().Count())
        {
            throw new ArgumentException("Lista dozwolonych rzędów nie może zawierać powtórzeń",  nameof(allowedRows));
        }

        if (allowedRows.Any(row => !Enum.IsDefined(row)))
        {
            throw new ArgumentException("Lista dozwolonych rzędów zawiera nieprawidłowy rząd",  nameof(allowedRows));
        }

        if (relatedCardId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(relatedCardId), "Identyfikator powiązanej karty musi być większy od zera");
        }

        if (isHero && type != CardType.Unit)
        {
            throw new ArgumentException("Tylko jednostka może być bohaterem",  nameof(isHero));
        }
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
