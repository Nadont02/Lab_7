
class PickRandomCards
{
    static Random rnd = new Random();
    public static string[] PickSomeCards(int numberOfCards)
    {
        string[] cards = new string[numberOfCards];
        for (int i = 0; i < numberOfCards; i++) 
        {
            cards[i] = RandomValue() + " " + RandomSuit();
        }
        return cards;
    }

    private static string RandomSuit()
    {
        int value = rnd.Next(1, 5);
        if (value == 1) return "пик";
        if (value == 2) return "червей";
        if (value == 3) return "треф";
        return "бубен";
    }

    private static string RandomValue()
    {
        int value = rnd.Next(1,14);
        if (value == 1) return "Туз";
        if (value == 1) return "Валет";
        if (value == 1) return "Дама";
        if (value == 1) return "Король";
        return value.ToString();
    }
}


