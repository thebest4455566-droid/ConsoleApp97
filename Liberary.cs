using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp97
{
    internal class Liberary
    {
        private List<Book>books=new List<Book>();
        private List<LiberaryUser>members=new List<LiberaryUser>();
        private int currentbookcoutn = 0;
        private Book[]BorrowedBooks= new Book[50];
        private int cuttentborrowbookcount = 0;

        public void RegisterMember(LiberaryUser u)
        {
            members.Add(u);
        }
        public LiberaryUser findmember(int card)
        {
            foreach(var m in members)
            {
                if (m.Card.Number == card)
                    return m;
            }
            return null;
        }
        public Book findbook(string isbn)
        {
            foreach(var b in books)
            {
                if(b.ISBN == isbn) return b;
            }
            return null;
        }
        public void Display()
        {
            if(books.Count == 0)
            {
                Console.WriteLine( " No books");
                return;
            }
            foreach(var b in books)
            {
                Console.WriteLine( b);
            }
        }
        public void Add(Book book)
        {
            if(findbook(book.ISBN)!=null)
            {
                books.Add(book);
                Console.WriteLine( " book added suceesfuly");
            }
            else
            {
                Console.WriteLine( "liberary is fulled , can add new books");
            }
        }
        public void Remove(string isbn)
        {
            Book b = findbook(isbn);
            if(b==null)
            {
                Console.WriteLine( " Book not found");
                return;
            }
            if(!b.IsAvailable)
            {
                Console.WriteLine( " cant remove aborrowed book");
                return;
            }
            books.Remove(b);
            Console.WriteLine( " book removed ");
        }
        public void displayavailable()
        {
            bool found=false;
            foreach(var b in books)
            {
                if(b.IsAvailable==true)
                {
                    Console.WriteLine( b);
                    found= true;
                }
            }
            if(found==false)
            {
                Console.WriteLine( " no available books");
            }
        }
        public void BorrowBook(int cardNumber,string isbn)
        {
            LiberaryUser m=findmember(cardNumber);
            if (m == null)
            {
                Console.WriteLine( " invalid card");
                return;
            }
            Book b = findbook(isbn);
            if( b==null )
            {
                Console.WriteLine( " book not found ");
                return;
            }
            if(!b.IsAvailable)
            {
                Console.WriteLine( " book is not available");
                return;
            }
            if(m.BorrowedBooks.Count>=5)
            {
                Console.WriteLine( " Borrow limit reached(5)");
                return;
            }
            b.IsAvailable = false;
            b.DueDate = DateTime.Now;
            m.BorrowedBooks.Add(b);
            Console.WriteLine( " borrowed succesfully");
        }
        public void returnbook(int cardNumber,string isbn)
        {
            LiberaryUser m=findmember(cardNumber);
            if(m== null)
            {
                Console.WriteLine( " invalid card");
                return;
            }
            Book b = null;
            foreach(var x in m.BorrowedBooks)
            {
                if(x.ISBN==isbn)
                {
                    b = x;
                }

            }
            if(b==null)
            {
                Console.WriteLine( " you didnt borrow this book");
                return;
            }
            if(b.DueDate<DateTime.Now)
            {
                Console.WriteLine( " late");
            }
            m.BorrowedBooks.Remove(b);
            b.IsAvailable=true;
            b.DueDate = null;
            Console.WriteLine( " book returned ");
        }
        

    }
}
