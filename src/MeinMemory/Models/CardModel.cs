namespace MeinMemory
{
    public class CardModel
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();
        public string ImageKey { get; set; } = string.Empty; // logical key for matching
        public string ImageUrl { get; set; } = string.Empty; // url to image in wwwroot
        public bool IsRevealed { get; set; } = false;
        public bool IsMatched { get; set; } = false;
    }
}
