 class Player
 {
    private int healt = 100;
    public void TakeDamage(int damage) {
        if (damage > 0)
        {
            healt -= damage;
            Console.WriteLine($"Персонаж получил {damage} урона. Осталось {healt} здоровья.");
        }
    }
    public int GetHealt() {
        return healt;
    }
 }
