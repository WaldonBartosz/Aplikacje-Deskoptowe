using System;
using System.Collections.Generic;
using System.Text;

namespace Pilot
{
    class Lampa : Urzadzenie
    {
        public int Jasnosc = 25;
        public override void ZwiekszUstawienie()
        {
            if (Wlaczone && Jasnosc < 100)
            {
                Jasnosc = Jasnosc + 25;
            }
        }
    }
}
