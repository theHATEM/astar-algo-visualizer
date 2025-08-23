# A\* Pathfinding Visualizer (C# + Raylib)

An interactive **A\*** (A-Star) pathfinding algorithm visualizer built with **C#** and **Raylib**.  
This project lets you place start/end points, draw obstacles, and then watch the A\* algorithm find the shortest path in real time.

---

## 📌 Features

- Interactive grid-based environment
- Place **start** (green) and **end** (red) points
- Draw **obstacles** (black) with the mouse
- Visualize **visited nodes** (blue) during search
- See the **final shortest path** (orange)
- Clear tiles with **right-click**
- Smooth animation with adjustable FPS

---

## 🎮 Controls

| Key / Mouse           | Action                         |
| --------------------- | ------------------------------ |
| **Left Mouse Click**  | Place start, end, or obstacles |
| **Right Mouse Click** | Clear a cell                   |
| **S**                 | Toggle placing **Start** node  |
| **E**                 | Toggle placing **End** node    |
| **SPACE**             | Run the **A\*** algorithm      |

---

## 📂 How It Works

- The grid is built using a 2D array of `Tile` objects.
- Colors indicate the state of each tile:
  - **White** → Empty
  - **Green** → Start
  - **Red** → End
  - **Black** → Obstacle
  - **Blue** → Visited during search
  - **Orange** → Final path
- The algorithm runs on a separate thread to keep rendering smooth.
- Heuristic: **Manhattan Distance**

---

## 🧠 The A\* Algorithm

A\* selects nodes to explore based on:

- **g(n)** → Cost from start node to current node
- **h(n)** → Heuristic estimate (Manhattan distance) from current to goal
- **f(n)** → Total estimated cost

Steps:

1. Start at the **start node**.
2. Expand the neighbor with the **lowest f(n)**.
3. Mark nodes visited as the algorithm progresses.
4. Stop when the **end node** is reached.
5. Reconstruct and display the shortest path.

---

## 🚀 Getting Started

### ✅ Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or newer recommended)
- [Raylib-cs](https://github.com/ChrisDill/Raylib-cs) (C# bindings for Raylib)
- IDE: Visual Studio / JetBrains Rider / VS Code

### 🔧 Installation & Run

1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR_USERNAME/a-star-raylib-visualizer.git
   cd a-star-raylib-visualizer
   ```
2. Restore dependencies and build:

```bash
 dotnet restore
 dotnet build
```

3. Run the program:

```bash
 dotnet run
```
