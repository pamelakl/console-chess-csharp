namespace Chess_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input;
            Input ipn = new Input();
            Board board = new Board();
            Board duplicate = new Board(board);
            BoardNode first = new BoardNode(duplicate);
            BoardNode last = first;
            int turn = 1; //1 is white, 2 is black
            bool end = false;
            bool moved;
            while (!end)
            {
                board.print();
                duplicate = new Board(board);
                if (duplicate.kingInDanger(turn == 1 ? 'W' : 'B'))
                {
                    Console.WriteLine("Check");
                    duplicate = new Board(board);
                    if (duplicate.canMoveToUnthreatendPosition(turn == 1 ? 'W' : 'B') | duplicate.canBlockThreat(turn == 1 ? 'W' : 'B'))
                    {
                        input = getInput(ipn);
                        duplicate = new Board(board);
                        while (duplicate.kingInDanger(turn == 1 ? 'W' : 'B'))
                        {
                            duplicate = new Board(board);
                            duplicate.movePiece(input, turn == 1 ? 'W' : 'B', true);
                            if (duplicate.kingInDanger(turn == 1 ? 'W' : 'B'))
                            {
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
                                duplicate = new Board(board);
                            }
                        }
                        board.movePiece(input, turn == 1 ? 'W' : 'B', false);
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
                    Board duplicate2 = new Board(board);
                    //check for tie
                    if ((!duplicate2.isThereValidMove(turn == 1 ? 'W' : 'B') && !duplicate2.kingInDanger(turn == 1 ? 'W' : 'B')) | duplicate2.notEnoughtInBoard() |
                        duplicate2.getCounter() >= 50 | isBoardRepeated3Times(first, duplicate2))
                    {
                        //    board.print();
                        end = true;
                        Console.WriteLine("A tie!");

                    }
                    else
                    {
                        input = getInput(ipn);
                        duplicate = new Board(board);
                        moved = duplicate.movePiece(input, turn == 1 ? 'W' : 'B', true);
                        while (!moved || duplicate.kingInDanger(turn == 1 ? 'W' : 'B'))
                        {
                            duplicate = new Board(board);
                            moved = duplicate.movePiece(input, turn == 1 ? 'W' : 'B', true);
                            if (!moved || duplicate.kingInDanger(turn == 1 ? 'W' : 'B'))
                            {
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
                                duplicate = new Board(board);
                                moved = false;
                            }
                        }
                        board.movePiece(input, turn == 1 ? 'W' : 'B', false);
                    }
                }

                turn = (turn == 1) ? 2 : 1;

                duplicate = new Board(board);
                last.setNext(duplicate);
                last = last.getNext();
            }
        }
        public static string getInput(Input ipn)
        {

            Console.WriteLine("Enter your move");
            string input = Console.ReadLine();
            //Thread.Sleep(200);
            //Console.WriteLine(ipn.input[ipn.counter]);
            //string input = ipn.getInput();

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
        public static bool checkValidInput(string input)
        {
            if (input.Length != 4) { return false; }
            if (!(('A' <= input[0] & input[0] <= 'H') | ('a' <= input[0] & input[0] <= 'h'))) { return false; }
            if (!('1' <= input[1] & input[1] <= '8')) { return false; }
            if (!(('A' <= input[2] & input[2] <= 'H') | ('a' <= input[2] & input[2] <= 'h'))) { return false; }
            if (!('1' <= input[3] & input[3] <= '8')) { return false; }
            if (input[0] == input[2] & input[1] == input[3]) { return false; }
            return true;
        }

        public static bool isBoardRepeated3Times(BoardNode curr, Board board)
        {
            int counter = 0;
            while (curr != null)
            {
                if (curr.getBoard().Equals(board))
                    counter++;
                if (counter == 3)
                    return true;
                curr = curr.getNext();
            }
            return false;
        }

    }
    class Board
    {
        ChessPiece[][] board;
        int counter;
        public Board()
        {
            board = new ChessPiece[8][];
            for (int i = 0; i < 8; i++)
            {
                board[i] = new ChessPiece[8];
            }
            board[0][0] = new Rook('W');
            board[0][1] = new Knight('W');
            board[0][2] = new Bishop('W');
            board[0][3] = new Queen('W');
            board[0][4] = new King('W');
            board[0][5] = new Bishop('W');
            board[0][6] = new Knight('W');
            board[0][7] = new Rook('W');
            for (int i = 0; i < 8; i++)
            {
                board[1][i] = new Pawn('W');
            }
            board[7][0] = new Rook('B');
            board[7][1] = new Knight('B');
            board[7][2] = new Bishop('B');
            board[7][3] = new Queen('B');
            board[7][4] = new King('B');
            board[7][5] = new Bishop('B');
            board[7][6] = new Knight('B');
            board[7][7] = new Rook('B');
            for (int i = 0; i < 8; i++)
            {
                board[6][i] = new Pawn('B');
            }
            counter = 0;
        }
        public Board(Board another)
        {
            board = new ChessPiece[8][];
            for (int i = 0; i < 8; i++)
            {
                board[i] = new ChessPiece[8];
            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (another.GetPiece(i, j) == null)
                        board[i][j] = null;
                    if (another.GetPiece(i, j) is King)
                        board[i][j] = new King((King)(another.GetPiece(i, j)));
                    if (another.GetPiece(i, j) is Queen)
                        board[i][j] = new Queen((Queen)(another.GetPiece(i, j)));
                    if (another.GetPiece(i, j) is Knight)
                        board[i][j] = new Knight((Knight)(another.GetPiece(i, j)));
                    if (another.GetPiece(i, j) is Bishop)
                        board[i][j] = new Bishop((Bishop)(another.GetPiece(i, j)));
                    if (another.GetPiece(i, j) is Rook)
                        board[i][j] = new Rook((Rook)(another.GetPiece(i, j)));
                    if (another.GetPiece(i, j) is Pawn)
                        board[i][j] = new Pawn((Pawn)(another.GetPiece(i, j)));
                }
            }
            counter = another.counter;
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
                        Console.Write(board[i][j].getColor());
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
        public void increaseCounter()
        {
            this.counter++;
        }
        public void reserCounter()
        {
            this.counter = 0;
        }

        public void SetChessPiece(ChessPiece piece, int i, int j)
        {
            if (i >= 0 & j >= 0 & i <= 7 & j <= 7)
                board[i][j] = piece;
        }

        public bool movePiece(string input, char color, bool dup)
        {
            ChessPiece from;
            ChessPiece to;
            int fromX, fromY, toX, toY;
            if ('A' <= input[0] & input[0] <= 'H')   //Parse from
                fromY = input[0] - 65;
            else
                fromY = input[0] - 97;
            fromX = input[1] - 48 - 1;

            if ('A' <= input[2] & input[2] <= 'H')  //Parse to
                toY = input[2] - 65;
            else
                toY = input[2] - 97;
            toX = input[3] - 48 - 1;

            from = GetPiece(fromX, fromY);
            to = GetPiece(toX, toY);


            if (from == null || (from.getColor() != color) | (to != null && to.getColor() == color) | (fromX == toX & fromY == toY))  //valid request
            {
                return false;
            }


            if (from is King & !from.getHasMoved() && (toY == fromY + 2 & toX == fromX & (board[toX][toY + 1] != null && board[toX][toY + 1] is Rook & !board[toX][toY + 1].getHasMoved())))   //הצרחה קטנה
            {
                if (board[fromX][fromY + 1] == null & board[fromX][fromY + 2] == null)
                {
                    Board duplicate = new Board(this);
                    if (duplicate.kingInDanger(color))       //is king threatend
                        return false;
                    duplicate = new Board(this);
                    duplicate.SetChessPiece(duplicate.GetPiece(fromX, fromY), fromX, fromY + 1);
                    duplicate.SetChessPiece(null, fromX, fromY);
                    if (duplicate.kingInDanger(color))    //is the near square threatend
                        return false;
                    board[fromX][fromY + 1] = board[fromX][toY + 1];
                    board[toX][toY] = board[fromX][fromY];
                    board[fromX][fromY] = null;
                    board[fromX][fromY + 3] = null;
                    board[fromX][fromY + 1].setHasMoved();
                    board[toX][toY].setHasMoved();
                    return true;
                }
            }
            if (from is King & !from.getHasMoved() && (toY == fromY - 2 & toX == fromX & (board[toX][toY - 2] != null && board[toX][toY - 2] is Rook & !board[toX][toY - 2].getHasMoved())))   //הצרחה גדולה
            {
                if (board[fromX][fromY - 1] == null & board[fromX][fromY - 2] == null && board[fromX][fromY - 3] == null)
                {
                    Board duplicate = new Board(this);
                    if (duplicate.kingInDanger(color))
                        return false;
                    duplicate = new Board(this);
                    duplicate.SetChessPiece(duplicate.GetPiece(fromX, fromY), fromX, fromY - 1);
                    duplicate.SetChessPiece(null, fromX, fromY);
                    if (duplicate.kingInDanger(color))
                        return false;
                    board[toX][toY] = board[fromX][fromY];
                    board[fromX][toY + 1] = board[fromX][fromY - 4];
                    board[fromX][fromY] = null;
                    board[fromX][fromY - 4] = null;
                    board[toX][toY].setHasMoved();
                    board[fromX][toY + 1].setHasMoved();
                    return true;

                }
            }

            bool valid = from.checkValidMove(fromX, fromY, toX, toY, this);    //PROBLEMmm
            if (!valid)
            {
                return false;
            }


            if (board[toX][toY] == null | !(board[fromX][fromY] is Pawn))
                this.counter++;
            else
                this.counter = 0;

            if (!dup & from is Pawn & ((from.getColor() == 'W' & toX == 7) | (from.getColor() == 'B' & toX == 0)))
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
                    board[toX][toY] = new Queen(from.getColor());
                if (choice == 2)
                    board[toX][toY] = new Rook(from.getColor());
                if (choice == 3)
                    board[toX][toY] = new Bishop(from.getColor());
                if (choice == 4)
                    board[toX][toY] = new Knight(from.getColor());
            }
            else
                board[toX][toY] = board[fromX][fromY];
            board[fromX][fromY] = null;
            board[toX][toY].setHasMoved();
            turnOffAllPawnsMovedTwo(toX, toY);
            return true;

        }
        public void turnOffAllPawnsMovedTwo(int toX, int toY)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if ((!(i == toX & j == toY)) & board[i][j] != null && board[i][j] is Pawn)
                        ((Pawn)board[i][j]).setJustMovedTwo(false);

                }
            }
        }

        public bool kingInDanger(char color)
        {
            int row = 0, column = 0;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null && (board[i][j] is King & board[i][j].getColor() == color))
                    {
                        row = i;
                        column = j;
                        break;
                    }
                }
            }
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null && board[i][j].getColor() != color)
                    {
                        if (board[i][j].checkValidMove(i, j, row, column, this))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool canMoveToUnthreatendPosition(char color)
        {
            int row = 0, column = 0;       //found king
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null && (board[i][j] is King & board[i][j].getColor() == color))
                    {
                        row = i;
                        column = j;
                        break;
                    }
                }
            }
            for (int a = -1; a <= 1; a++)
            {
                for (int b = -1; b <= 1; b++)
                {
                    if ((row + a >= 0 & row + a <= 7) & (column + b >= 0 & column + b <= 7) & !(a == 0 & b == 0))
                    {
                        Board duplicate = new Board(this);
                        ChessPiece cp = duplicate.GetPiece(row, column);
                        ChessPiece cp2 = duplicate.GetPiece(row + a, column + b);
                        if ((cp2 == null || cp2.getColor() != color) && cp.checkValidMove(row, column, row + a, column + b, duplicate))
                        {
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + a, column + b);
                            duplicate.SetChessPiece(null, row, column);
                            // board[row][column] = null;
                            if (!duplicate.kingInDanger(color))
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
        public bool canBlockThreat(char color)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null && board[i][j].getColor() == color)
                    {
                        //check if moving the piece in board[i][j] will block a move
                        if (isMovingPieceWillBlock(i, j, color)) //not correct
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public bool isMovingPieceWillBlock(int fromX, int fromY, char color)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Board duplicate = new Board(this);   //need to add check of color
                    ChessPiece cp = duplicate.GetPiece(fromX, fromY);
                    ChessPiece cp2 = duplicate.GetPiece(i, j);
                    if ((cp2 == null || cp2.getColor() != color) && cp.checkValidMove(fromX, fromY, i, j, duplicate))
                    {
                        duplicate.SetChessPiece(duplicate.GetPiece(fromX, fromY), i, j);
                        duplicate.SetChessPiece(null, fromX, fromY);

                        if (!duplicate.kingInDanger(color))
                        {
                            return true;
                        }

                    }
                }
            }
            return false;
        }

        public bool Equals(Board b)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] == null & b.GetPiece(i, j) != null)
                        return false;
                    if (board[i][j] != null & b.GetPiece(i, j) == null)
                        return false;
                    if ((board[i][j] != null & b.GetPiece(i, j) != null) && !board[i][j].Equals(b.GetPiece(i, j)))
                        return false;
                }
            }
            return true;
        }

        public bool isThereValidMove(char color)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null && (board[i][j].getColor() == color & board[i][j].areThereValidMoves(i, j, this)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public bool notEnoughtInBoard()
        {
            bool whiteBishopOrKnight = false;
            bool blackBishopOrKnight = false;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (board[i][j] != null)
                    {
                        if (board[i][j] is Bishop | board[i][j] is Knight)
                        {
                            if (board[i][j].getColor() == 'W')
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
                        //else if (!(board[i][j] is Pawn | board[i][j] is King))
                        //    return false;
                        else if (board[i][j] is Pawn && board[i][j].areThereValidMoves(i, j, this))
                            return false;
                        else if (!(board[i][j] is Pawn | board[i][j] is King))
                            return false;

                    }
                }
            }
            return true;

        }

    }
    class BoardNode
    {
        Board curr;
        BoardNode next;

        public BoardNode(Board board)
        {
            this.curr = board;
            this.next = null;
        }
        public void setNext(Board board)
        {
            this.next = new BoardNode(board);
        }
        public BoardNode getNext()
        {
            return this.next;
        }
        public Board getBoard()
        {
            return this.curr;
        }
    }
    class ChessPiece
    {
        char color;
        char sign;
        bool hasMoved;
        public ChessPiece(char color, char sign)
        {
            this.color = color;
            this.sign = sign;
            this.hasMoved = false;
        }
        public ChessPiece(ChessPiece another)
        {
            this.color = another.getColor();
            this.sign = another.getSign();
            this.hasMoved = another.getHasMoved();
        }
        public char getColor()
        {
            return this.color;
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
        public virtual bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            return false;
        }
        public bool Equals(ChessPiece cp)
        {
            if (this.color == cp.getColor() & this.sign == cp.getSign())
            {
                if ((this is King & cp is King & this.hasMoved == cp.getHasMoved()) | (this is Queen & cp is Queen) | (this is Rook & cp is Rook & this.hasMoved == cp.getHasMoved()) |
                    (this is Bishop & cp is Bishop) | (this is Knight & cp is Knight) | ((this is Pawn & cp is Pawn & this.hasMoved == cp.getHasMoved()) && ((Pawn)this).getJustMovedTwo() == ((Pawn)cp).getJustMovedTwo()))
                    return true;
            }
            return false;
        }
        public virtual bool areThereValidMoves(int i, int j, Board board)
        {
            return false;
        }
    }
    class King : ChessPiece
    {
        int row, column;
        public King(char color) : base(color, 'K')
        {
            this.row = color == 'W' ? 0 : 7;
            this.column = 4;
        }
        public King(King another) : base(another) { }
        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            int xDistance = Math.Abs(toX - fromX);
            int yDistance = Math.Abs(toY - fromY);
            if (Math.Max(xDistance, yDistance) > 1)
            {
                return false;
            }
            return true;
        }
        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i != 0 & j != 0 & row + i >= 0 & row + i <= 7 & column + j >= 0 & column + j <= 7)
                    {
                        if ((board.GetPiece(row + i, column + j) == null) || (board.GetPiece(row + i, column + j).getColor() != getColor()))
                        {
                            Board duplicate = new Board(board);
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + i, column + j);
                            duplicate.SetChessPiece(null, row, column);
                            if (!duplicate.kingInDanger(this.getColor()))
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
        public Queen(char color) : base(color, 'Q') { }
        public Queen(Queen another) : base(another) { }
        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            if (fromX == toX)
            {
                for (int i = Math.Min(fromY, toY) + 1; i < Math.Max(fromY, toY); i++)
                {
                    ChessPiece cp = board.GetPiece(fromX, i);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            if (fromY == toY)
            {
                for (int i = Math.Min(fromX, toX) + 1; i < Math.Max(fromX, toX); i++)
                {
                    ChessPiece cp = board.GetPiece(i, fromY);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            if (Math.Abs(toX - fromX) == Math.Abs(toY - fromY))
            {

                for (int i = 1; i < Math.Abs(toX - fromX); i++)
                {
                    ChessPiece cp = board.GetPiece(toX > fromX ? fromX + i : fromX - i, toY > fromY ? fromY + i : fromY - i);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            return false;

        }
        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if (!(i == row & j == column))
                        if (((board.GetPiece(i, j) == null) || (board.GetPiece(i, j).getColor() != getColor())) && checkValidMove(row, column, i, j, board))
                        {
                            Board duplicate = new Board(board);
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + i, column + j);
                            duplicate.SetChessPiece(null, row, column);
                            if (!duplicate.kingInDanger(this.getColor()))
                                return true;
                        }

                }
            }
            return false;
        }
    }
    class Rook : ChessPiece    //צריח
    {
        public Rook(char color) : base(color, 'R') { }
        public Rook(Rook another) : base(another) { }
        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            if (board.GetPiece(toX, toY) != null && (board.GetPiece(toX, toY)).getColor() == (board.GetPiece(fromX, fromY)).getColor())
                return false;
            if (fromX == toX)
            {
                for (int i = Math.Min(fromY, toY) + 1; i < Math.Max(fromY, toY); i++)
                {
                    ChessPiece cp = board.GetPiece(fromX, i);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            if (fromY == toY)
            {
                for (int i = Math.Min(fromX, toX) + 1; i < Math.Max(fromX, toX); i++)
                {
                    ChessPiece cp = board.GetPiece(i, fromY);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            return false;
        }

        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = 0; i < 8 & i != row; i++)
            {
                if (checkValidMove(row, column, i, column, board))
                {
                    Board duplicate = new Board(board);
                    duplicate.SetChessPiece(duplicate.GetPiece(row, column), i, column);
                    duplicate.SetChessPiece(null, row, column);
                    if (!duplicate.kingInDanger(this.getColor()))
                        return true;
                }
            }
            for (int i = 0; i < 8 & i != column; i++)
            {
                if (checkValidMove(row, column, row, i, board))
                {
                    Board duplicate = new Board(board);
                    duplicate.SetChessPiece(duplicate.GetPiece(row, column), row, i);
                    duplicate.SetChessPiece(null, row, column);
                    if (!duplicate.kingInDanger(this.getColor()))
                        return true;
                }
            }
            return false;

        }
    }
    class Bishop : ChessPiece    //רץ
    {
        public Bishop(char color) : base(color, 'B') { }
        public Bishop(Bishop another) : base(another) { }

        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            if (Math.Abs(toX - fromX) == Math.Abs(toY - fromY))
            {

                for (int i = 1; i < Math.Abs(toX - fromX); i++)
                {
                    ChessPiece cp = board.GetPiece(toX > fromX ? fromX + i : fromX - i, toY > fromY ? fromY + i : fromY - i);
                    if (cp != null)
                        return false;
                }
                return true;
            }
            return false;
        }
        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if (!(i == row & j == column))
                        if (((board.GetPiece(i, j) == null) || (board.GetPiece(i, j).getColor() != getColor())) && checkValidMove(row, column, i, j, board))
                        {
                            Board duplicate = new Board(board);
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + i, column + j);
                            duplicate.SetChessPiece(null, row, column);
                            if (!duplicate.kingInDanger(this.getColor()))
                                return true;
                        }

                }
            }
            return false;
        }

    }
    class Knight : ChessPiece     //פרש
    {
        public Knight(char color) : base(color, 'N') { }
        public Knight(Knight another) : base(another) { }

        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            if ((Math.Abs(toX - fromX) == 2 & Math.Abs(toY - fromY) == 1) | (Math.Abs(toX - fromX) == 1 & Math.Abs(toY - fromY) == 2))
                return true;
            return false;
        }

        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if (!(i == row & j == column))
                        if (((board.GetPiece(i, j) == null) || (board.GetPiece(i, j).getColor() != getColor())) && checkValidMove(row, column, i, j, board))
                        {
                            Board duplicate = new Board(board);
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + i, column + j);
                            duplicate.SetChessPiece(null, row, column);
                            if (!duplicate.kingInDanger(this.getColor()))
                                return true;
                        }

                }
            }
            return false;
        }

    }
    class Pawn : ChessPiece       //רגלי
    {
        bool justMovedTwo;
        public Pawn(char color) : base(color, 'P')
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
        public override bool checkValidMove(int fromX, int fromY, int toX, int toY, Board board)
        {
            if ((getColor() == 'W' & toX <= fromX) | (getColor() == 'B' & toX >= fromX))
                return false;
            if (Math.Abs(toX - fromX) == 1 & toY == fromY & board.GetPiece(toX, toY) == null)
            {
                justMovedTwo = false;
                return true;
            }

            if ((Math.Abs(toX - fromX) == 2) & (toY == fromY) & (board.GetPiece(toX, toY) == null) & (getHasMoved() == false) & (board.GetPiece((fromX + toX) / 2, fromY) == null))
            {
                justMovedTwo = true;
                return true;
            }
            if (Math.Abs(toX - fromX) == 1 & Math.Abs(toY - fromY) == 1)
            {
                if ((board.GetPiece(toX, toY) != null && board.GetPiece(toX, toY).getColor() != getColor()))
                {
                    justMovedTwo = false;
                    return true;
                }
                if (getColor() == 'B')
                {
                    if (toY < 7 && (board.GetPiece(fromX, toY) != null && board.GetPiece(fromX, toY) is Pawn))
                    {
                        if (board.GetPiece(fromX, toY).getColor() == 'W' & ((Pawn)(board.GetPiece(fromX, toY))).getJustMovedTwo())
                        {
                            board.SetChessPiece(null, fromX, toY);
                            board.reserCounter();
                            return true;
                        }
                    }
                }
                if (getColor() == 'W')
                {
                    if (toY < 7 && (board.GetPiece(fromX, toY) != null && board.GetPiece(fromX, toY) is Pawn))
                    {
                        if (board.GetPiece(fromX, toY).getColor() == 'B' & ((Pawn)(board.GetPiece(fromX, toY))).getJustMovedTwo())
                        {
                            board.SetChessPiece(null, fromX, toY);
                            //board.increaseCounter();
                            board.reserCounter();
                            return true;
                        }
                    }
                }
            }

            return false;
        }
        public override bool areThereValidMoves(int row, int column, Board board)
        {
            for (int i = 0; i <= 7; i++)
            {
                for (int j = 0; j <= 7; j++)
                {
                    if (!(i == row & j == column))
                        if (((board.GetPiece(i, j) == null) || (board.GetPiece(i, j).getColor() != getColor())) && checkValidMove(row, column, i, j, board))
                        {
                            Board duplicate = new Board(board);
                            duplicate.SetChessPiece(duplicate.GetPiece(row, column), row + i, column + j);
                            duplicate.SetChessPiece(null, row, column);
                            if (!duplicate.kingInDanger(this.getColor()))
                                return true;
                        }

                }
            }
            return false;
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
           };
             this.input = new string[] {"b1c3", "b8c6", "c3b1", "c6b8", "b1c3", "b8c6", "c3b1", "c6b8", "b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8",
            "b1c3", "b8c6", "c3b1", "c6b8","b1c3", "b8c6", "c3b1", "c6b8"};  */
            this.input = new string[] { "c2c4", "h7h5", "h2h4", "a7a5", "d1a4", "a8a6", "a4a5", "a6h6", "a5c7", "f7f6", "c7d7", "e8f7",
                "d7b7", "d8d3", "b7b8", "d3h7", "b8c8", "f7g6", "c8e6" };

        }
        public string getInput()
        {
            string ans = input[counter];
            counter++;
            return ans;
        }
    }
}
