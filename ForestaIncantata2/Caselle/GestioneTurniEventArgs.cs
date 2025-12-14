using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class GestioneTurniEventArgs
    {
        public int turniAggiunti;
        public int numGiocatore;

        public GestioneTurniEventArgs (int turniAggiunti, int numGiocatore)
        {
            this.turniAggiunti = turniAggiunti;
            this.numGiocatore = numGiocatore;
        }
    }
}
