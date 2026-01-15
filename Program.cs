/*
RPG Battle Challenge - Turn-Based Combat Simulation
Simulates a battle between a hero and a monster where each combatant takes turns
attacking until one is defeated. Demonstrates game loops, random number generation,
and turn-based game mechanics.
*/

// Initialize starting health for both combatants
// Both start with equal health (10 HP) for balanced combat
int heroHealth = 10;
int monsterHealth = 10;

// Create random number generator for damage calculation
// Will be used to generate random damage values between 1-10 for each attack
Random random = new Random();

// Main game loop - continues while both combatants are alive
// Loop exits when either heroHealth or monsterHealth drops to 0 or below
while (heroHealth > 0 && monsterHealth > 0)
{
    // ===== HERO'S TURN =====
    // Generate random damage between 1-10 (Next is exclusive of upper bound, so 1-10 inclusive)
    int damage = random.Next(1, 11);
    
    // Apply damage to monster's health
    monsterHealth -= damage;
    
    // Display the attack result with current monster health (may be negative)
    Console.WriteLine($"Hero deals {damage} damage to Monster. Monster health is now {monsterHealth}.");

    // Check if monster has been defeated (health at or below 0)
    if (monsterHealth <= 0)
    {
        Console.WriteLine("Monster has been defeated! Hero wins!");
        break; // Exit loop immediately - battle is over
    }

    // ===== MONSTER'S TURN =====
    // Generate random damage for monster's counterattack
    damage = random.Next(1, 11);
    
    // Apply damage to hero's health
    heroHealth -= damage;
    
    // Display the attack result with current hero health (may be negative)
    Console.WriteLine($"Monster deals {damage} damage to Hero. Hero health is now {heroHealth}.");

    // Check if hero has been defeated (health at or below 0)
    if (heroHealth <= 0)
    {
        Console.WriteLine("Hero has been defeated! Monster wins!");
        break; // Exit loop immediately - battle is over
    }
}