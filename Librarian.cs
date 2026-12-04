using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp97
{
    internal class Librarian:User
    {
        public int EmployeeNumber {  get; set; }
        public Librarian(string name)
        {
            Name = name;

        }
        public void AddBook(Book newbook,Liberary liberary)
        {
            liberary.Add(newbook);
        }
        public void RemoveBook(string isbn,Liberary liberary)
        {
            liberary.Remove(isbn);
        }
    }
}
