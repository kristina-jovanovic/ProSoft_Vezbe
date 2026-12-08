using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Zajednicki.Komunikacija;

namespace Server
{
    //klasa koja ce da obradi zahteve klijenta
    public class ClientHandler
    {
        private Socket klijentskiSoket;
        private readonly Server server;
        private JsonNetworkSerializer serializer;

        public ClientHandler(Socket klijentskiSoket, Server server)
        {
            this.klijentskiSoket = klijentskiSoket;
            this.server = server;
            serializer = new JsonNetworkSerializer(klijentskiSoket);
        }

        public void ObradiZahteveKlijenta()
        {
            // Implementacija obrade zahteva klijenta
            // Citanje podataka sa klijentskog soketa i slanje odgovora
            Debug.WriteLine("Obrada zahteva klijenta...");
            //....

            try
            {
                Zahtev zahtev = serializer.Receive<Zahtev>();
                Odgovor odgovor = ProcesuirajZahtev(zahtev);
                serializer.Send(odgovor);
            }
            catch (SocketException ex)
            {
                Debug.WriteLine("Komunikacija sa klijentom je prekinuta");
                Debug.WriteLine(">>>SOCKET>>> " + ex.Message);
            }
            catch (IOException ex)
            {
                Debug.WriteLine("Komunikacija sa klijentom je prekinuta");
                Debug.WriteLine(">>>IO>>> " + ex.Message);
            }
            finally
            {
                if (klijentskiSoket.Connected)
                {
                    ZatvoriSoket();
                }
                server.UkloniKlijenta(this);
            }
        }

        private Odgovor ProcesuirajZahtev(Zahtev zahtev)
        {
            Odgovor o = new Odgovor();
            //...
            Debug.WriteLine("Pristigao je zahtev: " + zahtev.Operacija.ToString());
            return o;
        }

        internal void ZatvoriSoket()
        {
            klijentskiSoket.Close();
        }
    }
}
