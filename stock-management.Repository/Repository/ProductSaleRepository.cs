using Microsoft.EntityFrameworkCore;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Repository.database;
using Microsoft.Extensions.Logging;

namespace stock_management.Repository.Repository
{
    public class ProductSaleRepository : IProductSaleRepository
    {
        ApplicationDbContext _context;
        ILogger<ProductSaleRepository> _logger;

        public ProductSaleRepository(ApplicationDbContext context, ILogger<ProductSaleRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DefaultResponse> CreateProductSale(ProductSaleDTO productSale)
        {
            DefaultResponse response = new DefaultResponse();

            ProductSale newProductSale = new ProductSale
            {
                ProductId = productSale.ProductId,
                Amount = productSale.Amount,
            };

            try
            {
                _context.Add(newProductSale);
                await _context.SaveChangesAsync();

                response.Message = "Venda adicionada com sucesso";
                response.Success = true;

                return response;
            } catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleRepository.CreateProductSale] erro ao adicionar um produto error: {ex}");

                response.Message = "Não foi possível adicionar venda do produto";
                response.Success = false;

                return response;
            }

        }

        public async Task<ProductsSalesResponse?> ReadProductSales(ReadProductDTO readProductDTO)
        {
            ProductsSalesResponse response = new ProductsSalesResponse();
           try
            {
                var query = _context.Set<ProductSale>().AsNoTracking().Select(p => new ProductSale
                {
                    Id = p.Id,
                    Product = p.Product,
                    ProductId = p.ProductId,
                    Amount = p.Amount,
                    Created_at = p.Created_at,
                });

                

                if (!string.IsNullOrEmpty(readProductDTO.Query))
                {
                    query = query.Where(p => p.Product.Name.Contains((readProductDTO.Query)));
                }

                var skipLimit = readProductDTO.Limit > 100 ? 100 : readProductDTO.Limit;

                query = query.OrderBy(p => p.Created_at).Skip(readProductDTO.Skip).Take(skipLimit);

                
                var productSalesCount = _context.Set<ProductSale>().Count();
                
                List<ProductSale> productsSales = await query.ToListAsync();

                response.Count = productSalesCount;
                response.Data = productsSales;

                return response;
            } catch(Exception ex)
            {
                _logger.LogError($"[ProductSaleRepository.GetProductsSales] erro ao buscar vendas error: {ex}");

                throw ex;
            }
        }

        public async Task<ProductSale> GetProductSaleById(Guid productSaleId)
        {
            try
            {
                var query = _context.Set<ProductSale>().Where(p => p.Id == productSaleId);

                ProductSale productSale = await query.SingleAsync();

                return productSale;
            } catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleRepository.GetProductSaleById] erro ao buscar venda de produto por id error: {ex}");
                throw ex;
            }
        }

        public async Task<DefaultResponse> DeleteProductSale(ProductSale productSale)
        {
            DefaultResponse response = new DefaultResponse();

            try
            {
                _context.Remove(productSale);

                await _context.SaveChangesAsync();

                response.Message = "Venda apagada com sucesso";
                response.Success = true;

                return response;
            } catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleRepository.DeleteProductSale] erro ao apagar  vendar error: {ex}");
                response.Message = "Erro ao apagar venda do produto";
                response.Success = false;

                return response;

            }
        }
    }
}
