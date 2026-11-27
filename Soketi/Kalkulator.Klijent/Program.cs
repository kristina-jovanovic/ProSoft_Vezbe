using Kalkulator.Zajednicki;
using System.Net.Sockets;
using System.Text.Json;

// Promenljive su deklarisane van try bloka da bi bile dostupne u finally bloku,
// gde rucno zatvaramo resurse.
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

    while (true)
    {
        Zahtev zahtev = new Zahtev();

        Console.WriteLine();
        Console.WriteLine("Unesi broj 1 (ili 'kraj' za izlaz):");
        string? unos = Console.ReadLine();
        if (unos == null || unos.Trim().ToLower() == "kraj")
        {
            break;
        }

        int broj1;
        while (!int.TryParse(unos, out broj1))
        {
            Console.WriteLine("Neispravan broj, pokusajte ponovo:");
            unos = Console.ReadLine();
        }
        zahtev.Broj1 = broj1;

        Console.WriteLine("Unesi broj 2:");
        int broj2;
        while (!int.TryParse(Console.ReadLine(), out broj2))
        {
            Console.WriteLine("Neispravan broj, pokusajte ponovo:");
        }
        zahtev.Broj2 = broj2;

        // Meni sa operacijama
        Console.WriteLine("Izaberite operaciju:");
        foreach (Operacija op in Enum.GetValues<Operacija>())
        {
            Console.WriteLine($"  {(int)op} - {op}");
        }

        int izbor;
        while (!int.TryParse(Console.ReadLine(), out izbor)
               || !Enum.IsDefined((Operacija)izbor))
        {
            Console.WriteLine("Neispravan izbor, unesite broj iz menija:");
        }
        zahtev.Operacija = (Operacija)izbor;

        string porukaJson = JsonSerializer.Serialize(zahtev);
        writer.WriteLine(porukaJson);

        string? odgovorOdServeraJson = reader.ReadLine();
        if (odgovorOdServeraJson == null)
        {
            // ReadLine vraca null kada je druga strana zatvorila konekciju
            Console.WriteLine("Server je zatvorio konekciju.");
            break;
        }

        Odgovor? odgovorOdServera = JsonSerializer.Deserialize<Odgovor>(odgovorOdServeraJson);
        if (odgovorOdServera == null)
        {
            Console.WriteLine("Server je poslao prazan odgovor.");
            continue;
        }

        if (odgovorOdServera.Uspesno)
        {
            string operacijaSimbol = zahtev.Operacija switch
            {
                Operacija.Saberi => "+",
                Operacija.Oduzmi => "-",
                Operacija.Podeli => "/"
            };
            Console.WriteLine($"{zahtev.Broj1} {operacijaSimbol} {zahtev.Broj2} = {odgovorOdServera.Rezultat}");
        }
        else
        {
            Console.WriteLine("Doslo je do greske!");
            Console.WriteLine(odgovorOdServera.PorukaOGresci);
        }
    }
}
catch (IOException)
{
    Console.WriteLine("Doslo je do greske u komunikaciji!");
}
catch (SocketException e)
{
    Console.WriteLine("Greska pri povezivanju sa serverom! " + e.Message);
}
catch (JsonException)
{
    Console.WriteLine("Server je poslao neispravnu poruku!");
}
finally
{
    // ?. jer neki od njih mozda nisu ni kreirani (npr. Connect nije uspeo).
    writer?.Close();
    reader?.Close();
    networkStream?.Close();
    soket?.Close();
    Console.WriteLine("Konekcija je zatvorena.");
}

Console.WriteLine("Unesite enter za kraj!");
Console.ReadLine();
