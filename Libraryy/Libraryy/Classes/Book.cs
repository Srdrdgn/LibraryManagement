using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Classes
{
    public class Book
    {
        int Pages;
        string Title;
        DateTime PublicationDate;
        string Author;
        bool Available;
        string Description;
        string Genre;

        public Book(int pages, string title, DateTime publicationDate, string author, bool available, string description, string genre)
        {
            Pages1 = pages;
            Title1 = title;
            PublicationDate1 = publicationDate;
            Author1 = author;
            Available1 = available;
            Description1 = description;
            Genre1 = genre;
        }

        public int Pages1 { get => Pages; set => Pages = value; }
        public string Title1 { get => Title; set => Title = value; }
        public DateTime PublicationDate1 { get => PublicationDate; set => PublicationDate = value; }
        public string Author1 { get => Author; set => Author = value; }
        public bool Available1 { get => Available; set => Available = value; }
        public string Description1 { get => Description; set => Description = value; }
        public string Genre1 { get => Genre; set => Genre = value; }
    }
}
