using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Interfaces.Services;

namespace stock_management.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductSaleController : ControllerBase
    {
        ILogger<ProductSaleController> _logger;
        IProductSaleService _productSaleService;

        public ProductSaleController(IProductSaleService productSaleService, ILogger<ProductSaleController> logger)
        {
            _productSaleService = productSaleService;
            _logger = logger;
        }

        [HttpPost("/api/productsale")]
        [ProducesDefaultResponseType(typeof(DefaultResponse))]
        public async Task<IActionResult> CreateProductSale(ProductSaleDTO productSaleDTO)
        {
            try
            {
                DefaultResponse response = new DefaultResponse();

                response = await _productSaleService.CreateProductSale(productSaleDTO);


                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleController.CreateProductSale] erro ao criar venda de produto ex: {ex}");

                return BadRequest("Erro ao criar venda do produto");
            }
        }

        [ProducesDefaultResponseType(typeof(ProductsSalesResponse))]
        [HttpGet("/api/productsale")]
        public async Task<IActionResult> ReadProductsSale([FromQuery] ReadProductDTO readDTO)
        {
            try
            {
                ProductsSalesResponse response = new ProductsSalesResponse();

                response = await _productSaleService.ReadProductSales(readDTO);

                return Ok(response);
            } catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleController.ReadProductsSale] erro ao buscar vendas ex: {ex}");

                return BadRequest("Erro ao buscar produto");
            }
        }

        [HttpDelete("/api/productsale/{id:Guid}")]
        [ProducesDefaultResponseType(typeof(DefaultResponse))]
        public async Task<IActionResult> DeleteProductSale(Guid id)
        {
            try
            {
                DefaultResponse response = new DefaultResponse();

                response = await _productSaleService.DeleteProductSale(id);

                return Ok(response);

            } catch (Exception ex)
            {
                _logger.LogError($"[ProductSaleController.DeleteProductSale] erro ao apagar registro de venda venda ex: {ex}");

                return BadRequest("Não foi possível pagar registro de venda");
            }
        }
    }   
}
