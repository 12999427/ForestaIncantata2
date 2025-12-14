using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class AmicoDellaForesta : CasellaMagica
    {
        event EventHandler<SpostamentoEventArgs> spostamentoEH;

        public AmicoDellaForesta(EventHandler<SpostamentoEventArgs> spostamentoEH, StampaDelegato sd) : base("Amico Della Foresta", sd)
        {
            this.spostamentoEH += spostamentoEH;
        }

        public override void GiungiSuCasella(int numGiocatore)
        {
            funzioneStampa?.Invoke($"[Giocatore {numGiocatore}] Sei caduto nella {Nome}, avanti di 5 caselle");
            spostamentoEH?.Invoke(this, new SpostamentoEventArgs(5, numGiocatore));
        }
    }
}
