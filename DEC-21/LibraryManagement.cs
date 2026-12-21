using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class LibraryManagement
    {
       
            public int BookId { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public bool IsAvailable { get; set; }

            public LibraryManagement(int bookId, string title, string author)
            {
                BookId = bookId;
                Title = title;
                Author = author;
                IsAvailable = true;
            }

          
            public void BorrowBook()
            {
                if (IsAvailable)
                {
                    IsAvailable = false;
                    Console.WriteLine($"{Title} borrowed successfully.");
                }
                else
                {
                    Console.WriteLine($"{Title} is already borrowed.");
                }
            }

            public void ReturnBook()
            {
                if (!IsAvailable)
                {
                    IsAvailable = true;
                    Console.WriteLine($"{Title} returned successfully.");
                }
                else
                {
                    Console.WriteLine($"{Title} is already available.");
                }
            }

      
            public void DisplayDetails()
            {
              
                Console.WriteLine($"Book ID: {BookId}");
                Console.WriteLine($"Title: {Title}");
                Console.WriteLine($"Author: {Author}");
                Console.WriteLine($"Available: {IsAvailable}");
            }
        }
    }

