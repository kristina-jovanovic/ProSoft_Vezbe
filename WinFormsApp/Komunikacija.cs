using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using Zajednicki.Domen;
using Zajednicki.Komunikacija;

namespace Klijent
{
    internal class Komunikacija
    {
        //singleton
        private static Komunikacija instance;
        public static Komunikacija Instance
        {
            get
            {
                if (instance == null) instance = new Komunikacija();
                return instance;
            }
        }
        private Komunikacija()
        {
        }

        private Socket socket;
        private JsonNetworkSerializer serializer;

        public void PoveziSe()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect("127.0.0.1", 9999);
            serializer = new JsonNetworkSerializer(socket);
            Debug.WriteLine("Uspesna konekcija sa serverom.");
        }

        internal Odgovor VratiSveGradove()
        {
            Zahtev zahtev = new Zahtev
            {
                Operacija = Operacija.VratiSveGradove
            };
            serializer.Send(zahtev);
            Odgovor odgovor = serializer.Receive<Odgovor>();
            //if (odgovor.Greska != null)
            //{
            //    throw new Exception(odgovor.Greska);
            //}
            odgovor.Objekat = serializer.ReadType<List<Grad>>(odgovor.Objekat);
            return odgovor;
        }

        internal Odgovor VratiSveOsobe()
        {
            Zahtev zahtev = new Zahtev
            {
                Operacija = Operacija.VratiSveOsobe
            };
            serializer.Send(zahtev);
            Odgovor odgovor = serializer.Receive<Odgovor>();
            //if (odgovor.Greska != null)
            //{
            //    throw new Exception(odgovor.Greska);
            //}
            odgovor.Objekat = serializer.ReadType<List<Osoba>>(odgovor.Objekat);
            return odgovor;
        }

        internal void UbaciViseOsoba(List<Osoba> osobas)
        {
            throw new NotImplementedException();
        }
    }
}
