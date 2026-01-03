using System.Collections.Generic;
using System.ComponentModel;
using System.Net.NetworkInformation;

namespace Chess_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChessGame game = new ChessGame();
            game.play();
        }
    }
    class ChessGame
    {
        ChessPiece[][] board;
        int counter;
        int turn;
        BoardNode first;
        Input inp;

        public ChessGame()
        {
            board = new ChessPiece[8][];
            for (int i = 0; i < 8; i++)
            {
                board[i] = new ChessPiece[8];
            }
            board[0][0] = new Rook(true);
            board[0][1] = new Knight(true);
            board[0][2] = new Bishop(true);
            board[0][3] = new Queen(true);
            board[0][4] = new King(true);
            board[0][5] = new Bishop(true);
            board[0][6] = new Knight(true);
            board[0][7] = new Rook(true);
            for (int i = 0; i < 8; i++)
            {
                board[1][i] = new Pawn(true);
            }
            board[7][0] = new Rook(false);
            board[7][1] = new Knight(false);
            board[7][2] = new Bishop(false);
            board[7][3] = new Queen(false);
            board[7][4] = new King(false);
            board[7][5] = new Bishop(false);
            board[7][6] = new Knight(false);
            board[7][7] = new Rook(false);
            for (int i = 0; i < 8; i++)
            {
                board[6][i] = new Pawn(false);
            }
            this.counter = 0;
            this.turn = 1; //1 is white, 2 is black
            ChessPiece[][] duplicate = duplicateBoard();
            this.first = new BoardNode(duplicate);
            inp = new Input();
        }
        public void play()
        {   
            ChessPiece[][] duplicate = duplicateBoard();
            BoardNode last = first;
            bool end = false;
            while (!end)
            {
                print();
                duplicate = duplicateBoard();
                if (kingInDanger(duplicate, turn == 1 ? true : false))
                {
                    Console.WriteLine("Check");
                    duplicate = duplicateBoard();
                    if (canMoveToUnthreatendPosition(duplicate, turn == 1 ? true : false) | canBlockThreat(duplicate, turn == 1 ? true : false))
                    {
                        check();
                    }
                    else
                    {
                        end = true;
                        Console.WriteLine("{0} is the winner!!", turn == 1 ? "Black" : "White");
                        break;
                    }
                }
                else
                {
                    if (checkForTie())
                    {
                        end = true;
                        Console.WriteLine("A tie!");
                    }
                    else
                    {
                        searchFoNextMove();
                    }
                }
                turn = (turn == 1) ? 2 : 1;
                duplicate = duplicateBoard();
                last.setNext(duplicate);
                last = last.getNext();
            }
        }
        public void searchFoNextMove()
        {
            string input = getInput(inp);
            ChessPiece[][] duplicate = duplicateBoard();
            bool moved = movePiece(duplicate, input, turn == 1 ? true : false, true);
            while (!moved || kingInDanger(duplicate, turn == 1 ? true : false))
            {
                duplicate = duplicateBoard();
                moved = movePiece(duplicate, input, turn == 1 ? true : false, true);
                if (!moved || kingInDanger(duplicate, turn == 1 ? true : false))
                {
                    input = invalidMoveCheck();
                    duplicate = duplicateBoard();
                    moved = false;
                }
            }
            movePiece(board, input, turn == 1 ? true : false, false);
        }
        public void check()
        {
            string input = getInput(inp);
            ChessPiece[][] duplicate = duplicateBoard();
            while (kingInDanger(duplicate, turn == 1 ? true : false))
            {
                duplicate = duplicateBoard();
                movePiece(duplicate, input, turn == 1 ? true : false, true);
                if (kingInDanger(duplicate, turn == 1 ? true : false))
                {
                    input = invalidMoveCheck();
                    duplicate = duplicateBoard();
                }
            }
            movePiece(board, input, turn == 1 ? true : false, false);
            
        }
        public string getInput(Input inp)
        {

            Console.WriteLine("Enter your move");
            string input = Console.ReadLine();
            //Thread.Sleep(200);
            //Console.WriteLine(inp.input[inp.counter]);
            //string input = inp.getInput();

            input = input.Trim();
            while (!checkValidInput(input))
            {
                Console.WriteLine("Invalid move");
                Console.WriteLine("Enter your move");
                input = Console.ReadLine();
                input = input.Trim();
            }
            return input;
        }
        public string invalidMoveCheck()
        {
            string input;
            Console.WriteLine("Invalid move");
            Console.WriteLine("Enter your move");
            input = Console.ReadLine();
            input = input.Trim();
            while (!checkValidInput(input))
            {
                Console.WriteLine("Invalid move");
                Console.WriteLine("Enter your move");
                input = Console.ReadLine();
                input = input.Trim();
            }
            return input;
        }
        public bool checkForTie()
        {
            ChessPiece[][] duplicate = duplicateBoard();
            if ((!isThereValidMove(duplicate, turn == 1 ? true : false) && !kingInDanger(duplicate, turn == 1 ? true : false)) | notEnoughtInBoard(duplicate) |
                getCounter() >= 50 | isBoardRepeated3Times(first, duplicate))
            {
                return true;
            }
            return false;
        }
        public bool checkValidInput(string input)
        {
            if (input.Length != 4) { return false; }
            if (!(('A' <= input[0] & input[0] <= 'H') | ('a' <= input[0] & input[0] <= 'h'))) { return false; }
            if (!('1' <= input[1] & input[1] <= '8')) { return false; }
            if (!(('A' <= input[2] & input[2] <= 'H') | ('a' <= input[2] & input[2] <= 'h'))) { return false; }
            if (!('1' <= input[3] & input[3] <= '8')) { return false; }
            if (input[0] == input[2] & input[1] == input[3]) { return false; }
            return true;
        }
        public bool isBoardRepeated3Times(BoardNode curr, ChessPiece[][] board)
        {
            int counter = 0;
            while (curr != null)
            {
                if (Equals(board, curr.getBoard()))
                    counter++;
                if (counter == 3)
                    return true;
                curr = curr.getNext();
            }
            return false;
        }
        public ChessPiece[][] duplicateBoard()
        {
            ChessPiece[][] newBoard = new ChessPiece[8][];
            for (int i = 0; i < 8; i++)
            {
                newBoard[i] = new ChessPiece[8];
            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] == null)
                        newBoard[i][j] = null;
                    if (board[i][j] is King)
                        newBoard[i][j] = new King((King)(board[i][j]));
                    if (board[i][j] is Queen)
                        newBoard[i][j] = new Queen((Queen)(board[i][j]));
                    if (board[i][j] is Knight)
                        newBoard[i][j] = new Knight((Knight)(board[i][j]));
                    if (board[i][j] is Bishop)
                        newBoard[i][j] = new Bishop((Bishop)(board[i][j]));
                    if (board[i][j] is Rook)
                        newBoard[i][j] = new Rook((Rook)(board[i][j]));
                    if (board[i][j] is Pawn)
                        newBoard[i][j] = new Pawn((Pawn)(board[i][j]));
                }
            }
            return newBoard;
        }
        public void print()
        {
            Console.WriteLine("  A  B  C  D  E  F  G  H");
            for (int i = 7; i >= 0; i--)
            {
                Console.Write(i + 1 + " ");
                for (int j = 0; j < 8; j++)
                {
                    ChessPiece cp = board[i][j];
                    if (cp == null)
                    {
                        Console.Write("-  ");
                    }
                    else
                    {
                        Console.Write(board[i][j].getIsWhite() == true ? 'W' : 'B');
                        Console.Write(board[i][j].getSign());
                        Console.Write(" ");
                    }
                }
                Console.Write(i + 1);
                Console.WriteLine();
            }
            Console.WriteLine("  A  B  C  D  E  F  G  H");
        }
        public ChessPiece GetPiece(int i, int j)
        {
            return board[i][j];
        }
        public int getCounter()
        {
            return counter;
        }
        public void resetCounter()
        {
            this.counter = 0;
        }
        public void increaseCounter()
        {
            this.counter++;
        }
        public bool movePiece(ChessPiece[][] currBoard, string input, bool isWhite, bool dup)
        {
            Location fromLocation;
            Location toLocation;
            if ('A' <= input[0] & input[0] <= 'H')   //Parse from
                fromLocation = new Location(input[1] - 48 - 1, input[0] - 65);
            else
                fromLocation = new Location(input[1] - 48 - 1, input[0] - 97);
            if ('A' <= input[2] & input[2] <= 'H')  //Parse to
                toLocation = new Location(input[3] - 48 - 1, input[2] - 65);
            else
                toLocation = new Location(input[3] - 48 - 1, input[2] - 97);

            ChessPiece from = currBoard[fromLocation.row][fromLocation.column];
            ChessPiece to = currBoard[toLocation.row][toLocation.column];


            if (from == null || (from.getIsWhite() != isWhite) | (to != null && to.getIsWhite() == isWhite) | 
                (fromLocation.row == toLocation.row & fromLocation.column == toLocation.column))  //valid request
            {
                return false;
            }


            if (from is King && (toLocation.column == fromLocation.column + 2 & toLocation.row == fromLocation.row))   //הצרחה קטנה
                return kingsideCastling(from, currBoard, toLocation, fromLocation, isWhite);

            if (from is King  && (toLocation.column == fromLocation.column - 2 & toLocation.row == fromLocation.row))   //הצרחה גדולה
            {
                return queensideCastling(from, currBoard, toLocation, fromLocation, isWhite);
            }

            bool valid = from.isValidMove(fromLocation, toLocation, currBoard);
            if (!valid)
            {
                return false;
            }
            if (currBoard[fromLocation.row][fromLocation.column] is Pawn & (Math.Abs(toLocation.row - fromLocation.row) == 1 
                & Math.Abs(toLocation.column - fromLocation.column) == 1) & (currBoard[toLocation.row][toLocation.column] == null 
                & currBoard[fromLocation.row][toLocation.column] != null))  //en passant
            {
                currBoard[fromLocation.row][toLocation.column] = null;
                resetCounter();
            }


            if (currBoard[toLocation.row][toLocation.column] == null | !(currBoard[fromLocation.row][fromLocation.column] is Pawn))
                increaseCounter();
            else
                resetCounter();

            if (!dup & from is Pawn & ((from.getIsWhite() == true & toLocation.row == 7) | (from.getIsWhite() == false & toLocation.row == 0)))  //promotion
            {
                promotion(currBoard, fromLocation, toLocation, from);
            }
            else
                currBoard[toLocation.row][toLocation.column] = currBoard[fromLocation.row][fromLocation.column];
            currBoard[fromLocation.row][fromLocation.column] = null;
            currBoard[toLocation.row][toLocation.column].setHasMoved();
            turnOffAllPawnsMovedTwo(currBoard, toLocation.row, toLocation.column);
            return true;

        }
        public bool kingsideCastling(ChessPiece from, ChessPiece[][] currBoard, Location toLocation, Location fromLocation, bool isWhite)
        {
            if ((currBoard[toLocation.row][toLocation.column + 1] != null && currBoard[toLocation.row][toLocation.column + 1] is Rook &
                !currBoard[toLocation.row][toLocation.column + 1].getHasMoved()) & !from.getHasMoved() & currBoard[fromLocation.row][fromLocation.column + 1] == null 
                & currBoard[fromLocation.row][fromLocation.column + 2] == null)
            {
                ChessPiece[][] duplicate = duplicateBoard();
                if (kingInDanger(duplicate, isWhite))       //is king threatend
                    return false;
                duplicate = duplicateBoard();
                duplicate[fromLocation.row][fromLocation.column + 1] = duplicate[fromLocation.row][fromLocation.column];
                duplicate[fromLocation.row][fromLocation.column] = null;
                if (kingInDanger(duplicate, isWhite))    //is the near square threatend
                    return false;
                currBoard[fromLocation.row][fromLocation.column + 1] = currBoard[fromLocation.row][toLocation.column + 1];
                currBoard[toLocation.row][toLocation.column] = currBoard[fromLocation.row][fromLocation.column];
                currBoard[fromLocation.row][fromLocation.column] = null;
                currBoard[fromLocation.row][fromLocation.column + 3] = null;
                currBoard[fromLocation.row][fromLocation.column + 1].setHasMoved();
                currBoard[toLocation.row][toLocation.column].setHasMoved();
                return true;
                
            }
            return false;
        }
        public bool queensideCastling(ChessPiece from, ChessPiece[][] currBoard, Location toLocation, Location fromLocation, bool isWhite)
        {
            if (!from.getHasMoved() && (currBoard[fromLocation.row][fromLocation.column - 1] == null & currBoard[fromLocation.row][fromLocation.column - 2] == null
                && currBoard[fromLocation.row][fromLocation.column - 3] == null & (currBoard[toLocation.row][toLocation.column - 2] != null && 
                currBoard[toLocation.row][toLocation.column - 2] is Rook & !currBoard[toLocation.row][toLocation.column - 2].getHasMoved())))
            {
                ChessPiece[][] duplicate = duplicateBoard();
                if (kingInDanger(duplicate, isWhite))
                    return false;
                duplicate = duplicateBoard();
                duplicate[fromLocation.row][fromLocation.column - 1] = duplicate[fromLocation.row][fromLocation.column];
                duplicate[fromLocation.row][fromLocation.column] = null;
                if (kingInDanger(duplicate, isWhite))
                    return false;
                currBoard[toLocation.row][toLocation.column] = currBoard[fromLocation.row][fromLocation.column];
                currBoard[fromLocation.row][toLocation.column + 1] = currBoard[fromLocation.row][fromLocation.column - 4];
                currBoard[fromLocation.row][fromLocation.column] = null;
                currBoard[fromLocation.row][fromLocation.column - 4] = null;
                currBoard[toLocation.row][toLocation.column].setHasMoved();
                currBoard[fromLocation.row][toLocation.column + 1].setHasMoved();
                return true;
            }
            return false;
        }

        public void promotion(ChessPiece[][] currBoard, Location fromLocation, Location toLocation, ChessPiece from)
        {
            Console.WriteLine("Which piece would you like to switch to? choose a number");
            Console.WriteLine("1. Queen");
            Console.WriteLine("2. Rook");
            Console.WriteLine("3. Bishop");
            Console.WriteLine("4. Knight");
            string getInput = Console.ReadLine();
            while (getInput.Length != 1 || (!(getInput[0] >= '1' & getInput[0] <= '4')))
            {

                Console.WriteLine("invalid choice - choose again");
                getInput = Console.ReadLine();
            }
            int choice = int.Parse(getInput);
            if (choice == 1)
                currBoard[toLocation.row][toLocation.column] = new Queen(from.getIsWhite());
            if (choice == 2)
                currBoard[toLocation.row][toLocation.column] = new Rook(from.getIsWhite());
            if (choice == 3)
                currBoard[toLocation.row][toLocation.column] = new Bishop(from.getIsWhite());
            if (choice == 4)
                currBoard[toLocation.row][toLocation.column] = new Knight(from.getIsWhite());
        }
        public void turnOffAllPawnsMovedTwo(ChessPiece[][] currBoard, int toRow, int toColumn)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if ((!(i == toRow & j == toColumn)) & currBoard[i][j] != null && currBoard[i][j] is Pawn)
                        ((Pawn)currBoard[i][j]).setJustMovedTwo(false);

                }
            }
        }

        public Location findKing(ChessPiece[][] currBoard, bool isWhite)
        {
            int row = 0, column = 0;
            Location king = null;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && (currBoard[i][j] is King & currBoard[i][j].getIsWhite() == isWhite))
                    {
                        king = new Location(i, j);
                      //  row = i;
                     //   column = j;
                        break;
                    }
                }
            }
            return king;
        }

        public bool kingInDanger(ChessPiece[][] currBoard, bool isWhite)
        {
            Location king = findKing(currBoard, isWhite);
            
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && currBoard[i][j].getIsWhite() != isWhite)
                    {
                        Location currLocation = new Location(i, j);
                        if (currBoard[i][j].isValidMove(currLocation, king, currBoard))     //currBoard[i][j].isValidMove(currLocation, king, currBoard) -- signature: isValidMove(currLoc, toLoc, board)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool canMoveToUnthreatendPosition(ChessPiece[][] currBoard, bool isWhite)
        {
            Location king = findKing(currBoard, isWhite);

            for (int a = -1; a <= 1; a++)
            {
                for (int b = -1; b <= 1; b++)
                {
                    if ((king.row + a >= 0 & king.row + a <= 7) & (king.column + b >= 0 & king.column + b <= 7) & !(a == 0 & b == 0))
                    {
                        ChessPiece[][] duplicate = duplicateBoard();
                        ChessPiece cp = duplicate[king.row][king.column];
                        ChessPiece cp2 = duplicate[king.row + a][king.column + b];
                        Location locToCheck = new Location(king.row + a, king.column + b);
                        if ((cp2 == null || cp2.getIsWhite() != isWhite) && cp.isValidMove(king, locToCheck , duplicate))
                        {
                            duplicate[king.row + a][king.column+b]=duplicate[king.row][king.column];
                            duplicate[king.row][king.column] = null;
                            if (!kingInDanger(duplicate, isWhite))
                            {
                                //SetChessPiece(duplicate.GetPiece(row, column), row + a, column + b);
                                //SetChessPiece(null, row, column);
                                return true;
                            }


                        }
                    }

                }
            }

            return false;
        }
        public bool canBlockThreat(ChessPiece[][] currBoard, bool isWhite)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && currBoard[i][j].getIsWhite() == isWhite)
                    {
                        //check if moving the piece in board[i][j] will block a move
                        Location locToCheck = new Location(i, j);
                        if (isMovingPieceWillBlock(locToCheck, isWhite)) //not correct
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public bool isMovingPieceWillBlock(Location location, bool isWhite)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    ChessPiece[][] duplicate = duplicateBoard();   //need to add check of isWhite
                    ChessPiece cp = duplicate[location.row][location.column];
                    ChessPiece cp2 = duplicate[i][j];
                    Location locToCheck = new Location(i, j);
                    if ((cp2 == null || cp2.getIsWhite() != isWhite) && cp.isValidMove(location,locToCheck, duplicate))
                    {
                        duplicate[i][j] = duplicate[location.row][location.column];
                        duplicate[location.row][location.column] = null;

                        if (!kingInDanger(duplicate, isWhite))
                        {
                            return true;
                        }

                    }
                }
            }
            return false;
        }

        public bool Equals(ChessPiece[][] firstB, ChessPiece[][] secondB)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (firstB[i][j] == null & secondB[i][j] != null)
                        return false;
                    if (firstB[i][j] != null & secondB[i][j] == null)
                        return false;
                    if ((firstB[i][j] != null & secondB[i][j] != null) && !firstB[i][j].Equals(secondB[i][j]))
                        return false;
                }
            }
            return true;
        }

        public bool isThereValidMove(ChessPiece[][] currBoard, bool isWhite)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && (currBoard[i][j].getIsWhite() == isWhite & currBoard[i][j].areThereValidMoves(i, j, board)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public bool notEnoughtInBoard(ChessPiece[][] currBoard)
        {
            bool whiteBishopOrKnight = false;
            bool blackBishopOrKnight = false;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null)
                    {
                        if (currBoard[i][j] is Bishop | currBoard[i][j] is Knight)
                        {
                            if (currBoard[i][j].getIsWhite() == true)
                            {
                                if (!whiteBishopOrKnight)
                                    whiteBishopOrKnight = true;
                                else
                                    return false;
                            }
                            else
                            {
                                if (!blackBishopOrKnight)
                                    blackBishopOrKnight = true;
                                else
                                    return false;
                            }
                        }
                        else if (currBoard[i][j] is Pawn && currBoard[i][j].areThereValidMoves(i, j, currBoard))
                            return false;
                        else if (!(currBoard[i][j] is Pawn | currBoard[i][j] is King))
                            return false;

                    }
                }
            }
            return true;

        }
    }

    class BoardNode
    {
        ChessPiece[][] curr;
        BoardNode next;

        public BoardNode(ChessPiece[][] board)
        {
            this.curr = board;
            this.next = null;
        }
        public void setNext(ChessPiece[][] board)
        {
            this.next = new BoardNode(board);
        }
        public BoardNode getNext()
        {
            return this.next;
        }
        public ChessPiece[][] getBoard()
        {
            return this.curr;
        }
    }
    class ChessPiece
    {
        bool isWhite;
        char sign;
        bool hasMoved;
        public ChessPiece(bool isWhite, char sign)
        {
            this.isWhite = isWhite;
            this.sign = sign;
            this.hasMoved = false;
        }
        public ChessPiece(ChessPiece another)
        {
            this.isWhite = another.getIsWhite();
            this.sign = another.getSign();
            this.hasMoved = another.getHasMoved();
        }
        public bool getIsWhite()
        {
            return this.isWhite;
        }
        public char getSign()
        {
            return this.sign;
        }
        public bool getHasMoved()
        {
            return this.hasMoved;
        }
        public void setHasMoved()
        {
            this.hasMoved = true;
        }
        public string toString()
        {
            return (isWhite ? "W" : "B") + sign;
        }
        public virtual bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            return false;
        }
        public bool Equals(ChessPiece cp)
        {
            if (this.isWhite == cp.getIsWhite() & this.sign == cp.getSign())
            {
                if ((this is King & cp is King & this.hasMoved == cp.getHasMoved()) | (this is Queen & cp is Queen) | (this is Rook & cp is Rook & this.hasMoved == cp.getHasMoved()) |
                    (this is Bishop & cp is Bishop) | (this is Knight & cp is Knight) | ((this is Pawn & cp is Pawn & this.hasMoved == cp.getHasMoved()) && ((Pawn)this).getJustMovedTwo() == ((Pawn)cp).getJustMovedTwo()))
                    return true;
            }
            return false;
        }
        public virtual bool areThereValidMoves(int i, int j, ChessPiece[][] board)
        {
            return false;
        }
        public ChessPiece[][] duplicateBoard(ChessPiece[][] board)
        {
            ChessPiece[][] newBoard = new ChessPiece[8][];
            for (int i = 0; i < 8; i++)
            {
                newBoard[i] = new ChessPiece[8];
            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] == null)
                        newBoard[i][j] = null;
                    if (board[i][j] is King)
                        newBoard[i][j] = new King((King)(board[i][j]));
                    if (board[i][j] is Queen)
                        newBoard[i][j] = new Queen((Queen)(board[i][j]));
                    if (board[i][j] is Knight)
                        newBoard[i][j] = new Knight((Knight)(board[i][j]));
                    if (board[i][j] is Bishop)
                        newBoard[i][j] = new Bishop((Bishop)(board[i][j]));
                    if (board[i][j] is Rook)
                        newBoard[i][j] = new Rook((Rook)(board[i][j]));
                    if (board[i][j] is Pawn)
                        newBoard[i][j] = new Pawn((Pawn)(board[i][j]));
                }
            }
            return newBoard;
        }
        public Location findKing(ChessPiece[][] currBoard, bool isWhite)
        {
            int row = 0, column = 0;
            Location king = null;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && (currBoard[i][j] is King & currBoard[i][j].getIsWhite() == isWhite))
                    {
                        king = new Location(i, j);
                        break;
                    }
                }
            }
            return king;
        }
        public bool kingInDanger(ChessPiece[][] currBoard, bool isWhite)
        {
            Location king = findKing(currBoard, isWhite);

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (currBoard[i][j] != null && currBoard[i][j].getIsWhite() != isWhite)
                    {
                        Location currLocation = new Location(i, j);
                        if (currBoard[i][j].isValidMove(currLocation, king, currBoard))     //currBoard[i][j].isValidMove(currLocation, king, currBoard) -- signature: isValidMove(currLoc, toLoc, board)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
    class King : ChessPiece
    {
        int row, column;
        public King(bool isWhite) : base(isWhite, 'K')
        {
            this.row = isWhite == true ? 0 : 7;
            this.column = 4;
        }
        public King(King another) : base(another) { }
        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            int xDistance = Math.Abs(to.row - from.row);
            int yDistance = Math.Abs(to.column - from.column);
            if (Math.Max(xDistance, yDistance) > 1)
            {
                return false;
            }
            return true;
        }
        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i != 0 & j != 0 & row + i >= 0 & row + i <= 7 & column + j >= 0 & column + j <= 7)
                    {
                        if ((board[row + i][column + j] == null) || (board[row + i][column + j].getIsWhite() != getIsWhite()))
                        {
                            ChessPiece[][] duplicate = duplicateBoard(board);
                            duplicate[row + i][column + j] = duplicate[row][column];
                            duplicate[row][column] = null; 
                            if (!kingInDanger(duplicate, this.getIsWhite()))
                                return true;
                        }
                    }

                }
            }
            return false;
        }

    }
    class Queen : ChessPiece
    {
        public Bishop queenAsBishop;
        public Rook queenAsRook;
        public Queen(bool isWhite) : base(isWhite, 'Q') {
            this.queenAsBishop = new Bishop(isWhite);
            this.queenAsRook = new Rook(isWhite);
        }
        public Queen(Queen another) : base(another) {
            this.queenAsBishop = new Bishop(another.queenAsBishop);
            this.queenAsRook = new Rook(another.queenAsRook);
        }
        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            return queenAsBishop.isValidMove(from, to, board) | queenAsRook.isValidMove(from, to, board);
        }
        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            return queenAsBishop.areThereValidMoves(row, column, board) | queenAsRook.areThereValidMoves(row, column, board);
        }
    }
    class Rook : ChessPiece    //צריח
    {
        public Rook(bool isWhite) : base(isWhite, 'R') { }
        public Rook(Rook another) : base(another) { }
        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            if (board[to.row][to.column] != null && (board[to.row][to.column]).getIsWhite() == (board[from.row][from.column]).getIsWhite())
                return false;
            if (from.row == to.row)
            {
                for (int i = Math.Min(from.column, to.column) + 1; i < Math.Max(from.column, to.column); i++)
                {
                    ChessPiece cp = board[from.row][i];
                    if (cp != null)
                        return false;
                }
                return true;
            }
            if (from.column == to.column)
            {
                for (int i = Math.Min(from.row, to.row) + 1; i < Math.Max(from.row, to.row); i++)
                {
                    ChessPiece cp = board[i][from.column];
                    if (cp != null)
                        return false;
                }
                return true;
            }
            return false;
        }

        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            Location from = new Location(row, column);
            for (int i = 0; i < 8 & i != row; i++)
            {
                Location locToCheck = new Location(i, column);
                if (isValidMove(from, locToCheck, board))
                {
                    ChessPiece[][] duplicate = duplicateBoard(board);
                    duplicate[i][column] = duplicate[row][column];
                    duplicate[row][column] = null;        
                    if (!kingInDanger(duplicate, this.getIsWhite()))
                        return true;
                }
            }
            for (int i = 0; i < 8 & i != column; i++)
            {
                Location locToCheck = new Location(row, i);
                if (isValidMove(from, locToCheck, board))
                {
                    ChessPiece[][] duplicate = duplicateBoard(board);
                    duplicate[row][i] = duplicate[row][column];                 
                    duplicate[row][column] = null;
                    if (!kingInDanger(duplicate, this.getIsWhite()))
                        return true;
                }
            }
            return false;

        }
    }
    class Bishop : ChessPiece    //רץ
    {
        public Bishop(bool isWhite) : base(isWhite, 'B') { }
        public Bishop(Bishop another) : base(another) { }

        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            if (Math.Abs(to.row - from.row) == Math.Abs(to.column - from.column))
            {

                for (int i = 1; i < Math.Abs(to.row - from.row); i++)
                {
                    ChessPiece cp = board[to.row > from.row ? from.row + i : from.row - i][to.column > from.column ? from.column + i : from.column - i];
                    if (cp != null)
                        return false;
                }
                return true;
            }
            return false;
        }
        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            Location from = new Location(row, column);
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if (!(i == row & j == column))
                    {
                        Location locToCheck = new Location(i, j);
                        if (((board[i][j] == null) || (board[i][j].getIsWhite() != getIsWhite())) && isValidMove(from, locToCheck, board))
                        {
                            ChessPiece[][] duplicate = duplicateBoard(board);
                            duplicate[i][j] = duplicate[row][column];                
                            duplicate[row][column] = null;
                            if (!kingInDanger(duplicate, this.getIsWhite()))
                                return true;
                        }
                    }
                }
            }
            return false;
        }

    }
    class Knight : ChessPiece     //פרש
    {
        public Knight(bool isWhite) : base(isWhite, 'N') { }
        public Knight(Knight another) : base(another) { }

        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            if ((Math.Abs(to.row - from.row) == 2 & Math.Abs(to.column - from.column) == 1) | (Math.Abs(to.row - from.row) == 1 & Math.Abs(to.column - from.column) == 2))
                return true;
            return false;
        }

        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            int[] dr = new int[] { -2, -2, -1, -1,  1,  1,  2,  2 };
            int[] dc = new int[] { -1,  1, -2,  2, -2,  2, -1,  1 };

            Location from = new Location(row, column);

            for (int k = 0; k < 8; k++)
            {
                int nr = row + dr[k];
                int nc = column + dc[k];
                if (nr < 0 || nr > 7 || nc < 0 || nc > 7) continue;
                if (board[nr][nc] != null && board[nr][nc].getIsWhite() == getIsWhite())
                    continue;
                Location to = new Location(nr, nc);
                if (!isValidMove(from, to, board)) continue;
                ChessPiece[][] duplicate = duplicateBoard(board);
                duplicate[nr][nc] = duplicate[row][column];
                duplicate[row][column] = null;

                if (!kingInDanger(duplicate, this.getIsWhite()))
                    return true;
            }

            return false;
        }

    }
    class Pawn : ChessPiece       //רגלי
    {
        bool justMovedTwo;
        public Pawn(bool isWhite) : base(isWhite, 'P')
        {
            justMovedTwo = false;
        }
        public Pawn(Pawn another) : base(another)
        {
            this.justMovedTwo = another.getJustMovedTwo();
        }
        public bool getJustMovedTwo()
        {
            return this.justMovedTwo;
        }
        public void setJustMovedTwo(bool v)
        {
            this.justMovedTwo = v;
        }
        public override bool isValidMove(Location from, Location to, ChessPiece[][] board)
        {
            if ((getIsWhite() == true & to.row <= from.row) | (getIsWhite() == false & to.row >= from.row))
                return false;
            if (Math.Abs(to.row - from.row) == 1 & to.column == from.column & board[to.row][to.column] == null)
            {
                justMovedTwo = false;
                return true;
            }

            if ((Math.Abs(to.row - from.row) == 2) & (to.column == from.column) & (board[to.row][to.column] == null) & (getHasMoved() == false) & (board[(from.row + to.row) / 2][from.column] == null))
            {
                justMovedTwo = true;
                return true;
            }
            if (Math.Abs(to.row - from.row) == 1 & Math.Abs(to.column - from.column) == 1)
            {
                if ((board[to.row][to.column] != null && board[to.row][to.column].getIsWhite() != getIsWhite()))
                {
                    justMovedTwo = false;
                    return true;
                }
                if (board[to.row][to.column] == null & (board[from.row][to.column] != null && (board[from.row][to.column] is Pawn && ((Pawn)board[from.row][to.column]).getJustMovedTwo())))
                {
                    return true;
                }
                if (getIsWhite() == false)
                {
                    if (to.column < 7 && (board[from.row][to.column] != null && board[from.row][to.column] is Pawn))
                    {
                        if (board[from.row][to.column].getIsWhite() == true & ((Pawn)(board[from.row][to.column])).getJustMovedTwo())
                        {
                     //       board.SetChessPiece(null, from.row, to.column);
                     //       board.resetCounter();
                            return true;
                        }
                    }
                }
                if (getIsWhite() == true)
                {
                    if (to.column < 7 && (board[from.row][to.column] != null && board[from.row][to.column] is Pawn))
                    {
                        if (board[from.row][to.column].getIsWhite() == false & ((Pawn)(board[from.row][to.column])).getJustMovedTwo())
                        {
                     //       board.SetChessPiece(null, from.row, to.column);
                     //       board.resetCounter();
                            return true;
                        }
                    }
                }
            }

            return false;
        }
        public override bool areThereValidMoves(int row, int column, ChessPiece[][] board)
        {
            Location from = new Location(row, column);
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    Location locToCheck = new Location(i, j);
                    if (!(i == row & j == column))
                        if (((board[i][j] == null) || (board[i][j].getIsWhite() != getIsWhite())) && isValidMove(from, locToCheck, board))
                        {
                            ChessPiece[][] duplicate = duplicateBoard(board);
                            duplicate[i][j] = duplicate[row][column];
                            duplicate[row][column] = null;
                            if (!kingInDanger(duplicate, this.getIsWhite()))
                                return true;
                        }
                }
            }
            return false;
        }
    }
    class Location
    {
        public int row;
        public int column;
        public Location(int row, int column)
        {
            this.row = row;
            this.column = column;
        }
    }
    class Input
    {
        public int counter;
        public string[] input;
        public Input()
        {
            this.counter = 0;
            /*input = new string[] {
                  // Standard opening moves
                  "e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "g8f6", 
                  // Castling by both sides
                  "e1g1", "d7d6", 
                  // Knight attack
                  "b1c3", "f8b4", 
                  // Bishop captures Knight
                  "c4b5", "a7a6", 
                  // En passant capture
                  "e4e5", "d7d5", "e5d6", 
                  // Queen's move and Check
                  "d1f3", "d8e7", "f3f6", "g7f6", 
                  // Pawn promotion to Queen
                  "d6d7", "c8d7", "f7f8q", 
                  // Rook capturing and Checkmate
                  "f8e7", "e7f8", "e7h8", "f8f7", 
                  // Queen delivering Checkmate
                  "f6g8", "f7f8q", "f7f8q", "d7c8", "e7h8", "g8h8", "h8g8", "g8h8" }; 
             this.input = new string[]{
     "e2e4", // White opens with a central pawn
     "e7e5", // Black mirrors
     "d1h5", // White brings the queen out early, aiming for an attack
     "b8c6", // Black develops the knight
     "f1c4", // White positions the bishop for a checkmate threat
     "g8f6", // Black develops the knight
     "h5f7"  // White delivers checkmate
           };*/

            this.input = new string[] { "c2c4", "h7h5", "h2h4", "a7a5", "d1a4", "a8a6", "a4a5", "a6h6", "a5c7", "f7f6", "c7d7", "e8f7",
                "d7b7", "d8d3", "b7b8", "d3h7", "b8c8", "f7g6", "c8e6" }; 
         /*   this.input = new string[] {"e2e3", "c7c5", "f1c4", "f7f5", "d1h5", "g7g6", "h5g5", "e7e6", "f2f4", "d8g5", "f4g5", "h7h6", "g1f3", "b7b5", "c4b5", "a7a6", "h2h4", "a6b5", "d2d4", "c5d4", "e3d4", "h6g5", "h4g5", "h8h1", "e1f2",
"h1c1", "f3d2", "c1c2", "f2f3", "c2b2", "f3f4", "f8d6", "f4e3", "b8c6", "d2e4", "f5e4", "d4d5", "e6d5", "g2g4", "a8a4", "b1c3", "d5d4", "e3e4", "d4c3", "e4d5", "b2e2", "a1d1", "c3c2", "d5d6", "c6d4",
"d1d4", "e2e1", "d4d5", "c2c1", "d5e5", "e8f7", "e5f5", "f7g7", "f5d5", "c1a1", "d6c7", "g8e7", "d5d6", "e1e6", "d6e6", "d7e6", "c7d8", "a1d1", "d8e8", "e7c6", "a2a3", "a4a3"};
         */
        }
        public string getInput()
        {
            string ans = input[counter];
            counter++;
            return ans;
        }
    }
}
