using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer
{
    public class KeyAttribute : Attribute
    {
        public KeyAttribute()
        {
        }

        public KeyAttribute(bool autoIncrement)
        {
            this.AutoIncrement = autoIncrement;
        }

        private bool _AutoIncrement = false;
        public bool AutoIncrement
        {
            get { return _AutoIncrement; }
            set { _AutoIncrement = value; }
        }

    }

    public class ColumnAttribute : Attribute
    {
        public ColumnAttribute(string name, int length)
        {
            this.Name = name;
            this.Length = length;
        }

        public ColumnAttribute(string name)
        {
            this.Name = name;
        }

        public string Name { get; set; }
        public int Length { get; set; }
    }

}
