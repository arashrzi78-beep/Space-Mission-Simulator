# Space-Mission-Simulator
A text-based space exploration strategy game built in C# where you manage fuel, oxygen, energy and credits to explore Mercury, Mars and Europa.
# 🚀 Space Mission Simulator

A text-based strategy game written in **C#** (.NET console). You command a spaceship, travel between planets, manage limited resources, and try to explore every planet before you run out of oxygen or your ship falls apart.

## 🎮 How to Play

You start at the **Space Station** with:

| Resource | Starting value |
|----------|----------------|
| Credits  | 100 C |
| Fuel     | 60 / 100 |
| Oxygen   | 70 / 100 |
| Energy   | 65 / 100 |
| Health   | 100 / 100 |

### Main menu

1. **Travel to a Planet** – costs fuel and oxygen
2. **Explore the Planet** – earns credits and points, costs energy and ship health
3. **Collect Minerals** – gather minerals to sell later
4. **Supply Station** – buy supplies, repair your ship, sell minerals
5. **Display Mission Status**
6. **End of the Day**
7. **Quit Mission**

## 🪐 Planets

| Planet  | Travel cost | Explore requirements | Explore reward | Minerals per collection |
|---------|-------------|----------------------|----------------|--------------------------|
| Mercury | 10 fuel, 8 oxygen  | Health ≥ 31, 12 energy | +15 C, +10 pts | 2 (costs 8 energy) |
| Mars    | 15 fuel, 12 oxygen | Health ≥ 50, 18 energy | +25 C, +20 pts | 3 (costs 10 energy) |
| Europa  | 20 fuel, 16 oxygen | Health ≥ 60, 25 energy | +40 C, +30 pts | 4 (costs 12 energy) |

🔒 **Europa is locked** until you explore Mercury, collect at least 4 minerals there, and explore Mars.

## 📅 Daily Cycle

- You need **at least 2 successful field operations** (exploring or collecting) before you can end the day.
- The day ends automatically after **5 field operations**.
- At the end of each day: **−5 oxygen** and **+15 energy**.
- Minerals can be collected only **once per planet per day**, and only after the planet is explored.

## 🛒 Supply Station

| Item | Price |
|------|-------|
| 5 Fuel | 12 C |
| 5 Oxygen | 10 C |
| 20 Energy | 10 C |
| Repair 20 Health | 15 C |
| Sell minerals | 6 C each |

## 🏆 Scoring and Special Rules

- **Consecutive Exploration Bonus:** +10 points for exploring on back-to-back field operations in the same day.
- **Final Bonus:** +50 points when all three planets are explored. This wins the game.
- **Lifeline:** one-time emergency **+20 oxygen** when oxygen drops to 15 or below.
- **Game over:** oxygen or spaceship health reaches 0.

## ▶️ Run the Project

**Requirements:** [.NET SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/[YOUR-USERNAME]/[REPO-NAME].git
cd [REPO-NAME]
dotnet run
```

## 🧠 What I Practiced

- Nested loops and `switch` statements
- Input validation with `int.TryParse`
- Managing game state with variables and boolean flags
- Designing rules, balance and win/lose conditions
- Colored console output with `Console.ForegroundColor`

## 🔮 Future Ideas

- Random events (meteor storms, equipment failures)
- Save and load game progress
- More planets and an upgrade shop
- Refactor into classes and methods

## 👤 Author

**[YOUR NAME]** – Computer Engineering student at Dokuz Eylül University
[LinkedIn](https://www.linkedin.com/in/[YOUR-LINK])
