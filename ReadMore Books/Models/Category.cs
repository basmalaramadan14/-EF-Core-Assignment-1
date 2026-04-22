using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadMore_Books.Models
{
  
        public class Category
        {
            public int Id { get; set; }

            public string Name { get; set; }
            public string Description { get; set; }
            public bool IsActive { get; set; }

            // Navigation Property
            public List<Book> Books { get; set; }
        }
    }
