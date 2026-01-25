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
    public class ProductService : IProductService
    {
        IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<DefaultResponse> CreateProduct(ProductDTO product)
        {
            var response = new DefaultResponse();

            if (product.Name.Length == 0)
            {
                response.Success = false;
                response.Message = "Nome do produto não pode estar vazio";

                return response;
            }

            if (product.Amount == 0)
            {
                response.Success = false;
                response.Message = "Quantidade de produtos não pode ser 0";
            }

            if (product.Price == 0m)
            {
                response.Success = false;
                response.Message = "Valor do produto não pode ser 0";
            }

            response = await _productRepository.CreateProduct(product);

            return response;
        }

        public async Task<List<Product>> ReadProducts(ReadProductDTO read)
        {
            List<Product> products = new List<Product>();

            try
            {
                products = await _productRepository.ReadProducts(read);

                return products;
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<DefaultResponse> DelectProduct(Guid id)
        {
            DefaultResponse response = new DefaultResponse();

            try
            {
                Product? product = await _productRepository.GetProductById(id);

                if (product == null)
                {
                    response.Message = "Produto não encontrado";
                    response.Success = false;
                    return response;
                }

                response = await _productRepository.DelectProduct(product);

                return response;
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
