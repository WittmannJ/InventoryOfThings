using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Contracts.V1;
using InventoryOfThings.Data.Core;
using InventoryOfThings.Data.Core.Repositories;
using InventoryOfThings.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryOfThings.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IUnitOfWork _uow;
        private readonly IProductService _productService;
        public ProductsController(IUnitOfWork uow, IProductService productService)
        {
            this._uow = uow;
            _productService = productService;
        }

        //// GET: api/Product
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET: api/Product/5

        [HttpGet(ApiRoutes.Products.GetAll)]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _productService.GetProductsAsync());
        }

        [HttpGet(ApiRoutes.Products.Get)]
        public async Task<IActionResult> Get([FromRoute] Guid productId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = _uow.Products.Get(productId);

            if(product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPut(ApiRoutes.Products.Return)]
        public async Task<IActionResult> ReturnProduct([FromRoute] Guid productId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _uow.Products.ReturnProduct(productId))
            {
                _uow.Complete();
                return Ok();
            } else
            {
                return NotFound("something went wrong...");
            }
        }

        [HttpPut(ApiRoutes.Products.Rent)]
        public async Task<IActionResult> RentProduct([FromRoute] Guid productId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _uow.Products.RentProduct(productId))
            {
                _uow.Complete();
                return Ok();
            }
            else
            {
                return NotFound("something went wrong...");
            }
        }

        //// POST: api/Product
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT: api/Product/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE: api/ApiWithActions/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
