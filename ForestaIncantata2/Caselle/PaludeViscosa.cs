using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class PaludeViscosa : Trappola
    {
        event EventHandler<SpostamentoEventArgs> spostamentoEH;
        public PaludeViscosa(EventHandler<SpostamentoEventArgs> spostamentoEH, StampaDelegato sd) : base("Palude Viscosa", sd)
        {
            this.spostamentoEH += spostamentoEH;
        }

        public override void GiungiSuCasella(int numGiocatore)
        {
            funzioneStampa?.Invoke($"[Giocatore {numGiocatore}] Sei caduto nella {Nome}, turni indietro di 7 caselle");
            spostamentoEH?.Invoke(this, new SpostamentoEventArgs(-7, numGiocatore));
        }
    }
}
