using Library.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Interfaces
{
    public interface IBookAdmin
    {
        public bool AddBook(Book book);
        public bool RemoveBook();
        public bool UpdateBook(Book book);
        public List<Book> GetAllBooks();
    }
}
