using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_OOP
{
    internal class HireDate
    {
        #region Attributes
        private int day;
        private int month;
        private int year;
        #endregion

        #region Properties
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        #endregion

        #region Constructors
        public HireDate(int day, int month, int year)
        {
            if (day < 1 || day > 31)
                throw new ArgumentOutOfRangeException(nameof(day), "Day must be between 1 and 31.");
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
            if (year < 1900 || year > DateTime.Now.Year)
                throw new ArgumentOutOfRangeException(nameof(year), "Year must be a valid year.");
            this.day = day;
            this.month = month;
            this.year = year;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"{day:D2}/{month:D2}/{year}";
        }

        public DateTime ToDateTime()
        {
            return new DateTime(year, month, day);
        }
        #endregion
    }
}
