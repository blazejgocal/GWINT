namespace GWINT.Core.Models;

public class CardDatabase
{
    public IReadOnlyList<Card> Cards { get; }

    public CardDatabase(IReadOnlyList<Card> cards)
    {
        Cards = new List<Card>(cards).AsReadOnly();
    }
}