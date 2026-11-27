using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Kalkulator.Zajednicki;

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

    // Obradjujemo zahteve dok klijent ne zatvori konekciju (ReadLine tada vraca null).
    Console.WriteLine("Cekam na poruku od klijenta!");
    string? porukaOdKlijenta;
    while ((porukaOdKlijenta = reader.ReadLine()) != null)
    {
        Console.WriteLine("Pristigao je zahtev od klijenta");
        Odgovor odgovor = new Odgovor();

        try
        {
            Zahtev zahtev = JsonSerializer.Deserialize<Zahtev>(porukaOdKlijenta);

            switch (zahtev.Operacija)
            {
                case Operacija.Saberi:
                    odgovor.Rezultat = zahtev.Broj1 + zahtev.Broj2;
                    break;
                case Operacija.Oduzmi:
                    odgovor.Rezultat = zahtev.Broj1 - zahtev.Broj2;
                    break;
                case Operacija.Podeli:
                    if (zahtev.Broj2 == 0)
                    {
                        odgovor.Uspesno = false;
                        odgovor.PorukaOGresci = "Nije moguce deljenje sa nulom!";
                        break;
                    }
                    // (double) da ne bi bilo celobrojno deljenje (7 / 2 = 3)
                    odgovor.Rezultat = (double)zahtev.Broj1 / zahtev.Broj2;
                    break;
                default:
                    odgovor.Uspesno = false;
                    odgovor.PorukaOGresci = "Operacija nije podrzana!";
                    break;
            }
        }
        catch (Exception e)
        {
            // Bilo koja greska pri obradi zahteva (npr. neispravan JSON ili "null")
            // ne sme da obori server - logujemo i javljamo gresku klijentu.
            Console.WriteLine("Greska pri obradi zahteva: " + e.Message);
            odgovor.Uspesno = false;
            odgovor.PorukaOGresci = "Greska pri obradi zahteva!";
        }

        writer.WriteLine(JsonSerializer.Serialize(odgovor));
        Console.WriteLine("Odgovor je poslat klijentu!");
    }

    Console.WriteLine("Klijent je zatvorio konekciju.");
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
    Console.WriteLine("Server je zaustavljen.");
}

Console.WriteLine("Pritisnite taster za kraj!");
Console.ReadLine();
