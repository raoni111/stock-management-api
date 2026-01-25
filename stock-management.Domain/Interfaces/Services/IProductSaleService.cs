using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;

namespace stock_management.Domain.Interfaces.Services
{
    public interface IProductSaleService
    {
        public Task<DefaultResponse> CreateProductSale(ProductSaleDTO productSale);
        public Task<ProductsSalesResponse> ReadProductSales(ReadProductDTO readDTO);
        public Task<DefaultResponse> DeleteProductSale(Guid productSaleId);
    }
}
