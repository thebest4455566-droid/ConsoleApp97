using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp97
{
    internal class LiberaryUser:User
    {
        public string Phone {  get; set; }
        public LiberaryCard Card { get; set; }
        public List<Book> BorrowedBooks { get; }= new List<Book>();
        public LiberaryUser(string name,string phone)
        {
              Name = name;
            Phone=phone;
            Card = new LiberaryCard();
        }
        
      
        public void BorrowBook( string isbn, Liberary liberary)
        {
            liberary.BorrowBook(Card.Number, isbn);
        }
        public void returnbook(string isbn,Liberary liberary)
        {
            liberary.returnbook(Card.Number, isbn);
        }
        public void DisplayMybooks()
        {
            if(BorrowedBooks.Count==0)
            {
                Console.WriteLine( " No borrowed books");
                return;
            }
            foreach(var b in BorrowedBooks)
            {
                Console.WriteLine( b);
            }
        }
    }
}
