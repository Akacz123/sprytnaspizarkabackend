using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace SpizarniaAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ScannerController : ControllerBase
	{
		// Pamięć podręczna RAM - idealna do błyskawicznego przerzucenia kodu z telefonu na PC
		private static ConcurrentDictionary<string, string> _scannedCodes = new();

		[HttpPost("{sessionId}")]
		public IActionResult PostBarcode(string sessionId, [FromBody] ScanDto dto)
		{
			// Telefon wysyła kod kreskowy pod to ID sesji
			_scannedCodes[sessionId] = dto.Barcode;
			return Ok(new { success = true });
		}

		[HttpGet("{sessionId}")]
		public IActionResult GetBarcode(string sessionId)
		{
			// Komputer co sekundę pyta "Czy coś zeskanowano?"
			// Jeśli tak, usuwa kod z pamięci i go zwraca
			if (_scannedCodes.TryRemove(sessionId, out var barcode))
			{
				return Ok(new { barcode = barcode });
			}
			return NotFound();
		}
	}

	public class ScanDto
	{
		public string Barcode { get; set; } = string.Empty;
	}
}