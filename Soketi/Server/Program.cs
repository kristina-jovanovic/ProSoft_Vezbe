using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Zajednicki;

Console.WriteLine("Pokretanje servera!");

// Deklarisane van try bloka da bi bile dostupne u finally bloku.
Socket? osluskujuciSoket = null;
Socket? klijentskiSoket = null;
NetworkStream? networkStream = null;
StreamReader? reader = null;
StreamWriter? writer = null;

try
{
    osluskujuciSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9999);
    osluskujuciSoket.Bind(endpoint);

    osluskujuciSoket.Listen();
    Console.WriteLine("Server je pokrenut!");

    klijentskiSoket = osluskujuciSoket.Accept();
    Console.WriteLine("Klijent je povezan!");
    Console.WriteLine($"Povezao se klijent: {klijentskiSoket.RemoteEndPoint}, nas endpoint: {klijentskiSoket.LocalEndPoint}");

    networkStream = new NetworkStream(klijentskiSoket);
    reader = new StreamReader(networkStream);
    writer = new StreamWriter(networkStream);
    writer.AutoFlush = true;

    Console.WriteLine("Cekam na poruku od klijenta!");
    string? porukaOdKlijenta = reader.ReadLine();
    Console.WriteLine(porukaOdKlijenta);

    Poruka? poruka = JsonSerializer.Deserialize<Poruka>(porukaOdKlijenta);
    Console.WriteLine($"Pristigla je poruka od klijenta: {poruka.Naslov} {poruka.Tekst}");

    Poruka odgovor = new Poruka();
    odgovor.Naslov = "Odgovor od servera!";
    odgovor.Tekst = $"Pristigla je poruka {poruka.Tekst}";

    writer.WriteLine(JsonSerializer.Serialize(odgovor));
    Console.WriteLine("Odgovor je poslat klijentu!");
}
catch (IOException e)
{
    Console.WriteLine("Doslo je do greske u komunikaciji! " + e.Message);
}
catch (SocketException e)
{
    Console.WriteLine("Doslo je do greske prilikom pokretanja servera! " + e.Message);
}
finally
{
    // Rucno zatvaranje resursa, obrnutim redosledom od otvaranja.
    writer?.Close();
    reader?.Close();
    networkStream?.Close();
    klijentskiSoket?.Close();
    osluskujuciSoket?.Close();
}

Console.WriteLine("Pritisnite taster za kraj!");
Console.ReadLine();
