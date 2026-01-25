using Microsoft.EntityFrameworkCore;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Repository.database;
using System.Linq;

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

        public async Task<List<Product>> ReadProducts(ReadProductDTO readDTO)
        {
            List<Product> products = new List<Product>();

            try
            {
                var query = _context.Set<Product>().AsNoTracking().Select((p) => new Product { 
                    Id = p.Id,
                    Name = p.Name,
                    Amount = p.Amount,
                    Price = p.Price,
                    Created_at = p.Created_at
                });

                if (!String.IsNullOrEmpty(readDTO.Query))
                {
                    query = query.Where(p => p.Name.Contains(readDTO.Query));
                }

                var skipLimit = readDTO.Limit > 100 ? 100 : readDTO.Limit;

                query = query.OrderBy(p => p.Created_at).Skip(readDTO.Skip).Take(skipLimit);

                return await query.ToListAsync();
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Product?> GetProductById(Guid id)
        {
            try
            {
                Product product = new Product();

                var query = _context.Set<Product>().Where(p => p.Id == id);

                product = await query.SingleAsync();

                return product;
            } catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<DefaultResponse> DelectProduct(Product product)
        {
            try
            {
                _context.Remove(product);

                await _context.SaveChangesAsync();

                return new DefaultResponse
                {
                    Success = true,
                    Message = "Produto deletado com sucesso",
                };
            } catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
