using System;
using System.Collections.Generic;
using System.Text;

namespace Pilot
{
    internal class Pilot
    {
        private Urzadzenie urzadzenie;
        public Pilot(Urzadzenie u)
        {
            urzadzenie = u;
        }
        public void WybierzUrzadzenie(Urzadzenie u)
        {
            urzadzenie = u;
        }
        public void Wlacz()
        {
            urzadzenie.Wlacz();
        }
        public void Wylacz()
        {
            urzadzenie.Wylacz();
        }
        public void Zwieksz()
        {
            urzadzenie.ZwiekszUstawienie();
        }
    }
}
