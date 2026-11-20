using Dapper.Contrib.Extensions;
using Entities;
using Microsoft.Data.SqlClient;
using Repository.Config;
using Repository.Persistence.Contract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Persistence.Concrete
{
    public class ProductsRepository : IProductsRepository

    {
        ISQLConnectionConfig _sqlConnectionConfig;
        public ProductsRepository(ISQLConnectionConfig sqlConnectionConfig)
        {
            _sqlConnectionConfig = sqlConnectionConfig;
        }

        public bool CreateProducts(Products product)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var insertProduct = conn.Insert(product);
                if (insertProduct > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {

                return false;
            }

        }

        public bool UpdateProducts(Products product)
        {
            try
            {
                using var conn =
                _sqlConnectionConfig.CreateConnection();
                var updateProduct = conn.Update(product);
                return updateProduct;

            }
            catch (Exception)
            {

                return false;
            }
        }

        public List<Products> GetAllProducts()
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var products = conn.GetAll<Products>();
                return products.ToList();

            }
            catch (Exception)
            {

                return new List<Products>();
            }

        }
        public Products? GetProductById(long id)
        {
            try
            {
                using var conn = _sqlConnectionConfig.CreateConnection();
                var product = conn.Get<Products>(id);
                return product;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    }

