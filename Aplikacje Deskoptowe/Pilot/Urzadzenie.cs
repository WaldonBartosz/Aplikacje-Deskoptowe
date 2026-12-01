using System;
using System.Collections.Generic;
using System.Text;

namespace Pilot
{
    public abstract class Urzadzenie
    {
        public bool Wlaczone = false;
        public void Wlacz()
        {
            Wlaczone = true;
        }
        public void Wylacz()
        {
            Wlaczone = false;
        }
        public abstract void ZwiekszUstawienie();
    }
}
