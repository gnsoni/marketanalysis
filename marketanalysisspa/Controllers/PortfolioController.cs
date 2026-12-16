// ----------------------------------------------------------------------------
// Owner   : gnsoni
// Project : MarketAnalysis
// Licence : MIT - see LICENSE in the repository root
// ----------------------------------------------------------------------------
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace MarketAnalysis.Controllers
{
    /// <summary>
    /// Stores the user's portfolio listings in a browser cookie.
    /// No database is used — the cookie holds a JSON array of
    /// { symbol, name, added } entries.
    /// </summary>
    [Route("[controller]/[action]")]
    public class PortfolioController : Controller
    {
        public const string CookieName = "ma.portfolio";
        private const int MaxListings = 40;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        // GET: /Portfolio/Get
        [HttpGet]
        public IActionResult Get()
        {
            var listings = ReadListings(Request.Cookies[CookieName]);
            return Json(new { listings });
        }

        // POST: /Portfolio/Add  { symbol, name }
        [HttpPost]
        public IActionResult Add([FromBody] PortfolioItem item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Symbol))
                return BadRequest(new { error = "A symbol is required." });

            item.Symbol = item.Symbol.Trim().ToUpperInvariant();
            item.Name   = string.IsNullOrWhiteSpace(item.Name) ? item.Symbol : item.Name.Trim();
            if (item.Added == default) item.Added = DateTime.UtcNow;

            var listings = ReadListings(Request.Cookies[CookieName]);

            // De-duplicate on symbol; refresh the stored name.
            listings.RemoveAll(l => string.Equals(l.Symbol, item.Symbol, StringComparison.OrdinalIgnoreCase));
            listings.Insert(0, item);

            if (listings.Count > MaxListings)
                listings = listings.Take(MaxListings).ToList();

            WriteCookie(listings);
            return Json(new { listings });
        }

        // POST: /Portfolio/Remove  { symbol }
        [HttpPost]
        public IActionResult Remove([FromBody] PortfolioItem item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Symbol))
                return BadRequest(new { error = "A symbol is required." });

            var listings = ReadListings(Request.Cookies[CookieName]);
            listings.RemoveAll(l => string.Equals(l.Symbol, item.Symbol.Trim(), StringComparison.OrdinalIgnoreCase));
            WriteCookie(listings);
            return Json(new { listings });
        }

        private List<PortfolioItem> ReadListings(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return new List<PortfolioItem>();
            try
            {
                return JsonSerializer.Deserialize<List<PortfolioItem>>(raw, JsonOptions) ?? new List<PortfolioItem>();
            }
            catch
            {
                // Corrupt cookie — start fresh rather than failing.
                return new List<PortfolioItem>();
            }
        }

        private void WriteCookie(List<PortfolioItem> listings)
        {
            var payload = JsonSerializer.Serialize(listings, JsonOptions);
            Response.Cookies.Append(CookieName, payload, new CookieOptions
            {
                HttpOnly     = false, // intentionally readable by page scripts
                SameSite     = SameSiteMode.Lax,
                Path         = "/",
                Expires      = DateTimeOffset.UtcNow.AddYears(1)
            });
        }
    }

    public class PortfolioItem
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name   { get; set; } = string.Empty;
        public DateTime Added { get; set; }
    }
}