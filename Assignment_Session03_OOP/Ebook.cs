using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_management_system
{
    internal class Ebook : Book
    {
        #region Attributes
        private float fileSize;
        #endregion

        #region Properties
        public float FileSize
        {
            get { return fileSize; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "File size must be a positive number.");
                fileSize = value;
            }
        }
        #endregion

        #region Constructors
        public Ebook(string title, string author, string isbn, float fileSize) : base(title, author, isbn)
        {
            this.fileSize = fileSize;
        }
        #endregion

        #region Methods
        
        public override string ToString()
        {
            return $"{base.ToString()}, File Size: {fileSize} MB";
        }
        #endregion
    }
}
