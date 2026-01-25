using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;

namespace stock_management.Domain.Interfaces.Services
{
    public interface IProductService
    {
        public Task<DefaultResponse> CreateProduct(ProductDTO product);

        public Task<List<Product>> ReadProducts(ReadProductDTO read);

        public Task<DefaultResponse> DelectProduct(Guid id);
    }
}
