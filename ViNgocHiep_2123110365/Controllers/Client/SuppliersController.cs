using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/suppliers")]
    [ApiController]
    [AllowAnonymous]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SuppliersController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllActive()
        {
            var result = await _supplierService.GetAllActiveSuppliersForClientAsync();
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = result });
        }
    }
}