using ForestaIncantata2.Caselle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2
{
    internal class ForestaIncantata
    {
        List<int> GiocatoriPos;
        List<int> GiocatoriTurni;
        int numeroCaselle;
        List<CasellaBase> Caselle;
        Random random = new Random();
        StampaDelegato funzioneStampa;

        public ForestaIncantata(StampaDelegato funzioneStampa, int numeroCaselle=50)
        {
            this.funzioneStampa = funzioneStampa;
            this.numeroCaselle = numeroCaselle;
            GiocatoriPos = new List<int>() { 0, 0 };
            GiocatoriTurni = new List<int>() { 1, 0 };
            Caselle = new List<CasellaBase>();

            for (int i = 0; i< numeroCaselle; i++)
            {
                if (i != 0 && (i+1) % 7 == 0)
                {
                    Caselle.Add(new SorgenteMagica(Spostamento, funzioneStampa));
                }
                else
                {
                    switch (i)
                    {
                        case 11:
                            Caselle.Add(new RagnatelaGigante(GestisciTurni, funzioneStampa));
                            break;
                        case 25:
                            Caselle.Add(new PaludeViscosa(Spostamento, funzioneStampa));
                            break;
                        case 33:
                        case 14:
                            Caselle.Add(new AmicoDellaForesta(Spostamento, funzioneStampa));
                            break;
                        case 17:
                            Caselle.Add(new AlberoDelDestino(GestisciTurni, funzioneStampa));
                            break;
                        default:
                            Caselle.Add(new CasellaGenerica());
                            break;
                    }
                }
            }
        }

        public int TiraDado()
        {
            return random.Next(1, 7);
        }

        public int EffettuaTurno(int dado)
        {
            int numGiocatore = OttieniNumeroGiocatoreAttuale();

            MuoviGiocatore(numGiocatore, dado);

            //funzioneStampa?.Invoke($"|{GiocatoriTurni[0]}|{GiocatoriTurni[1]}");
            GiocatoriTurni[numGiocatore] -= 1;
            GiocatoriTurni[1-numGiocatore] += 1;

            return dado;
        }

        public int ControllaVittoria()
        {
            if (GiocatoriPos[0] >= numeroCaselle - 1)
                return 0;
            else if (GiocatoriPos[1] >= numeroCaselle - 1)
                return 1;
            else
                return -1;
        }

        private void MuoviGiocatore(int numGiocatore, int numCaselle)
        {
            GiocatoriPos[numGiocatore] = Math.Min(GiocatoriPos[numGiocatore] + numCaselle, numeroCaselle-1);
            if (GiocatoriPos[numGiocatore] >= numeroCaselle - 1)
                return;

            Caselle[GiocatoriPos[numGiocatore]].GiungiSuCasella(numGiocatore);
        }

        public void Spostamento(object? sender,  SpostamentoEventArgs e)
        {
            MuoviGiocatore(e.numGiocatore, e.numCaselle);
        }

        public void GestisciTurni(object? sender, GestioneTurniEventArgs e)
        {
            GiocatoriTurni[e.numGiocatore] += e.turniAggiunti;
        }


        public int OttieniNumeroGiocatoreAttuale()
        {
            int indiceMax = 0;
            for (int i = 1; i < GiocatoriTurni.Count; i++)
            {
                if (GiocatoriTurni[indiceMax] < GiocatoriTurni[i])
                    indiceMax = i;
            }

            return indiceMax;
        }

        public char OttieniImmagineCella (int numCella)
        {
            if (Caselle[numCella] is CasellaMagica)
                return '@';
            else
                return '■';
        }

        public int OttieniPosGiocatore(int numGiocatore)
        {
            return GiocatoriPos[numGiocatore];
        }

    }
}