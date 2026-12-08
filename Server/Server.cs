using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class Server
    {
        Socket? osluskujuciSoket = null;
        ClientHandler klijent = null;
        // ovo ce nam trebati i na strani klijenta - pa cemo zato to izdvojiti u posebnu klasu u projektu koji je zajednicki
        //NetworkStream? networkStream = null;
        //StreamReader? reader = null;
        //StreamWriter? writer = null;

        public void PokreniServer()
        {
            try
            {
                osluskujuciSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9999); //iz System.Net 
                osluskujuciSoket.Bind(endpoint);
                osluskujuciSoket.Listen(10);

                PrihvatiKlijenta();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Greska prilikom pokretanja servera: " + ex.Message);
            }
        }

        public void PrihvatiKlijenta()
        {
            try
            {
                Socket soketZaKlijenta = osluskujuciSoket.Accept();
                Debug.WriteLine("Klijent je povezan: " + soketZaKlijenta.RemoteEndPoint.ToString());
                klijent = new ClientHandler(soketZaKlijenta, this);
                klijent.ObradiZahteveKlijenta();
                Debug.WriteLine("Kraj rada sa klijentom.");

                //networkStream = new NetworkStream(klijentskiSoket);
                //reader = new StreamReader(networkStream);
                //writer = new StreamWriter(networkStream);
                //writer.AutoFlush = true;
                //ObradiZahteveKlijenta();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Greska prilikom prihvatanja klijenta: " + ex.Message);
            }
        }


        public void ZaustaviServer()
        {
            try
            {
                // Rucno zatvaranje resursa, obrnutim redosledom od otvaranja
                //writer?.Close();
                //reader?.Close();
                //networkStream?.Close();
                klijent?.ZatvoriSoket();
                osluskujuciSoket?.Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Greska prilikom zatvaranja servera: " + ex.Message);
            }
        }

        internal void UkloniKlijenta(ClientHandler clientHandler)
        {
            klijent = null;
        }

        //private void ObradiZahteveKlijenta()
        //{
        //    Debug.WriteLine("Obradjujem zahteve klijenta...");
        //    //cekanje poruke, procesuiranje, slanje odgovora ...
        //    //ovo moze da bude veoma dugacak proces, pa je bolje odvojiti ga u posebnu klasu
        //    //radi preglednosti i daljeg rada 
        //}
    }
}
