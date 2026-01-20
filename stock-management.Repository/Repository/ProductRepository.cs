using Microsoft.EntityFrameworkCore;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Repository.Configurations;
using stock_management.Repository.database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stock_management.Repository.Repository
{
    public class ProductRepository : IProductRepository
    {
        ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DefaultResponse> CreateProduct(ProductDTO product)
        {
           DefaultResponse response = new DefaultResponse
           {
               Success = false,
               Message = ""
           };

            try
            {
                var newProduct = new Product(product.Name, product.Amount, product.Price, DateTime.UtcNow);

                _context.Add(newProduct);

                await _context.SaveChangesAsync();

                response.Success = true;
                response.Message = "Produto adicionado com sucesso";

                return response;
            } catch (Exception Ex) {
                response.Success = false;
                response.Message = "Não foi possível adicionar o produto";

                return response;
            }
        }

        public async Task<List<Product>> ReadProducts()
        {
            List<Product> products = new List<Product>();

            try
            {
                products = await _context.Set<Product>().ToListAsync();

                return products;
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
