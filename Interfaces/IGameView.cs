using System.Windows.Media;
using SnakeGame.Models.Enuns;

namespace SnakeGame.Interfaces
{
    public interface IGameView
    {
        void DrawCell(Position position, Brush brush);
        void Clear();
        void OnScoreChanged(int score);
        void OnGameStarted();
        void OnGameOver();

    }
}