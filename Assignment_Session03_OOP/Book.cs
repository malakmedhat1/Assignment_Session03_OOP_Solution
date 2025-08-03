using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_management_system
{
    internal class Book 
    {
        #region Attributes
        private string title;
        private string author;
        private string isbn;
        #endregion

        #region Properties
        public string Title
        {
            get { return title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be null or empty.", nameof(value));
                title = value;
            }
        }
        public string Author
        {
            get { return author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be null or empty.", nameof(value));
                author = value;
            }
        }
        public string ISBN
        {
            get { return isbn; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ISBN cannot be null or empty.", nameof(value));
                isbn = value;
            }
        }
        #endregion

        #region Constructors

        public Book(string title, string author, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Title: {title}, Author: {author}, ISBN: {isbn}";
        }

        #endregion
    }
}
