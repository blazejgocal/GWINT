namespace GWINT.Core.Models;

public class CardDatabase
{
    public IReadOnlyList<Card> Cards { get; }

    public CardDatabase(IReadOnlyList<Card> cards)
    {
        if (cards == null)
        {
            throw new ArgumentNullException(nameof(cards), "Kolekcja ma wartość null");
        }

        if (cards.Count == 0)
        {
            throw new ArgumentException("Kolekcja kart jest pusta", nameof(cards));
        }

        if (cards.Any(card => card == null))
        {
            throw new ArgumentException("Kolekcja zawiera wartość null", nameof(cards));
        }

        if (cards.Select(card => card.Id).Distinct().Count() != cards.Count)
        {
            throw new ArgumentException("Kolekcja zawiera karty o powtarzających się identyfikatorach",  nameof(cards));
        }
        Cards = new List<Card>(cards).AsReadOnly();
    }
}