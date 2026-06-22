
using System.Text.Json;
using BettingSystem;
string datei = "turnier.json";
if (args.Length == 0)
{
    New();
    Print();
    return;
}
switch (args[0])
{
    case "new":
        New();
        break;
    case "print":
        Print();
        break;
    default:
        Console.WriteLine("Falscher Befehl");
        break;

}

void New()

{

    var deutschland = new Mannschaft("Deutschland");
    var brasilien = new Mannschaft("Brasilien");
    var turnier = new Turnier();
    turnier.Spiele.Add(new Spiel
    {
        Id = 1,
        Heim = deutschland,
        Auswaerts = brasilien,
        Datum = DateTime.Now
    });

    string json = JsonSerializer.Serialize(turnier, new JsonSerializerOptions
    {
        WriteIndented = true
    });

    File.WriteAllText(datei, json);
    Console.WriteLine("Turnier erstellt");

}

void Print()
{
    if (!File.Exists(datei))
    {
        Console.WriteLine("Keine Datei");
        return;
    }

    string json = File.ReadAllText(datei);
    var turnier = JsonSerializer.Deserialize<Turnier>(json);
    foreach (var spiel in turnier!.Spiele)
    {
        Console.WriteLine($"{spiel.Id}: {spiel.Heim.Name} - {spiel.Auswaerts.Name}");
    }
}