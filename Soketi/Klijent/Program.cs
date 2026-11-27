using System.Net.Sockets;
using System.Text.Json;
using Zajednicki;

// Deklarisane van try bloka da bi bile dostupne u finally bloku.
Socket? soket = null;
NetworkStream? networkStream = null;
StreamReader? reader = null;
StreamWriter? writer = null;

try
{
    Console.WriteLine("Povezujemo se sa serverom!");

    soket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    soket.Connect("127.0.0.1", 9999);
    Console.WriteLine("Uspesno povezivanje sa serverom!");
    Console.WriteLine($"Nas ep: {soket.LocalEndPoint}, a povezali smo se sa: {soket.RemoteEndPoint}");

    networkStream = new NetworkStream(soket);
    reader = new StreamReader(networkStream);
    writer = new StreamWriter(networkStream);
    writer.AutoFlush = true;

    Poruka poruka = new();
    Console.WriteLine("Unesi naslov poruke:");
    poruka.Naslov = Console.ReadLine();
    Console.WriteLine("Unesi tekst poruke:");
    poruka.Tekst = Console.ReadLine();

    string porukaJson = JsonSerializer.Serialize(poruka);
    writer.WriteLine(porukaJson);

    string? odgovorOdServeraJson = reader.ReadLine();
    Poruka? odgovorOdServera = JsonSerializer.Deserialize<Poruka>(odgovorOdServeraJson);

    Console.WriteLine("Stigao je odgovor od servera!");
    Console.WriteLine($"Odgovor: {odgovorOdServera.Naslov} {odgovorOdServera.Tekst}");
}
catch (IOException)
{
    Console.WriteLine("Doslo je do greske u komunikaciji!");
}
catch (SocketException e)
{
    Console.WriteLine("Greska pri povezivanju sa serverom! " + e.Message);
}
finally
{
    // Rucno zatvaranje resursa, obrnutim redosledom od otvaranja.
    writer?.Close();
    reader?.Close();
    networkStream?.Close();
    soket?.Close();
}

Console.WriteLine("Unesite enter za kraj!");
Console.ReadLine();
