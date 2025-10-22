// See https://aka.ms/new-console-template for more information
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Xml.Linq;

namespace APT_1st_Module_HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library lib = new Library();

            AddBook("Friend", "Anonim", "978-5-389-07447-6", 3);
            AddBook("Foe", "Antianonim", "4444-4444", 1);

            RegReader("452", "Joshua");
            RegReader("648", "Ovuvuevuevue Enyetuenwuevue Ugbemugbem osas");

            Write();

            RemoveBook("Foe", "Antianonim");
            UnregReader("452");

            AddBook("Long time", "Oleg", "342-4-546-23456-2", 1);

            BookExtradition("Friend", "Anonim");
            BookReturn("Foe", "Antianonim");
            BookReturn("Long time", "Oleg");

            Write();
            void AddBook(string _name, string _author, string _ISBN, int _amount)
            {
                Console.WriteLine("ADDBOOK:");
                int i = -1;
                i = lib._books.FindIndex(obj => obj._name == _name && obj._author == _author);
                if (i >= 0) { Console.WriteLine($"{lib._books[i]._name} {lib._books[i]._author} book is already exist"); return; }
                Book book = new Book()
                {
                    _name = _name,
                    _author = _author,
                    _ISBN = _ISBN,
                    _amount = _amount
                };
                lib._books.Add(book); Console.WriteLine($"{book._amount} BOOK {book._name} {book._author} Added!");
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }
            void RemoveBook(string _name, string _author) {
                Console.WriteLine("REMOVEBOOK:");
                int i = -1;
                i = lib._books.FindIndex(obj => obj._name == _name && obj._author == _author);
                if (i >= 0) { Console.WriteLine($"BOOK {lib._books[i]._name} {lib._books[i]._author} Removed!"); lib._books.RemoveAt(i); } else { Console.WriteLine($"{lib._books[i]._name} {lib._books[i]._author} book is missing"); }
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }
            void RegReader(string _id, string _name) {
                Console.WriteLine("REMOVEREADER:");
                int i = -1;
                i = lib._readers.FindIndex(obj => obj._id == _id);
                if (i >= 0) { Console.WriteLine($"{ lib._readers[i]._id} { lib._readers[i]._name} reader is already exist"); return; }
                Reader reader = new Reader()
                {
                    _id = _id,
                    _name = _name,
                };
                lib._readers.Add(reader); Console.WriteLine($"READER {reader._name} Registered!");
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }
            void UnregReader(string _id) {
                Console.WriteLine("REMOVEREADER:");
                int i = -1;
                i = lib._readers.FindIndex(obj => obj._id == _id);
                if (i >= 0) { Console.WriteLine($"READER {lib._readers[i]._name} Unregistered!"); lib._readers.RemoveAt(i); } else { Console.WriteLine($"{lib._readers[i]._id} {lib._readers[i]._name} reader is missing"); }
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }
            void BookExtradition(string _name, string _author) {
                Console.WriteLine("BOOKEXTRADITION:");

                int i = -1;
                i = lib._books.FindIndex(obj => obj._name == _name && obj._author == _author);

                if (i >= 0) {
                    if (lib._books[i]._amount > 0) {
                        lib._books[i]._amount--; Console.WriteLine($"One {lib._books[i]._name} {lib._books[i]._author} Extracted!");
                    }
                    else { Console.WriteLine("Out of stock"); }
                } 
                else { Console.WriteLine("This book is missing"); }
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }
            void BookReturn(string _name, string _author) {
                Console.WriteLine("BOOKRETURN:");

                int i = -1;
                i = lib._books.FindIndex(obj => obj._name == _name && obj._author == _author);

                if (i >= 0)
                {
                    lib._books[i]._amount++; Console.WriteLine($"One {lib._books[i]._name} {lib._books[i]._author} Returned!");
                }
                else { Console.WriteLine($"{_name} {_author} book is missing"); }
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");
            }

            void Write()
            {
                Console.WriteLine("OUT:");
                for (int i = 0; i < lib._books.Count; i++) {
                    Console.WriteLine($"BOOK:{lib._books[i]._name}\t{lib._books[i]._author}\t{lib._books[i]._amount} left");
                }
                Console.WriteLine();
                for (int i = 0; i < lib._readers.Count; i++)
                {
                    Console.WriteLine($"READER:{lib._readers[i]._id}\t{lib._readers[i]._name}");
                }
                Console.WriteLine();
                Console.WriteLine($"Books - {lib._books.Count};\tReaders - {lib._readers.Count};");
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                Console.WriteLine("\n\n");

            }


        }

        

        class Book()
        {
            public string _name = "";
            public string _author = "";
            public string _ISBN = "";
            public int _amount = 0;
        }
        class Reader()
        {
            public string _id = "";
            public string _name = "";
        }
        class Library()
        {
            public List<Book> _books = new List<Book>();
            public List<Reader> _readers = new List<Reader>();
        }
    }
    
}
