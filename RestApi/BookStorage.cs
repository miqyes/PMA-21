using System;

namespace restApi
{
    public class BookStorage
    {
        private readonly AppDbContext db;

        public BookStorage(AppDbContext db)
        {
            this.db = db;
        }

        public List<Book> Read()
        {
            return db.Books.ToList();
        }

        public Book? GetById(int id)
        {
            return db.Books.Find(id);
        }

        public bool Exists(int id)
        {
            return db.Books.Any(b => b.Id == id);
        }

        public void Add(Book book)
        {
            db.Books.Add(book);
            db.SaveChanges();
        }

        public void Update(Book book)
        {
            db.Books.Update(book);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            Book? book = db.Books.Find(id);

            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
        }
    }
}