using Customers.API.Dapper.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Customers.API.Dapper;

namespace Customers.API.Dapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomersService _customerService;
        public CustomerController(ICustomersService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("getAllCustomer")]
        public ActionResult<IEnumerable<Customers>> Get()
        {
            var customers = _customerService.GetAllCustomer();
            return Ok(customers);
        }

        [HttpGet("getCustomerById/{id}", Name = "GetCustomerById")]
        public ActionResult<Customers> Get(int id)
        {
            var customer = _customerService.GetById(id);
            if (customer is null) return NotFound();
            return Ok(customer);
        }

        [HttpPost("addCustomer")]
        public ActionResult<Customers> Post([FromBody] Customers customer)
        {
            if (customer is null) return BadRequest();
            _customerService.Add(customer);
            return CreatedAtRoute("GetCustomerById", new { id = customer.Id }, customer);
        }

        [HttpDelete("deleteCustomer/{id}")]
        public IActionResult Delete(int id)
        {
            _customerService.Delete(id);
            return NoContent();
        }

        [HttpPut("updateCustomer")]
        public IActionResult Put([FromBody] Customers customer)
        {
            if (customer is null) return BadRequest();
            _customerService.Update(customer);
            return NoContent();
        }
    }
    
}
