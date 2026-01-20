using Microsoft.AspNetCore.Mvc;
using stock_management.Aplication.Services;
using stock_management.Domain.DTOs.Request;
using stock_management.Domain.DTOs.Responses;
using stock_management.Domain.Entities;
using stock_management.Domain.Interfaces.Services;
using System.ComponentModel;

namespace stock_management.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("/")]
        [ProducesDefaultResponseType(typeof(DefaultResponse))]
        public async Task<ActionResult> CreateProduct(ProductDTO product)
        {
            DefaultResponse response = new DefaultResponse();

            response = await _productService.CreateProduct(product);
            
            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpGet("/")]
        [Description("Rota que busca produtos, e filtra por nome de produto")]
        [ProducesDefaultResponseType(typeof(List<Product>))] 
        public async Task<ActionResult> ReadProducts([FromQuery] ReadProductDTO read)
        {
            List<Product> products = new List<Product>();
            try
            {
                products = await _productService.ReadProducts(read);

                return Ok(products);
            } catch (Exception)
            {
                return BadRequest("Erro ao buscar produtos");
            }
        }
    }
}
