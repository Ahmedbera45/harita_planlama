using System.Text.Json;
using MapPlanningAPI.Data;
using MapPlanningAPI.DTOs;
using MapPlanningAPI.Entities;
using MapPlanningAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MapPlanningAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcessesController : ControllerBase
    {
        private readonly IFeeCalculationService _feeService;
        private readonly AppDbContext _context;

        public ProcessesController(IFeeCalculationService feeService, AppDbContext context)
        {
            _feeService = feeService;
            _context = context;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateFee([FromBody] CalculateFeeDto dto)
        {
            var fee = await _feeService.CalculateFeeAsync(dto.ProcessType, dto.Area);
            return Ok(fee);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateProcess([FromBody] CreateProcessDto dto)
        {
            // 1. Hesaplama
            var calculatedAmount = await _feeService.CalculateFeeAsync(dto.ProcessType, dto.Area);

            // 2. Snapshot oluşturma
            var parcelInfo = new
            {
                Ada = dto.Ada,
                Parsel = dto.Parsel,
                Alan = dto.Area
            };
            string parcelInfoJson = JsonSerializer.Serialize(parcelInfo);

            // 3. Entity oluşturma
            var processRequest = new ProcessRequest
            {
                UserId = dto.UserId,
                ProcessType = dto.ProcessType,
                CalculatedAmount = calculatedAmount,
                ParcelInfo = parcelInfoJson,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };

            // 4. Kaydetme
            _context.ProcessRequests.Add(processRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProcessStatus), new { id = processRequest.Id }, processRequest);
        }

        // Helper endpoint to satisfy CreatedAtAction and allow checking status
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProcessStatus(Guid id)
        {
            var process = await _context.ProcessRequests.FindAsync(id);
            if (process == null)
                return NotFound();

            return Ok(process);
        }
    }
}
