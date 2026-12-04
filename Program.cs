namespace ConsoleApp97
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" welcome to the liberary system");
            Liberary liberary = new Liberary();
            
            while (true)
            {
                Console.WriteLine(" are you liberarian or regular user (L/R)");
                char usertype = Console.ReadLine().ToUpper()[0];



                if (usertype == 'L')
                {
                    Console.WriteLine("enter your name");
                    string liberarianname = Console.ReadLine();
                    Librarian l1 = new Librarian(liberarianname);
                    Console.WriteLine($"welcome{l1.Name}");
                    bool back = false;
                    while (back==false)
                    {
                        Console.WriteLine("Please choose to add book (A) /Remove book (R) / Dispaly books (D)");
                        char choice = Console.ReadLine().ToUpper()[0];
                        switch (choice)
                        {
                            case 'A':
                                Console.WriteLine(" enter book title");

                                string bookname = Console.ReadLine();
                                Console.WriteLine(" enter book Auther");
                                string bookAuther = Console.ReadLine();
                                Console.WriteLine(" enter book isbn");
                                string bookISBN = Console.ReadLine();
                                Book book = new Book()
                                {
                                    Title = bookname,
                                    Auther = bookAuther,
                                    ISBN = bookISBN,
                                };
                                l1.AddBook(book, liberary);
                                break;
                            case 'R':
                                Console.WriteLine(" enter  ISBN of the book to remove");
                                string removeISBN= Console.ReadLine();
                                l1.RemoveBook(removeISBN, liberary);
                                break;
                            case 'D':
                                Console.WriteLine(" the book list:");
                                l1.DisplayBooks(liberary);
                                break;
                            case 'V':
                                Console.WriteLine( " the available books:");
                                l1.DisplayAvailableBooks(liberary);
                                break;
                            case 'B':
                                back=true;
                                break;
                                
                            default:
                                Console.WriteLine( " Wrong choice");
                                break;


                        }
                    }
                }
                else if (usertype == 'R')
                {
                    Console.WriteLine(" welcome user ,enter your anme");
                    string name = Console.ReadLine();
                    Console.WriteLine( " enter your phone");
                    string phone=Console.ReadLine();
                    LiberaryUser U1 = new LiberaryUser(name,phone);
                    liberary.RegisterMember(U1);
                    Console.WriteLine($" welcome {U1.Name}");
                    Console.WriteLine( $" your card number is {U1.Card.Number}");
                    bool back = false;
                    while (back==false)
                    {
                        Console.WriteLine("Please choose to  Dispaly books (D) or Borrow Book (B) or display available (v) or return book (R) my book (M) Back (E) ");
                        char choice = Console.ReadLine().ToUpper()[0];
                        switch (choice)
                        {
                            case 'D':
                                Console.WriteLine(" the book list:");
                                U1.DisplayBooks(liberary);
                                break;
                            case 'v':
                                Console.WriteLine( " the available books");
                                U1.DisplayAvailableBooks(liberary);
                                break;
                            case 'B':
                                Console.WriteLine(" enter isbn details to Borrow");

                                string borrowISBN = Console.ReadLine();
                                U1.BorrowBook(borrowISBN, liberary);
                                break;
                            case 'R':
                                Console.WriteLine( " enter ISBN of the book to return");
                                string returnISBN= Console.ReadLine();
                                U1.returnbook(returnISBN, liberary);
                                break;
                            case 'M':
                                  U1.DisplayMybooks();
                                break;
                            case 'E':
                                back=true;
                                break;

                            default:
                                Console.WriteLine( "wrong choice ");
                                break;


                        }
                    }

                }
                else
                {
                    Console.WriteLine(" please enter the correct value(L/R)");

                }


            }
        }
    }
}
