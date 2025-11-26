using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WEBAPI.Models;
using WEBAPI.Helpers;

namespace WEBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        // 
        private static readonly List<Product> products = new()
        {
            new Product { Id = 1, Name = "Apple", Price = 10 },
            new Product { Id = 2, Name = "Banana", Price = 5 }
        };

        [Authorize(Roles = "Admin")]
        [HttpDelete("del:{id}")]
        public IActionResult DeleteById(int id)
        {
            var traceId = HttpContext.Items["TraceId"]?.ToString() ?? "";

            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Error = $"Product with id {id} not found",
                    TraceId = traceId
                });
            }

            products.Remove(product);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = new { DeletedId = id },
                TraceId = traceId
            });
        }
        /*
         curl -X DELETE  https://localhost:7165/api/Product/del:2  -H "Authorization: bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsImp0aSI6Ijc3YTQ0NDljLTdhNDctNDI5Ny05ODNlLTRmYjNkODczMjRjMyIsImV4cCI6MTc2MzYxMTQyMCwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzE2NSJ9.sGBwcagMI4h5cnB7tXI4WigRQh3LJm1Zjn30rTOtcOg"

        {"success":true,"data":{"deletedId":2},"error":null,"traceId":"402a0854-4c1c-4a65-889d-d5bab66bca91"}
         */


        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public IActionResult AddOrUpdate([FromBody] Product input)
        {
            var traceId = HttpContext.Items["TraceId"]?.ToString() ?? "";

            if (input == null || input.Id <= 0 || string.IsNullOrWhiteSpace(input.Name))
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Error = "Invalid product data",
                    TraceId = traceId
                });
            }

            var existing = products.FirstOrDefault(p => p.Id == input.Id);
            if (existing != null)
            {
                // ✅ 更新
                existing.Name = input.Name;
                existing.Price = input.Price;
            }
            else
            {
                // ✅ 新增
                products.Add(input);
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = input,
                TraceId = traceId
            });
        }
        /*
         curl -X POST  https://localhost:7165/api/Product/add -H "Content-Type: application/json"  -d "{ \"id\": 3,  \"name\": \"name3\", \"price\": 30 }" 
        -H  "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsImp0aSI6IjYzZTA2YTNkLTc3ZWUtNGRiYi1hOGY4LWNlYTU1MmM0ZGU4NiIsImV4cCI6MTc2MzYwNDM2MiwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzE2NSJ9.ggPsQDaHHWw0qqZ0RHdw-nbrv9-5xfZLy-AQacxoMm4"

{"success":true,"data":{"id":3,"name":"name3","price":30},"error":null,"traceId":"fb14ffde-bbc2-43a2-ae69-6d5032fbf574"}
         */

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = products,
                TraceId = HttpContext.Items["TraceId"]?.ToString() ?? ""
            });
        }

        /*
         curl -k  https://localhost:7165/api/Product  -H  "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsImp0aSI6IjYzZTA2YTNkLTc3ZWUtNGRiYi1hOGY4LWNlYTU1MmM0ZGU4NiIsImV4cCI6MTc2MzYwNDM2MiwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzE2NSJ9.ggPsQDaHHWw0qqZ0RHdw-nbrv9-5xfZLy-AQacxoMm4"

{"success":true,"data":[{"id":1,"name":"Apple","price":10},{"id":2,"name":"Banana","price":5}],"error":null,"traceId":"4b0ba367-46f5-43ef-8af9-34e5155f3f0d"}
         */


        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Error = "Product not found",
                    TraceId = HttpContext.Items["TraceId"]?.ToString() ?? ""
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = product,
                TraceId = HttpContext.Items["TraceId"]?.ToString() ?? ""
            });
        }
        /*
         curl -k  https://localhost:7165/api/Product/1  -H  "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsImp0aSI6IjYzZTA2YTNkLTc3ZWUtNGRiYi1hOGY4LWNlYTU1MmM0ZGU4NiIsImV4cCI6MTc2MzYwNDM2MiwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzE2NSJ9.ggPsQDaHHWw0qqZ0RHdw-nbrv9-5xfZLy-AQacxoMm4"

{"success":true,"data":{"id":1,"name":"Apple","price":10},"error":null,"traceId":"9d978797-f1af-42ad-ba1c-d967613752ac"}
         */
    }
}
