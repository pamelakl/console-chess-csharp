# Console Chess (C#)

A two-player **console-based chess game** implemented in **C#**, featuring full move validation, special chess rules, and draw/checkmate detection.  
The game runs entirely in the terminal and focuses on **clean game logic, object-oriented design, and correctness** rather than UI.

---

## Features

### Core Gameplay
- Two-player turn-based chess (White vs Black)
- Board printed to the console after every move
- Simple coordinate-based input (`E2E4`)
- Automatic turn handling

### Move Validation
- Each chess piece implements its own movement rules:
  - King, Queen, Rook, Bishop, Knight, Pawn
- Prevents illegal moves:
  - Moving opponent’s pieces
  - Capturing own pieces
  - Moves that leave the king in check

### Special Chess Rules
- **Check detection**
- **Checkmate detection**
- **Castling**
  - Kingside and queenside
  - Only allowed if king/rook haven’t moved and king does not pass through check
- **En passant**
  - Tracks pawns that moved two squares
- **Pawn promotion**
  - User can promote to Queen, Rook, Bishop, or Knight

### Draw Conditions
The game automatically detects a draw in the following cases:
- **Stalemate**
- **Insufficient material**
- **50-move rule**
- **Threefold repetition**
  - Implemented using a linked list of previous board states

---

## How to Run

### Using Visual Studio
1. Open `Chess_2.sln`
2. Run the project (`Ctrl + F5` or `F5`)

### Using .NET CLI
From the project directory:
```bash
dotnet run
