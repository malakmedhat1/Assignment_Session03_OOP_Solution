using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_management_system
{
    internal class PrintedBook : Book
    {
        #region Attributes
        private int pageCount;
        #endregion

        #region Properties
        public int PageCount
        {
            get { return pageCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Page count must be a positive number.");
                pageCount = value;
            }
        }
        #endregion

        #region Constructors
        public PrintedBook(string title, string author, string isbn, int pageCount) : base(title, author, isbn)
        {
            this.pageCount = pageCount;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"{base.ToString()}, Page Count: {pageCount}";
        }
        #endregion
    }
}
