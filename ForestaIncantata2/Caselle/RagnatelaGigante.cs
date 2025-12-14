using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class RagnatelaGigante : Trappola
    {
        event EventHandler<GestioneTurniEventArgs> gestioneTurniEH;
        public RagnatelaGigante(EventHandler<GestioneTurniEventArgs> gestioneTurniEH, StampaDelegato sd) : base("Ragnatela Gigante", sd)
        {
            this.gestioneTurniEH += gestioneTurniEH;
        }

        public override void GiungiSuCasella(int numGiocatore)
        {
            funzioneStampa?.Invoke($"[Giocatore {numGiocatore}] Sei caduto nella {Nome}, perdi un turno");
            gestioneTurniEH?.Invoke(this, new GestioneTurniEventArgs(-1, numGiocatore));
        }
    }
}
