using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingLab.Console.Utilities
{
    public static class Generator
    {
        public static int GenerateID()
        {
            Random rnd = new Random();
            return rnd.Next(1,1000);
        }
    }
}
