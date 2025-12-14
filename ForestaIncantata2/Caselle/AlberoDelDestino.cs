using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class AlberoDelDestino : CasellaMagica
    {
        event EventHandler<GestioneTurniEventArgs> gestioneTurniEH;
        
        public AlberoDelDestino(EventHandler<GestioneTurniEventArgs> gestioneTurniEH, StampaDelegato sd) : base("Albero Del Destino", sd)
        {
            this.gestioneTurniEH += gestioneTurniEH;
        }

        public override void GiungiSuCasella(int numGiocatore)
        {
            funzioneStampa?.Invoke($"[Giocatore {numGiocatore}] Sei caduto nella {Nome}, ritiri dadi");
            gestioneTurniEH?.Invoke(this, new GestioneTurniEventArgs(1, numGiocatore));
        }
    }
}
