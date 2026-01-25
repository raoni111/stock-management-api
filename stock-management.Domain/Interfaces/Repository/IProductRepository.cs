using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Domain.Interfaces.Repository
{
    public interface IProductRepository
    {
        public Task<DefaultResponse> CreateProduct(ProductDTO product);

        public Task<List<Product>> ReadProducts(ReadProductDTO readDTO);

        public Task<Product?> GetProductById(Guid id);

        public Task<DefaultResponse> DelectProduct(Product product);
    }
}
