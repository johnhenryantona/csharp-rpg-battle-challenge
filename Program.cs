int heroHealth = 10;
int monsterHealth = 10;
Random damage = new Random();

while (heroHealth > 0 && monsterHealth > 0)
{
    damage = damage.Next(1, 11);
    monsterHealth -= damage;
    Console.WriteLine($"Hero deals {damage} damage to Monster. Monster health is now {monsterHealth}.");

    if (monsterHealth <= 0)
    {
        Console.WriteLine("Monster has been defeated! Hero wins!");
        break;
    }

    damage = damage.Next(1, 11);;
    heroHealth -= damage;
    Console.WriteLine($"Monster deals {damage} damage to Hero. Hero health is now {heroHealth}.");

    if (heroHealth <= 0)
    {
        Console.WriteLine("Hero has been defeated! Monster wins!");
    }
}