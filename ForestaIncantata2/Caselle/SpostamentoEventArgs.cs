using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal class SpostamentoEventArgs
    {
        public int numCaselle;
        public int numGiocatore;

        public SpostamentoEventArgs(int numCaselle, int numGiocatore)
        {
            this.numCaselle = numCaselle;
            this.numGiocatore = numGiocatore;
        }
    }
}
