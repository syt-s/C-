using System;
using System.Windows.Forms;
using SnakeGame;
using SnakeGame.Forms;

namespace SnakeGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainMenuForm());
        }
    }
}