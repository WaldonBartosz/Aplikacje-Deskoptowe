using System;
using System.Collections.Generic;
using System.Text;

namespace Pilot
{
    class Wentylator : Urzadzenie
    {
        public int Bieg = 1;
        public override void ZwiekszUstawienie()
        {
            if (Wlaczone && Bieg < 3)
            {
                Bieg = Bieg + 1;
            }
        }
    }
}
