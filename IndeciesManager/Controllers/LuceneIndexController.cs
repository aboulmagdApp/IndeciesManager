using IndeciesManager.Interfaces;
using IndeciesManager.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IndeciesManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LuceneIndexController : ControllerBase
    {
        private readonly ILuceneIndexService<Person> _index;
        private readonly ILogger<LuceneIndexController> _logger;

        public LuceneIndexController(ILuceneIndexService<Person> index,
            ILogger<LuceneIndexController> logger
            )
        {
            _index = index;
            _logger = logger;            
        }

        /// <summary>
        /// POST api/luceneindex/rebuild
        /// Rebuilds the index from the posted list (wipes old index).
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>)]
        public IActionResult Rebuild([FromBody] IEnumerable<Person> items)
        {
            if (items is null) return BadRequest("Body must be a JSON array of Person.");
            try
            {
                var count = items.Count();
                _index.RebuildIndex(items);
                return Ok(new { message = "Index rebuilt.", count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Rebuild failed");
                return StatusCode(500, "Rebuild failed.");
            }
        }

    }
}
