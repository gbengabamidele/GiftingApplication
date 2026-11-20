using Repository.Persistence.Contract;
using Service.Contract;
using Service.DTO;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Service.Concrete
{
    public class ProductsService : IProductsService
    {
        IProductsRepository _productsRepository;
        IUserRepository _userRepository;
        public ProductsService(IProductsRepository productsRepository, IUserRepository userRepository)
        {
            _productsRepository = productsRepository;
            _userRepository = userRepository;
        }
        public Response AddProducts(ProductDTO product)
        {
            try
            {
                var ProductsEntity = new Entities.Products
                {
                    ProductName = product.ProductName,
                    ProductPrice = product.ProductPrice,
                    ProductType = product.ProductType,
                    Color = product.Color,
                    Size = product.Size,
                    Notes = product.Notes,
                    Images = product.Images,
                    DateCreated = DateTime.UtcNow

                };
                var result = _productsRepository.CreateProducts(ProductsEntity);
                if (result==false)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Failed to add product." };
                }
                else
                {
                    return new Response
                    {
                        ResponseCode = "00",
                        ResponseMessage = "Product added successfully."
                    };
                }
            }
            catch (Exception)
            {
                return new Response
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while adding the product." };
            }
        }

        public ProductResponse GetAllProducts()
        {
            try
            {
              
                var products = _productsRepository.GetAllProducts();
                if (products == null || products.Count == 0)
                {
                    return new ProductResponse
                    {
                        ResponseCode = "02",
                        ResponseMessage = "No products found "};
                }

                return new ProductResponse
                {
                    ResponseCode = "00",
                    ResponseMessage = "Products retrieved successfully.",
                    Products = products.ConvertAll(p => new ProductDTO
                    {
                        
                        ProductName = p.ProductName,
                        ProductType = p.ProductType,
                        ProductPrice = p.ProductPrice,
                        Color = p.Color,
                        Size = p.Size,
                        Notes = p.Notes,
                        Images = p.Images,
                        Id = p.Id,
                    }) };
            }
            catch (Exception)
            {
                return new ProductResponse
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while retrieving products."
                };
           }
        }
        public Response UpdateProducts(ProductDTO product)
        {
            try
            {
                if (product.Id <= 0)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Invalid product ID."
                    };
                }

                var productEntity = _productsRepository.GetProductById(product.Id);
                if (productEntity == null)
                {

                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Product not found."
                    };
                }

                productEntity.ProductName = product.ProductName;
                productEntity.ProductType = product.ProductType;
                productEntity.ProductPrice = product.ProductPrice;
                productEntity.Color = product.Color;
                productEntity.Size = product.Size;
                productEntity.Notes = product.Notes;
                productEntity.Images = product.Images;

                var result = _productsRepository.UpdateProducts(productEntity);
                if (result == false)
                {
                    return new Response
                    {
                        ResponseCode = "01",
                        ResponseMessage = "Failed to update product."
                    };
                }
                else
                {
                    return new Response
                    {
                        ResponseCode = "00",
                        ResponseMessage = "Product updated successfully."
                    };
                }
            }
            catch (Exception)
            {
                return new Response
                {
                    ResponseCode = "01",
                    ResponseMessage = "An error occurred while updating the product."
                };  
            }
        }
    }
}


