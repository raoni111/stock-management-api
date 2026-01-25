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
    public interface IProductSaleRepository
    {
        public Task<DefaultResponse> CreateProductSale(ProductSaleDTO productSale);

        public Task<ProductsSalesResponse?> ReadProductSales(ReadProductDTO readProductDTO);

        public Task<DefaultResponse> DeleteProductSale(ProductSale productSale);

        public Task<ProductSale> GetProductSaleById(Guid productSaleId);
    }
}
