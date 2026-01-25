using Microsoft.AspNetCore.Mvc;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Services;
using System.ComponentModel;

namespace stock_management.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("/api/product/")]
        [ProducesDefaultResponseType(typeof(DefaultResponse))]
        public async Task<ActionResult> CreateProduct([FromBody] ProductDTO product)
        {
            DefaultResponse response = new DefaultResponse();

            response = await _productService.CreateProduct(product);
            
            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpGet("/api/product/")]
        [Description("Rota que busca produtos, e filtra por nome de produto")]
        [ProducesDefaultResponseType(typeof(List<Product>))] 
        public async Task<ActionResult> ReadProducts([FromQuery] ReadProductDTO read)
        {
            List<Product> products = new List<Product>();
            try
            {
                products = await _productService.ReadProducts(read);

                return Ok(products);
            } catch (Exception ex)
            {
                return BadRequest("Erro ao buscar produtos");
            }
        }

        [HttpDelete("/api/product/{id:Guid}")]
        [ProducesDefaultResponseType(typeof(List<Product>))]
        public async Task<ActionResult> DeleteProduct(Guid id)
        {
            try
            {
                DefaultResponse response = await _productService.DelectProduct(id);

                return Ok(response);
            } catch (Exception ex)
            {
                return BadRequest("Erro ao deletar produto");
            }
        }
    }
}
