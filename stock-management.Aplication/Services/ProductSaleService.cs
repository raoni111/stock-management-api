using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Aplication.Services
{
    public class ProductSaleService : IProductSaleService
    {
        public IProductSaleRepository _productSaleRepository;

        public ProductSaleService(IProductSaleRepository productSaleRepository)
        {
            _productSaleRepository = productSaleRepository;
        }

        public async Task<DefaultResponse> CreateProductSale(ProductSaleDTO productSale)
        {
            DefaultResponse response = new DefaultResponse();

            if (productSale.Amount == 0)
            {
                response.Message = "Quantidade de produto não pode ser 0";
                response.Success = false;
            }

            response = await _productSaleRepository.CreateProductSale(productSale);

            return response;
        }

        public async Task<ProductsSalesResponse> ReadProductSales(ReadProductDTO readDTO)
        {
            ProductsSalesResponse products = new ProductsSalesResponse();

            products = await _productSaleRepository.ReadProductSales(readDTO);

            return products;
        }

        public async Task<DefaultResponse> DeleteProductSale(Guid productSaleId)
        {
            DefaultResponse response = new DefaultResponse();

            ProductSale? productSale = await _productSaleRepository.GetProductSaleById(productSaleId);

            if (productSale == null)
            {
                response.Message = "Produto não encontrado";
                response.Success = false;

                return response;
            }

            response = await _productSaleRepository.DeleteProductSale(productSale);

            return response;
        }
    }
}
