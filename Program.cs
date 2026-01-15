int heroHealth = 10;
int monsterHealth = 10;
Random damage = new Random();

while (heroHealth > 0 && monsterHealth > 0)
{
    damage = damage.Next(1, 11);
    monsterHealth -= damage;
    Console.WriteLine($"Hero deals {damage} damage to Monster. Monster health is now {monsterHealth}.");

    damage = damage.Next(1, 11);;
    heroHealth -= damage;
    Console.WriteLine($"Monster deals {damage} damage to Hero. Hero health is now {heroHealth}.");

    
}