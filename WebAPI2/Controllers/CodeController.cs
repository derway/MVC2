using Microsoft.AspNetCore.Mvc;
using System.Runtime.Versioning;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeController : ControllerBase
    {
        private readonly Code _code = new Code();

        [HttpGet("new")]
        [SupportedOSPlatform("windows")]
        public IActionResult GetCaptcha()
        {
            var (code, imageBytes) = _code.GetValidateCode();
            var base64Image = Convert.ToBase64String(imageBytes);

            return Ok(new
            {
                code,
                imageBase64 = $"data:image/png;base64,{base64Image}"
            });
        }



        // GET: api/<CodeController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<CodeController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CodeController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CodeController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CodeController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
