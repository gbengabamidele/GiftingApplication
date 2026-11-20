using Service.DTO;
using System;
using System.Collections.Generic;
using System.Text;
namespace Service.Contract
{
    public interface IProductsService
    {
        Response AddProducts(ProductDTO product);
        public ProductResponse GetAllProducts();
        Response UpdateProducts(ProductDTO product);
    }
}
