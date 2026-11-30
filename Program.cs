using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace space_mission_simulator
{
    class space_mission_simulator
    {
        class SpaceMissionSimulator
        {
            static void Main()
            {
                // ---------- Resources ----------
                int day = 1;
                int credits = 100;
                int fuel = 60;
                int oxygen = 70;
                int energy = 65;
                int health = 100;
                int score = 0;
                int minerals = 0;               
                int mercuryMineralsTotal = 0;   

                // ---------- Mission state ----------
                int location = 0;               
                bool mercuryExplored = false;
                bool marsExplored = false;
                bool europaExplored = false;
                bool mercuryCollectedToday = false;
                bool marsCollectedToday = false;
                bool europaCollectedToday = false;
                bool lastFieldOpWasExploration = false; 
                bool lifelineUsed = false;
                bool gameRunning = true;

                // ================= OUTER GAME LOOP (Managed by Days) =================
                while (gameRunning)
                {
                    int fieldOperations = 0;
                    bool endDayRequested = false;

                    // ================= INNER ACTION LOOP (Managed per Day) =================
                    while (gameRunning && !endDayRequested)
                    {
                        // ---------- Display menu ----------
                        string locationName = "";
                        switch (location)
                        {
                            case 0: locationName = "Space Station"; break;
                            case 1: locationName = "Mercury"; break;
                            case 2: locationName = "Mars"; break;
                            case 3: locationName = "Europa"; break;
                        }

                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("========== SPACE MISSION SIMULATOR ==========");

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Day: " + day);
                        Console.WriteLine("Current Location: " + locationName);
                        Console.WriteLine("Credits: " + credits + " C");

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Fuel: " + fuel + " / 100");
                        Console.WriteLine("Oxygen: " + oxygen + " / 100");
                        Console.WriteLine("Energy: " + energy + " / 100");
                        Console.WriteLine("Health: " + health + " / 100");

                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("Mission Score: " + score);
                        Console.WriteLine("Inventory: " + minerals + " Minerals");

                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine();
                        Console.WriteLine("1. Travel to a Planet");
                        Console.WriteLine("2. Explore the Planet");
                        Console.WriteLine("3. Collect Minerals");
                        Console.WriteLine("4. Supply Station");
                        Console.WriteLine("5. Display Mission Status");
                        Console.WriteLine("6. End of the Day");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("7. Quit Mission");

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine();
                        Console.Write("Enter your choice: ");
                        Console.ResetColor();

                        int choice;
                        if (!int.TryParse(Console.ReadLine(), out choice))
                        {
                            Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
                            continue;
                        }

                        switch (choice)
                        {
                            // ================= TRAVEL =================
                            case 1:
                                Console.Write("Select destination (1: Mercury, 2: Mars, 3: Europa): ");
                                int destination;
                                if (!int.TryParse(Console.ReadLine(), out destination) || destination < 1 || destination > 3)
                                {
                                    Console.WriteLine("Invalid destination! Travel is cancelled.");
                                    break;
                                }

                                if (destination == location)
                                {
                                    Console.WriteLine("Invalid operation! You are already on this planet.");
                                    break;
                                }

                                // Europa unlock check
                                if (destination == 3)
                                {
                                    bool unlocked = mercuryExplored && mercuryMineralsTotal >= 4 && marsExplored;
                                    if (!unlocked)
                                    {
                                        Console.WriteLine("Europa is currently locked!");
                                        Console.WriteLine("Missing requirements:");
                                        if (!mercuryExplored)
                                            Console.WriteLine("- Complete Mercury exploration.");
                                        if (mercuryMineralsTotal < 4)
                                            Console.WriteLine("- Collect at least 4 minerals from Mercury. (Current: " + mercuryMineralsTotal + ")");
                                        if (!marsExplored)
                                            Console.WriteLine("- Complete Mars exploration.");
                                        Console.WriteLine("Travel is cancelled.");
                                        break;
                                    }
                                }

                                int travelFuel = 0, travelOxygen = 0;
                                string destName = "";
                                switch (destination)
                                {
                                    case 1: travelFuel = 10; travelOxygen = 8; destName = "Mercury"; break;
                                    case 2: travelFuel = 15; travelOxygen = 12; destName = "Mars"; break;
                                    case 3: travelFuel = 20; travelOxygen = 16; destName = "Europa"; break;
                                }

                                if (fuel < travelFuel || oxygen < travelOxygen)
                                {
                                    Console.WriteLine("Not enough resources to travel to " + destName + "!");
                                    Console.WriteLine("Required: Fuel " + travelFuel + ", Oxygen " + travelOxygen
                                                        + ". Available: Fuel " + fuel + ", Oxygen " + oxygen + ".");
                                    Console.WriteLine("Travel is cancelled.");
                                    break;
                                }

                                fuel -= travelFuel;
                                oxygen -= travelOxygen;
                                location = destination;
                                Console.WriteLine("Travel successful! Welcome to " + destName + ".");
                                Console.WriteLine("Fuel consumed: " + travelFuel + ". Remaining: " + fuel);
                                Console.WriteLine("Oxygen consumed: " + travelOxygen + ". Remaining: " + oxygen);

                                // Lifeline check
                                if (oxygen > 0 && oxygen <= 15 && !lifelineUsed)
                                {
                                    oxygen += 20;
                                    if (oxygen > 100) oxygen = 100;
                                    lifelineUsed = true;
                                    Console.WriteLine("LIFELINE ACTIVATED! Oxygen is critically low. +20 free oxygen granted. Oxygen: " + oxygen);
                                }
                                break;

                            // ================= EXPLORE =================
                            case 2:
                                if (location == 0)
                                {
                                    Console.WriteLine("You must be on a planet to explore. Exploration failed.");
                                    break;
                                }

                                bool alreadyExplored = false;
                                int minHealth = 0, exploreEnergy = 0, healthLoss = 0, exploreCredits = 0, explorePoints = 0;
                                switch (location)
                                {
                                    case 1:
                                        alreadyExplored = mercuryExplored;
                                        minHealth = 31; exploreEnergy = 12; healthLoss = 5; exploreCredits = 15; explorePoints = 10;
                                        break;
                                    case 2:
                                        alreadyExplored = marsExplored;
                                        minHealth = 50; exploreEnergy = 18; healthLoss = 10; exploreCredits = 25; explorePoints = 20;
                                        break;
                                    case 3:
                                        alreadyExplored = europaExplored;
                                        minHealth = 60; exploreEnergy = 25; healthLoss = 15; exploreCredits = 40; explorePoints = 30;
                                        break;
                                }

                                if (alreadyExplored)
                                {
                                    Console.WriteLine("This planet has already been explored. Exploration failed.");
                                    break;
                                }
                                if (health < minHealth)
                                {
                                    Console.WriteLine("WARNING: Spaceship health is too low! Minimum required: " + minHealth
                                                        + " (Current: " + health + "). Please repair your spaceship at the Supply Station.");
                                    Console.WriteLine("Exploration is cancelled.");
                                    break;
                                }
                                if (energy < exploreEnergy)
                                {
                                    Console.WriteLine("Not enough energy to explore! Required: " + exploreEnergy + " (Current: " + energy + ").");
                                    Console.WriteLine("Exploration is cancelled.");
                                    break;
                                }

                                // Successful exploration
                                energy -= exploreEnergy;
                                health -= healthLoss;
                                credits += exploreCredits;
                                score += explorePoints;
                                switch (location)
                                {
                                    case 1: mercuryExplored = true; break;
                                    case 2: marsExplored = true; break;
                                    case 3: europaExplored = true; break;
                                }
                                Console.WriteLine("Exploration successful!");
                                Console.WriteLine("Energy consumed: " + exploreEnergy + ". Remaining: " + energy);
                                Console.WriteLine("Spaceship health lost: " + healthLoss + ". Remaining: " + health);
                                Console.WriteLine("Earned " + exploreCredits + " Credits and " + explorePoints + " Points.");

                                // Consecutive exploration bonus (same day only; flag is reset at end of day)
                                if (lastFieldOpWasExploration)
                                {
                                    score += 10;
                                    Console.WriteLine("Consecutive Exploration Bonus! +10 Mission Points");
                                }
                                lastFieldOpWasExploration = true;
                                fieldOperations++;
                                Console.WriteLine("Current successful field operations: " + fieldOperations);

                                // Final bonus check
                                if (mercuryExplored && marsExplored && europaExplored)
                                {
                                    score += 50;
                                    Console.WriteLine("*** ALL PLANETS EXPLORED! FINAL BONUS: +50 POINTS ***");
                                    Console.WriteLine("MISSION ACCOMPLISHED!");
                                    Console.WriteLine("Final Mission Score: " + score);
                                    Console.WriteLine("Thank you for playing Space Mission Simulator!");
                                    gameRunning = false;
                                    break;
                                }

                                if (fieldOperations >= 5) endDayRequested = true;
                                break;

                            // ================= COLLECT MINERALS =================
                            case 3:
                                if (location == 0)
                                {
                                    Console.WriteLine("You must be on a planet to collect minerals. Collection failed.");
                                    break;
                                }

                                bool explored = false, collectedToday = false;
                                int collectEnergy = 0, mineralsGained = 0;
                                string planetName = "";
                                switch (location)
                                {
                                    case 1:
                                        explored = mercuryExplored; collectedToday = mercuryCollectedToday;
                                        collectEnergy = 8; mineralsGained = 2; planetName = "Mercury";
                                        break;
                                    case 2:
                                        explored = marsExplored; collectedToday = marsCollectedToday;
                                        collectEnergy = 10; mineralsGained = 3; planetName = "Mars";
                                        break;
                                    case 3:
                                        explored = europaExplored; collectedToday = europaCollectedToday;
                                        collectEnergy = 12; mineralsGained = 4; planetName = "Europa";
                                        break;
                                }

                                if (!explored)
                                {
                                    Console.WriteLine("You must explore " + planetName + " before collecting minerals. Collection failed.");
                                    break;
                                }
                                if (collectedToday)
                                {
                                    Console.WriteLine("You have already collected minerals from " + planetName + " today. Collection failed.");
                                    break;
                                }
                                if (energy < collectEnergy)
                                {
                                    Console.WriteLine("Not enough energy to collect minerals! Required: " + collectEnergy + " (Current: " + energy + ").");
                                    break;
                                }

                                energy -= collectEnergy;
                                minerals += mineralsGained;
                                switch (location)
                                {
                                    case 1: mercuryCollectedToday = true; mercuryMineralsTotal += mineralsGained; break;
                                    case 2: marsCollectedToday = true; break;
                                    case 3: europaCollectedToday = true; break;
                                }
                                lastFieldOpWasExploration = false;
                                fieldOperations++;
                                Console.WriteLine("Mineral collection successful!");
                                Console.WriteLine("Energy consumed: " + collectEnergy + ". Remaining: " + energy);
                                Console.WriteLine("Collected " + mineralsGained + " minerals from " + planetName + ".");
                                Console.WriteLine("Current successful field operations: " + fieldOperations);

                                if (fieldOperations >= 5) endDayRequested = true;
                                break;

                            // ================= SUPPLY STATION =================
                            case 4:
                                Console.WriteLine("--- SUPPLY STATION ---");
                                Console.WriteLine("1. Buy Fuel (5 fuel for 12 C)");
                                Console.WriteLine("2. Buy Oxygen (5 oxygen for 10 C)");
                                Console.WriteLine("3. Recharge Energy (20 energy for 10 C)");
                                Console.WriteLine("4. Repair Spaceship (20 health for 15 C)");
                                Console.WriteLine("5. Sell All Minerals (6 C per mineral)");
                                Console.WriteLine("6. Return to Main Menu");

                                int supplyChoice = 0;
                                do
                                {
                                    Console.WriteLine();
                                    Console.Write("Enter your choice: ");
                                    if (!int.TryParse(Console.ReadLine(), out supplyChoice))
                                    {
                                        Console.WriteLine("Invalid input! Please enter a number between 1 and 6.");
                                        supplyChoice = 0;
                                        continue;
                                    }

                                    switch (supplyChoice)
                                    {
                                        case 1:
                                            if (fuel >= 100) Console.WriteLine("Fuel tank is already full.");
                                            else if (credits < 12) Console.WriteLine("Not enough credits! Need 12 C, have " + credits + " C.");
                                            else
                                            {
                                                credits -= 12;
                                                fuel += 5;
                                                if (fuel > 100) fuel = 100;
                                                Console.WriteLine("Purchased 5 Fuel.");
                                                Console.WriteLine("Current Credits: " + credits + " C. Current Fuel: " + fuel + ".");
                                            }
                                            break;
                                        case 2:
                                            if (oxygen >= 100) Console.WriteLine("Oxygen tank is already full.");
                                            else if (credits < 10) Console.WriteLine("Not enough credits! Need 10 C, have " + credits + " C.");
                                            else
                                            {
                                                credits -= 10;
                                                oxygen += 5;
                                                if (oxygen > 100) oxygen = 100;
                                                Console.WriteLine("Purchased 5 Oxygen.");
                                                Console.WriteLine("Current Credits: " + credits + " C. Current Oxygen: " + oxygen + ".");
                                            }
                                            break;
                                        case 3:
                                            if (energy >= 100) Console.WriteLine("Energy is already full.");
                                            else if (credits < 10) Console.WriteLine("Not enough credits! Need 10 C, have " + credits + " C.");
                                            else
                                            {
                                                credits -= 10;
                                                energy += 20;
                                                if (energy > 100) energy = 100;
                                                Console.WriteLine("Recharged 20 Energy.");
                                                Console.WriteLine("Current Credits: " + credits + " C. Current Energy: " + energy + ".");
                                            }
                                            break;
                                        case 4:
                                            if (health >= 100) Console.WriteLine("Spaceship health is already full.");
                                            else if (credits < 15) Console.WriteLine("Not enough credits! Need 15 C, have " + credits + " C.");
                                            else
                                            {
                                                credits -= 15;
                                                health += 20;
                                                if (health > 100) health = 100;
                                                Console.WriteLine("Repaired 20 Health.");
                                                Console.WriteLine("Current Credits: " + credits + " C. Current Health: " + health + ".");
                                            }
                                            break;
                                        case 5:
                                            if (minerals == 0) Console.WriteLine("You have no minerals to sell.");
                                            else
                                            {
                                                int earned = minerals * 6;
                                                credits += earned;
                                                Console.WriteLine("Sold " + minerals + " minerals for " + earned + " C.");
                                                minerals = 0;
                                                Console.WriteLine("Current Credits: " + credits + " C.");
                                            }
                                            break;
                                        case 6:
                                            Console.WriteLine("Returning to main menu...");
                                            break;
                                        default:
                                            Console.WriteLine("Invalid choice! Please select 1-6.");
                                            break;
                                    }
                                } while (supplyChoice != 6);
                                break;

                            // ================= STATUS =================
                            case 5:
                                Console.WriteLine("--- MISSION STATUS ---");

                                if (mercuryExplored)
                                    Console.WriteLine("Mercury explored: Yes (Total minerals collected: " + mercuryMineralsTotal + ")");
                                else
                                    Console.WriteLine("Mercury explored: No (Total minerals collected: " + mercuryMineralsTotal + ")");

                                if (marsExplored)
                                    Console.WriteLine("Mars explored: Yes");
                                else
                                    Console.WriteLine("Mars explored: No");

                                if (europaExplored)
                                    Console.WriteLine("Europa explored: Yes");
                                else
                                    Console.WriteLine("Europa explored: No");

                                Console.WriteLine("Field operations today: " + fieldOperations);
                                break;

                            // ================= END OF DAY =================
                            case 6:
                                if (fieldOperations < 2)
                                {
                                    Console.WriteLine("You cannot end the day yet! At least 2 successful field operations are required. (Current: "
                                                        + fieldOperations + ")");
                                }
                                else
                                {
                                    endDayRequested = true;
                                }
                                break;

                            // ================= QUIT =================
                            case 7:
                                Console.WriteLine("You quit the mission.");
                                Console.WriteLine("Final Mission Score: " + score);
                                Console.WriteLine("Thank you for playing Space Mission Simulator!");
                                gameRunning = false;
                                break;

                            default:
                                Console.WriteLine("Invalid choice! Please select a number between 1 and 7.");
                                break;
                        }

                        // ---------- Global game-over check after actions ----------
                        // Only runs while the mission is still active (not after a quit or a win)
                        if (gameRunning && (oxygen <= 0 || health <= 0))
                        {
                            Console.WriteLine("CRITICAL FAILURE! Oxygen or spaceship health reached 0. Mission failed.");
                            Console.WriteLine("Final Mission Score: " + score);
                            gameRunning = false;
                        }

                        if (gameRunning && !endDayRequested)
                        {
                            Console.WriteLine("-----------------------------------------------------------------------------------");
                        }
                    }

                    // ================= END OF DAY PROCESSING =================
                    if (gameRunning && endDayRequested)
                    {
                        Console.WriteLine("It is the end of the day!");
                        oxygen -= 5;
                        Console.WriteLine("5 Oxygen consumed. Remaining: " + oxygen);

                        if (oxygen <= 0)
                        {
                            Console.WriteLine("CRITICAL FAILURE! Life support has failed. Mission failed.");
                            Console.WriteLine("Final Mission Score: " + score);
                            gameRunning = false;
                        }
                        else
                        {
                            energy += 15;
                            if (energy > 100) energy = 100;
                            Console.WriteLine("15 Energy restored. Remaining: " + energy);

                            if (oxygen <= 15 && !lifelineUsed)
                            {
                                oxygen += 20;
                                if (oxygen > 100) oxygen = 100;
                                lifelineUsed = true;
                                Console.WriteLine("LIFELINE ACTIVATED! Oxygen is critically low. +20 free oxygen granted. Oxygen: " + oxygen);
                            }

                            // Reset daily state
                            mercuryCollectedToday = false;
                            marsCollectedToday = false;
                            europaCollectedToday = false;
                            lastFieldOpWasExploration = false; // FIX: streak must not carry over to the next day
                            day++;
                            Console.WriteLine("===================================================================================");
                        }
                    }
                }
            }
        }
    }
}
