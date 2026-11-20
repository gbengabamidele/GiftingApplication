using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    [Table("Products")]
    public class Products
    {
        public required string ProductName { get; set; }
        public required string ProductType { get; set; }
        public required Decimal ProductPrice { get; set; }
        public required String Color { get; set; }
        public required String Size { get; set; }
        public required String Notes { get; set; }
        public required String Images { get; set; }
        public  DateTime DateCreated { get; set; } 
        public  long Id { get; set; }

   }
}
