using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class ProductDTO
    {
        public required string ProductName { get; set; }
        public required string ProductType { get; set; }
        public required Decimal ProductPrice { get; set; }
        public required String Color { get; set; }
        public required String Size { get; set; }
        public required String Notes { get; set; }
        public required String Images { get; set; }
        public  long Id { get; set; }

    }
}
