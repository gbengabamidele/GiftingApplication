using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Contract
{
    public interface IProductsRepository
    {
        public bool CreateProducts(Products product);
        public bool UpdateProducts(Products product);
        public List<Products> GetAllProducts();
        public Products? GetProductById(long id);

    }
}