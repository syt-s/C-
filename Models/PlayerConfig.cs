namespace SnakeGame
{
    public class PlayerConfig
    {
        public string PlayerName { get; set; } = "匿名玩家";
        public int Difficulty { get; set; }
        public SkinType Skin { get; set; }
        public GameMode GameMode { get; set; }
        public bool AiControl { get; set; }
        public bool AutoDemo { get; set; }
        public bool AiMode { get; set; }
    }
}