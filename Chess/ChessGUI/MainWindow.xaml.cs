using Chess.ChessLogic;
using Chess.ChessLogic.Pieces;
using System.Data.Common;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace Chess.ChessGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Board board;
        private Position? selectedPosition;
        private List<Position> legalMoves = new List<Position>();
        private Dictionary<Button, Ellipse> moveIndicators = new Dictionary<Button, Ellipse>();

        public MainWindow()
        {
            InitializeComponent();
            board = SetupBoard.Setup();
            BuildBoard();
        }
        private Image GetPieceImage(Piece piece)
        {
            string pieceCode = piece.Type switch
            {
                PieceType.King => piece.IsWhite ? "kl" : "kd",
                PieceType.Queen => piece.IsWhite ? "ql" : "qd",
                PieceType.Rook => piece.IsWhite ? "rl" : "rd",
                PieceType.Bishop => piece.IsWhite ? "bl" : "bd",
                PieceType.Knight => piece.IsWhite ? "nl" : "nd",
                PieceType.Pawn => piece.IsWhite ? "pl" : "pd",
                _ => ""
            }; 

            string path = $"/Chess;component/Assets/Pieces/Chess_{pieceCode}.png";
            BitmapImage bitmapImage = new BitmapImage(new Uri(path, UriKind.Relative));

            Image image = new Image();
            image.Source = bitmapImage;
            image.Stretch = Stretch.Uniform;

            return image;
        }
        public void BuildBoard()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Button square = new Button();
                    Ellipse indicator = new Ellipse();
                    Position position = new Position(row, column);
                    Piece? piece = board.GetPiece(position);
                    Grid grid = new Grid();

                    square.Tag = position;
                    square.BorderThickness = new Thickness(0);
                    square.Click += Square_Click;
                    square.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    square.VerticalContentAlignment = VerticalAlignment.Stretch;

                    indicator.Visibility = Visibility.Hidden;
                    indicator.Width = 16;
                    indicator.Height = 16;
                    indicator.HorizontalAlignment = HorizontalAlignment.Center;
                    indicator.VerticalAlignment = VerticalAlignment.Center;
                    indicator.Fill = Brushes.Black;
                    indicator.Opacity = 0.3;

                    moveIndicators.Add(square, indicator);
                    grid.Children.Add(indicator);
                    square.Content = grid;
                    ChessBoard.Children.Add(square);
                }
            }
            UpdateBoardDisplay();
        }
        private void Square_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button square)
            {
                if (square.Tag is Position position)
                {
                    if (selectedPosition != null && legalMoves.Exists(move => move.Row == position.Row && move.Column == position.Column))
                    {
                        Piece? piece = board.GetPiece(selectedPosition);
                        if (piece?.TryMove(position, board) == true)
                        {
                            selectedPosition = null;
                            legalMoves.Clear();
                            UpdateBoardDisplay();
                        }
                    }
                    else
                    {
                        Piece? piece = board.GetPiece(position);
                        if (piece != null)
                        {
                            if (selectedPosition == null ||
                                position.Row != selectedPosition.Row || position.Column != selectedPosition.Column)
                            {
                                selectedPosition = position;
                                legalMoves = GetLegalMoves.GetMoves(piece, board);
                            }
                            else
                            {
                                selectedPosition = null;
                                legalMoves.Clear();
                            }
                            UpdateBoardDisplay();
                        }
                    }
                }
            }
        }
        private void UpdateBoardDisplay()
        {
            foreach (Button square in ChessBoard.Children)
            {
                if (square.Tag is Position position)
                {
                    Ellipse indicator = moveIndicators[square];
                    Piece? piece = board.GetPiece(position);

                    if (selectedPosition != null && position.Equals(selectedPosition))
                    {
                        square.Background = Brushes.Yellow;
                    }
                    else if ((position.Row + position.Column) % 2 != 0)
                    {
                        square.Background = Brushes.SaddleBrown;
                    }
                    else
                    {
                        square.Background = Brushes.Beige;
                    }

                    Image? imageRemove = null;
                    if (square.Content is Grid grid)
                    {
                        foreach (object child in grid.Children)
                        {
                            if (child is Image image)
                            {
                                imageRemove = image;
                                break;
                            }
                        }
                        if (imageRemove != null)
                        {
                            grid.Children.Remove(imageRemove);
                        }
                        if (piece != null)
                        {
                            grid.Children.Insert(0, GetPieceImage(piece));
                        }
                    }

                    

                    if (legalMoves.Exists(move => move.Equals(position)))
                    {
                        indicator.Visibility = Visibility.Visible;
                        if (board.GetPiece(position) == null)
                        {
                            // make dot
                        }
                        else
                        {
                            // make circle
                        }
                    }
                    else
                    {
                        indicator.Visibility = Visibility.Hidden;
                    }
                }
            }
        }
    }
}