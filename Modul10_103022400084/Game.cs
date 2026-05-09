namespace Modul10_103022400084
{
    public class Game
    {
        public int id { get; set; }
        public string Nama { get; set; }
        public string Developer { get; set; }
        public int tahunRilis { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }
        public List<String> Platform { get; set; }
        public List<String> Mode { get; set; }
        public bool IsOnline { get; set; }
        public int Harga { get; set; }
        public Game() { }
    }
}
