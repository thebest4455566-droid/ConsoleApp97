using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp97
{
    internal abstract class User
    {
        public string Name { get; set; }
        public void DisplayBooks(Liberary liberary)
        {
            liberary.Display();
        }
        public void DisplayAvailableBooks(Liberary liberary)
        {
            liberary.displayavailable();
        }
       
    }
}
