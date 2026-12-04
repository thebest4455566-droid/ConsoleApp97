using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp97
{
    internal class LiberaryCard
    {
        private static int counter = 1000;
        public int Number { get; }
        public LiberaryCard()
        {
            Number = ++counter;
        }
    }
}
