using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal abstract class CasellaBase
    {
        public string Nome { get; }

        public CasellaBase(string nome)
        {
            Nome = nome;
        }

        public abstract void GiungiSuCasella(int numGiocatore);
    }
}
