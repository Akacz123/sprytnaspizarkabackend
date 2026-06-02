using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace SpizarniaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScanController : ControllerBase
    {
        private static readonly ConcurrentDictionary<string, string> _scans = new();

        [HttpPost("{sessionId}")]
        public IActionResult PostScan(string sessionId, [FromBody] ScanDto dto)
        {
            _scans[sessionId] = dto.Barcode;
            return Ok();
        }

        [HttpGet("{sessionId}")]
        public IActionResult GetScan(string sessionId)
        {
            if (_scans.TryGetValue(sessionId, out var barcode))
            {
                _scans.TryRemove(sessionId, out _);
                return Ok(new { barcode });
            }
            return NotFound();
        }

        public class ScanDto
        {
            public string Barcode { get; set; } = string.Empty;
        }
    }
}