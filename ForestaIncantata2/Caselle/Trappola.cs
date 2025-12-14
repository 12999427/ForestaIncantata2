using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForestaIncantata2.Caselle
{
    internal abstract class Trappola : CasellaMagica
    {
        public Trappola(string nome, StampaDelegato sd) : base("Trappola " + nome, sd)
        {
        }
    }
}
