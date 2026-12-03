using Chess.ChessLogic;
using Chess.ChessLogic.Pieces;
using Microsoft.VisualBasic;
using System.Collections.Generic;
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

namespace Chess.ChessGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Game game;
        private Position? selectedPosition;
        private List<Position> legalMoves = new List<Position>();
        private Dictionary<Button, Ellipse> moveIndicators = new Dictionary<Button, Ellipse>();
        private Dictionary<Button, Ellipse> checkIndicators = new Dictionary<Button, Ellipse>();
        private Piece? pendingPromotionPiece;

        public MainWindow()
        {
            InitializeComponent();
            game = new Game();
            // game = FENConverter.Convert("r4rk1/ppq1n1p1/1bn1p1b1/3p1pPp/3P3P/P1P1BQ1N/1P3P2/RN1BK2R w KQ f6 0 15");
            BuildBoard();
            UpdateStatusText();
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
                    Ellipse checkIndicator = new Ellipse();
                    Position position = new Position(row, column);
                    Piece? piece = game.Board.GetPiece(position);
                    Grid grid = new Grid();

                    square.Tag = position;
                    square.BorderThickness = new Thickness(0);
                    square.Click += Square_Click;
                    square.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    square.VerticalContentAlignment = VerticalAlignment.Stretch;

                    indicator.Visibility = Visibility.Hidden;
                    indicator.StrokeThickness = 4;
                    indicator.Opacity = 0.2;

                    checkIndicator.Visibility = Visibility.Hidden;
                    checkIndicator.Fill = Brushes.Red;
                    checkIndicator.Opacity = 0.3;

                    moveIndicators.Add(square, indicator);
                    checkIndicators.Add(square, checkIndicator);
                    grid.Children.Add(indicator);
                    grid.Children.Insert(0, checkIndicator);
                    square.Content = grid;
                    ChessBoard.Children.Add(square);
                }
            }
            UpdateBoardDisplay();
        }
        private void UpdateStatusText()
        {
            switch (game.CurrentState)
            {
                case GameState.Playing:
                    StatusText.Text = game.IsWhiteTurn ? "Whites turn" : "Blacks turn";
                    break;
                case GameState.Check:
                    StatusText.Text = game.IsWhiteTurn ? "White is in check" : "Black is in check.";
                    break;
                case GameState.Checkmate:
                    StatusText.Text = game.IsWhiteTurn ? "Black wins! Checkmate." : "White wins! Checkmate.";
                    break;
                case GameState.Stalemate:
                    StatusText.Text = "Draw, stalemate.";
                    break;
            }
        }
        private void Square_Click(object sender, RoutedEventArgs e)
        {
            if (game.CurrentState == GameState.Draw)
            {
               // MessageBox.Show("e");
                NewGameButton_Click("", new System.Windows.RoutedEventArgs()); 
            }

            if (PromotionPopup.IsOpen)
            {
                return;
            }

            if (sender is Button square)
            {
                if (square.Tag is Position position)
                {
                    if (!position.Equals(selectedPosition))
                    {
                        if (selectedPosition != null && legalMoves.Exists(move => move.Row == position.Row && move.Column == position.Column))
                        {
                            if (game.TryMove(selectedPosition, position))
                            {
                                selectedPosition = null;
                                legalMoves.Clear();
                                Piece? promotionPiece = game.CheckPromotions();
                                if (promotionPiece != null)
                                {
                                    pendingPromotionPiece = promotionPiece;
                                    PromotionPopup.PlacementTarget = square;
                                    PromotionPopup.IsOpen = true;
                                }
                                else
                                {
                                    game.RefreshState();
                                    UpdateBoardDisplay();
                                    UpdateStatusText();

                                    switch (game.CurrentState)
                                    {
                                        case GameState.Checkmate:
                                            MessageBox.Show(game.IsWhiteTurn ? "CHECXKMATE BLACK WINS" : "CHECKMATE WHITE WINS", "geeg");
                                            break;
                                        case GameState.Stalemate:
                                            MessageBox.Show("STALEMATE", "geeg");
                                            break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            List<Position>? moves = game.GetLegalMovesFrom(position);
                            if (moves != null)
                            {
                                legalMoves = moves;
                                selectedPosition = position;
                            }
                            else
                            {
                                legalMoves.Clear();
                                selectedPosition = null;
                            }
                        }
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
        private void UpdateBoardDisplay()
        {
            foreach (Button square in ChessBoard.Children)
            {
                if (square.Tag is Position position)
                {
                    Ellipse indicator = moveIndicators[square];
                    Ellipse checkIndicator = checkIndicators[square];
                    Piece? piece = game.Board.GetPiece(position);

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
                            grid.Children.Insert(1, GetPieceImage(piece));
                        }
                    }

                    if (legalMoves.Exists(move => move.Equals(position)))
                    {
                        indicator.Visibility = Visibility.Visible;
                        if (game.Board.GetPiece(position) == null)
                        {
                            indicator.Fill = Brushes.Black;
                            indicator.Stroke = Brushes.Transparent;
                            indicator.Width = 16;
                            indicator.Height = 16;
                            indicator.HorizontalAlignment = HorizontalAlignment.Center;
                            indicator.VerticalAlignment = VerticalAlignment.Center;
                        }
                        else
                        {
                            indicator.Fill = Brushes.Transparent;
                            indicator.Stroke = Brushes.Black;
                            indicator.Width = double.NaN;
                            indicator.Height = double.NaN;
                            indicator.HorizontalAlignment = HorizontalAlignment.Stretch;
                            indicator.VerticalAlignment = VerticalAlignment.Stretch;
                        }
                    }
                    else
                    {
                        indicator.Visibility = Visibility.Hidden;
                    }

                    if ((game.CurrentState == GameState.Check || game.CurrentState == GameState.Checkmate) && game.Board.GetPiece(position)?.Type == PieceType.King && game.Board.GetPiece(position)?.IsWhite == game.IsWhiteTurn)
                    {
                        checkIndicator.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        checkIndicator.Visibility = Visibility.Hidden;
                    }
                }
            }
        }

        private void PromotionButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string tag)
            {
                PieceType promoType = tag switch
                {
                    "Queen" => PieceType.Queen,
                    "Rook" => PieceType.Rook,
                    "Bishop" => PieceType.Bishop,
                    "Knight" => PieceType.Knight,
                    _ => PieceType.Queen
                };

                if (pendingPromotionPiece != null)
                {
                    game.Board.SetPiece(pendingPromotionPiece.Position, promoType, pendingPromotionPiece.IsWhite);
                    pendingPromotionPiece = null;
                    PromotionPopup.IsOpen = false;
                    game.RefreshState();
                    UpdateBoardDisplay();
                    UpdateStatusText();
                    switch (game.CurrentState)
                    {
                        case GameState.Checkmate:
                            MessageBox.Show(game.IsWhiteTurn ? "CHECXKMATE BLACK WINS" : "CHECKMATE WHITE WINS", "geeg");
                            break;
                        case GameState.Stalemate:
                            MessageBox.Show("STALEMATE", "geeg");
                            break;
                    }
                }
            }
        }
        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            game = new Game();
            selectedPosition = null;
            legalMoves.Clear();
            pendingPromotionPiece = null;
            UpdateBoardDisplay();
            UpdateStatusText();
        }
        private void FENButton_Click(object sender, RoutedEventArgs e)
        {
            string fen = Interaction.InputBox("Enter FEN:", "Load Position");

            if (fen != "")
            {
                game = FENConverter.ConvertFrom(fen);
                selectedPosition = null;
                legalMoves.Clear();
                pendingPromotionPiece = null;
                game.pastBoards.Clear();
                UpdateBoardDisplay();
                UpdateStatusText();
            }
        }
    }
}