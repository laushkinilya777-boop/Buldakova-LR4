using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TaxiGame.Core;

namespace TaxiGame.Wpf
{
    /// <summary>
    /// Главное окно игры (ЛР4). Использует те же классы, что и консольная версия:
    /// Game, Board, Cell, Player, IDice и JsonGameStorage.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string SaveFile = "game.json";
        private readonly IGameStorage storage = new JsonGameStorage();
        private Game game;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Восстанавливаем сохранённую игру или начинаем новую
            if (File.Exists(SaveFile))
            {
                game = storage.Load(SaveFile);
                MessageText.Text = "Загружена сохранённая игра.";
            }
            else
            {
                game = new Game(new List<string> { "Маша", "Илья" });
            }
            Refresh();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            storage.Save(game, SaveFile);
        }

        private void Roll_Click(object sender, RoutedEventArgs e)
        {
            if (game.IsOver)
            {
                MessageBox.Show("Игра окончена. Начните новую игру.");
                return;
            }
            MessageText.Text = game.MakeTurn();
            Refresh();
            if (game.IsOver)
                MessageBox.Show($"Победил {game.Winner}!", "Финиш");
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            List<string> names = new List<string>();
            foreach (string name in NamesBox.Text.Split(','))
                if (name.Trim() != "") names.Add(name.Trim());
            try
            {
                game = new Game(names);
                MessageText.Text = "Новая игра!";
                Refresh();
            }
            catch (System.ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>Перерисовывает поле, список игроков и надпись "чей ход".</summary>
        private void Refresh()
        {
            TurnText.Text = game.IsOver ? $"Победил {game.Winner}!" : $"Ходит: {game.CurrentPlayer.Name}";
            PlayersList.ItemsSource = null;
            PlayersList.ItemsSource = game.Players;

            BoardGrid.Children.Clear();
            for (int i = 0; i < game.Board.Cells.Count; i++)
            {
                Cell cell = game.Board.Cells[i];
                string players = "";
                foreach (Player p in game.Players)
                    if (p.Position == i) players += p.Name + "\n";

                StackPanel content = new StackPanel();
                content.Children.Add(new TextBlock { Text = i.ToString(), Foreground = Brushes.Gray });
                content.Children.Add(new TextBlock { Text = cell.Name, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.Bold });
                content.Children.Add(new TextBlock { Text = players, Foreground = Brushes.Blue, FontWeight = FontWeights.Bold });

                BoardGrid.Children.Add(new Border
                {
                    Child = content,
                    Margin = new Thickness(2),
                    Padding = new Thickness(4),
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    Background = CellColor(cell)
                });
            }
        }

        /// <summary>Цвет клетки: зелёная — вперёд, красная — назад, жёлтая — пропуск хода.</summary>
        private static Brush CellColor(Cell cell)
        {
            if (cell.Steps > 0) return Brushes.LightGreen;
            if (cell.Steps < 0) return Brushes.LightPink;
            if (cell.SkipTurn) return Brushes.Khaki;
            return Brushes.White;
        }
    }
}
