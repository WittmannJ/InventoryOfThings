using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryOfThings.Data.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryOfThings.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IUnitOfWork _uow;
        public ProductController(IUnitOfWork uow)
        {
            this._uow = uow;
        }

        //// GET: api/Product
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET: api/Product/5
        [HttpGet("{id}", Name = "Get")]
        public async Task<IActionResult> Get([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = _uow.Products.Get(id);

            if(product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPut("/return/{id}", Name = "ReturnProduct")]
        public async Task<IActionResult> ReturnProduct([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_uow.Products.ReturnProduct(id))
            {
                _uow.Complete();
                return Ok();
            } else
            {
                return NotFound("something went wrong...");
            }
        }

        [HttpPut("/rent/{id}", Name = "RentProduct")]
        public async Task<IActionResult> RentProduct([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_uow.Products.RentProduct(id))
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
