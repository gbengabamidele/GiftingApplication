using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DTO
{
    public class ProductResponse : Response 
    {
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
    }
}
