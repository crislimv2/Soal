using Ketiga.ResponseModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Ketiga.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly AppDbContext _db;
        public InvoiceController(AppDbContext db)
        {
            _db = db;
        }
        // GET: api/<ValuesController>
        [HttpGet]
        public async Task<ActionResult<List<ListInvoiceResponse>>> Get()
        {
            //var res = await _db.Invoices.Select(Q => new ListInvoiceResponse
            //{
            //    InvoiceId = Q.InvoiceId,
            //    SystemTotal = Q.TotalAmount,
            //    CalculatedTotal = Q.InvoiceDetails.Sum(X => X.Quantity * X.UnitPrice),
            //    IsMatch = Q.TotalAmount == Q.InvoiceDetails.Sum(X => X.Quantity * X.UnitPrice)
            //}).ToListAsync();
            var data = await (from i in _db.Invoices join
                              id in _db.InvoiceDetails on i.InvoiceId equals id.InvoiceId
                              select new ListInvoiceResponse
                              {
                                  InvoiceId = i.InvoiceId,
                                  CalculatedTotal = i.TotalAmount,
                                  SystemTotal = i.TotalAmount,
                                  IsMatch = i.TotalAmount == id.Price * id.Qty
                              }).ToListAsync();
            return Ok(data);
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
