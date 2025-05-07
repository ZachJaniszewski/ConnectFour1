using Microsoft.Maui.Controls.Shapes;
using XL.ZJ.ConnectFour.MauiUI.ViewModels;

namespace XL.ZJ.ConnectFour.MauiUI.Views
{
    public partial class MainGamePage : ContentPage
    {
        private GameVM _viewModel;
        private Grid _boardGrid; // Reference to the game board grid
        private const int BoardRows = 6;
        private const int BoardColumns = 7;

        // Define colors for players
        private static readonly Brush EmptySlotColor = Brush.White;
        private static readonly Brush Player1Color = new SolidColorBrush(Colors.Red); // Player 1 is RED
        private static readonly Brush Player2Color = new SolidColorBrush(Colors.Yellow); // Player 2 is YELLOW
        private static readonly Color BoardColor = Colors.DarkBlue;

        // Labels for turn display
        private Label _statusLabel;
        private Label _currentPlayerLabel;
        private Frame _playerIndicator;

        public MainGamePage()
        {
            InitializeComponent();
            _viewModel = BindingContext as GameVM;

            // Subscribe to property changed event to update the board when game state changes
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            }

            CreateGameInterface();
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameVM.CurrentGameState))
            {
                // Update the board visually when game state changes
                UpdateGameInterface();
            }
        }

        private void CreateGameInterface()
        {
            // Create parent grid with rows for status, board, and controls
            Grid parentGrid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto }, // Status area
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }, // Game board
                    new RowDefinition { Height = GridLength.Auto } // Controls
                },
                Padding = new Thickness(10)
            };

            // Create status area
            var statusArea = CreateStatusArea();
            Grid.SetRow(statusArea, 0);
            parentGrid.Children.Add(statusArea);

            // Create game board
            _boardGrid = CreateCircularGameBoard();
            Grid.SetRow(_boardGrid, 1);
            parentGrid.Children.Add(_boardGrid);

            // Create controls area with New Game button
            var controlsArea = CreateControlsArea();
            Grid.SetRow(controlsArea, 2);
            parentGrid.Children.Add(controlsArea);

            // Set the content of the page
            Content = parentGrid;

            // Initial update
            UpdateGameInterface();
        }

        private Grid CreateStatusArea()
        {
            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Auto }, // Player indicator
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) } // Status text
                },
                Margin = new Thickness(0, 0, 0, 12)
            };

            // Create player indicator
            _playerIndicator = new Frame
            {
                CornerRadius = 25,
                HeightRequest = 50,
                WidthRequest = 50,
                BackgroundColor = Colors.Red,
                BorderColor = Colors.Black,
                Margin = new Thickness(5, 0, 15, 0),
                VerticalOptions = LayoutOptions.Center
            };

            Grid.SetColumn(_playerIndicator, 0);
            grid.Children.Add(_playerIndicator);

            // Create status labels
            var statusStack = new VerticalStackLayout
            {
                Spacing = 6
            };

            _statusLabel = new Label
            {
                Text = "Start a new game",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            statusStack.Children.Add(_statusLabel);

            _currentPlayerLabel = new Label
            {
                Text = "Player 1's turn",
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center
            };

            statusStack.Children.Add(_currentPlayerLabel);

            Grid.SetColumn(statusStack, 1);
            grid.Children.Add(statusStack);

            return grid;
        }

        private Grid CreateCircularGameBoard()
        {
            var board = new Grid
            {
                BackgroundColor = BoardColor,
                Padding = new Thickness(7),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                MinimumHeightRequest = 400,  
                MinimumWidthRequest = 450    
            };

            // Define grid rows and columns for the board
            for (int row = 0; row < BoardRows; row++)
            {
                board.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }

            for (int col = 0; col < BoardColumns; col++)
            {
                board.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            // Create the board slots
            for (int row = 0; row < BoardRows; row++)
            {
                for (int col = 0; col < BoardColumns; col++)
                {
                    // Create a frame to hold the slot
                    var frame = new Frame
                    {
                        BackgroundColor = BoardColor,
                        BorderColor = Colors.Navy,
                        Padding = 6,
                        Margin = 3,
                        CornerRadius = 45, // Make it round
                        HasShadow = true,
                        HeightRequest = 65,  // slots
                        WidthRequest = 65,   // slots
                        HorizontalOptions = LayoutOptions.Fill,
                        VerticalOptions = LayoutOptions.Fill
                    };

                    // Create a circular slot using an ellipse
                    var slot = new Ellipse
                    {
                        Fill = EmptySlotColor,
                        Stroke = Brush.Gray,
                        StrokeThickness = 1.5f,  // stroke
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    };

                    // Add an ID to the slot for later reference
                    slot.ClassId = $"Slot_{row}_{col}";

                    // Add the slot to the frame
                    frame.Content = slot;

                    // Add the frame to the grid
                    Grid.SetRow(frame, row);
                    Grid.SetColumn(frame, col);
                    board.Children.Add(frame);
                }
            }

            // Add column tap gestures (one per column)
            for (int col = 0; col < BoardColumns; col++)
            {
                // Create a transparent overlay to capture taps for this column
                var columnTapArea = new BoxView
                {
                    BackgroundColor = Colors.Transparent,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Fill
                };

                // Set the tap gesture
                var tapGesture = new TapGestureRecognizer
                {
                    CommandParameter = col,
                    Command = _viewModel?.MakeMoveCommand
                };

                columnTapArea.GestureRecognizers.Add(tapGesture);

                // Place the overlay across the entire column
                Grid.SetColumn(columnTapArea, col);
                Grid.SetRowSpan(columnTapArea, BoardRows);
                board.Children.Add(columnTapArea);
            }

            return board;
        }

        private VerticalStackLayout CreateControlsArea()
        {
            var controls = new VerticalStackLayout
            {
                Spacing = 15,
                Margin = new Thickness(0, 15, 0, 0),
                HorizontalOptions = LayoutOptions.Center
            };

            // Create a horizontal layout for the buttons
            var buttonRow = new HorizontalStackLayout
            {
                Spacing = 15,
                HorizontalOptions = LayoutOptions.Center
            };

            // New Game button
            var newGameButton = new Button
            {
                Text = "New Game",
                FontSize = 18,
                WidthRequest = 180,  // buttons
                HeightRequest = 60,
                BackgroundColor = Colors.Green,
                TextColor = Colors.White,
                Command = _viewModel?.StartNewGameCommand
            };

            buttonRow.Children.Add(newGameButton);

            // Play vs Computer toggle button
            var computerButton = new Button
            {
                FontSize = 18,
                WidthRequest = 180,  // buttons
                HeightRequest = 60,
                BackgroundColor = Colors.Purple,
                TextColor = Colors.White,
                Command = _viewModel?.ToggleComputerModeCommand
            };

            // Bind the button text to the ViewModel property
            computerButton.SetBinding(Button.TextProperty, new Binding("PlayComputerButtonText"));

            buttonRow.Children.Add(computerButton);

            controls.Children.Add(buttonRow);

            return controls;
        }

        private void UpdateGameInterface()
        {
            if (_viewModel?.CurrentGameState == null)
                return;

            System.Diagnostics.Debug.WriteLine("Updating game interface");

            // Update status labels
            _statusLabel.Text = _viewModel.CurrentGameState.GameStatus;

            // Update player turn indicator
            int currentPlayer = _viewModel.CurrentGameState.CurrentPlayer;
            _currentPlayerLabel.Text = currentPlayer == 1 ? "Player 1's Turn (Red)" : "Player 2's Turn (Yellow)";

            // Update player indicator color
            _playerIndicator.BackgroundColor = currentPlayer == 1 ? Colors.Red : Colors.Yellow;

            // Update game board
            UpdateGameBoard();
        }

        private void UpdateGameBoard()
        {
            if (_viewModel?.CurrentGameState?.Board == null || _boardGrid == null)
                return;

            System.Diagnostics.Debug.WriteLine("Updating game board...");

            // Update each cell based on the game state
            for (int row = 0; row < BoardRows; row++)
            {
                for (int col = 0; col < BoardColumns; col++)
                {
                    // Get the value from the game state
                    int cellValue = _viewModel.CurrentGameState.Board[row, col];

                    // Find the frame for this cell position
                    var frame = _boardGrid.Children
                        .OfType<Frame>()
                        .FirstOrDefault(f =>
                            Grid.GetRow(f) == row &&
                            Grid.GetColumn(f) == col);

                    if (frame != null && frame.Content is Ellipse slot)
                    {
                        // Update the color based on the value
                        switch (cellValue)
                        {
                            case 0: // Empty
                                slot.Fill = EmptySlotColor;
                                break;
                            case 1: // Player 1 - RED
                                slot.Fill = Player1Color;
                                break;
                            case 2: // Player 2 - YELLOW
                                slot.Fill = Player2Color;
                                break;
                        }
                    }
                }
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Unsubscribe to avoid memory leaks
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            }
        }
    }
}