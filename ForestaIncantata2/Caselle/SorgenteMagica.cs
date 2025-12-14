using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class SorgenteMagica : CasellaMagica
    {
        event EventHandler<SpostamentoEventArgs> spostamentoEH;
        public SorgenteMagica(EventHandler<SpostamentoEventArgs> spostamentoEH, StampaDelegato sd) : base("Sorgente Magica", sd)
        {
            this.spostamentoEH += spostamentoEH;
        }

        public override void GiungiSuCasella(int numGiocatore)
        {
            funzioneStampa?.Invoke($"[Giocatore {numGiocatore}] Sei caduto nella {Nome}, + 3 caselle");
            spostamentoEH?.Invoke(this, new SpostamentoEventArgs(3, numGiocatore));
        }
    }
}
