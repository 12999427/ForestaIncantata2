using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal abstract class CasellaMagica : CasellaBase
    {
        protected StampaDelegato funzioneStampa;
        public CasellaMagica(string nome, StampaDelegato sd) : base(nome)
        {
            funzioneStampa += sd;
        }
    }
}
