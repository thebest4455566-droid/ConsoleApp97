using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp97
{
    internal class Book
    {
        public string Title {  get; set; }
        public string Auther { get; set; }
        public string ISBN {  get; set; }
        public bool IsAvailable {  get; set; }
        public DateTime? DueDate {  get; set; }
        public override string ToString()
        {
            string status;
            if(IsAvailable)
            {
                 status = " Available";
            }
            else
            {
                 status = "Borrowed ";
                
            }
            return Title + "|" + Auther + "|" + ISBN + "|" + status;
        }
    }
}
