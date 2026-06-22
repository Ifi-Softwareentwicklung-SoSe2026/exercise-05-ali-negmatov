namespace BettingSystem
{
    public class Mannschaft
    {
        public string Name { get; set; } = "";
        public Mannschaft() { }
        public Mannschaft(string name)
        {
            Name = name;
        }
    }

    public class Spiel
    {
        public int Id { get; set; }
        public Mannschaft Heim { get; set; } = new();
        public Mannschaft Auswaerts { get; set; } = new();
        public DateTime Datum { get; set; }
        public string Ergebnis { get; set; } = "";
    }



    public class Gruppe
    {
        public string Name { get; set; } = "";
        public List<Mannschaft> Mannschaften { get; set; } = new();
    }



    public class Turnier
    {
        public List<Gruppe> Gruppen { get; set; } = new();
        public List<Spiel> Spiele { get; set; } = new();
    }
}
    
