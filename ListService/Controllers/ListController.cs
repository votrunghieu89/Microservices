using ListService.DTO;
using ListService.Model;
using ListService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ListService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListController : ControllerBase
    {
        private readonly APIsListServices _listService;
        private readonly ILogger<ListController> _logger;
        public ListController(APIsListServices listService, ILogger<ListController> logger)
        {
            _listService = listService;
            _logger = logger;
        }
        [Authorize]
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddList([FromBody] ListDTO list)
        {
            if (list == null || string.IsNullOrEmpty(list.ListTittle) || string.IsNullOrEmpty(list.ListDescription))
            {
                _logger.LogWarning("Invalid list data provided.");
                return BadRequest("Invalid list data.");
            }
            var result = await _listService.AddListAsync(list);
            if (result)
            {
                _logger.LogInformation("List added successfully: {ListTittle}", list.ListTittle);
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to add list: {ListTittle}", list.ListTittle);
                return BadRequest("Failed to add list.");
            }
        }
        [Authorize]
        [HttpGet("getall")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllLists()
        {
            var userIdClaim = User.FindFirst("UserID")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
            {
                _logger.LogWarning("Invalid JWT token: missing or invalid UserID claim.");
                return Unauthorized("Invalid token.");
            }
            var lists = await _listService.GetAllListsAsync(userId);
            if (lists == null || !lists.Any())
            {
                _logger.LogInformation("No lists found for user ID: {UserId}", userId);
                return NotFound("No lists found.");
            }
            _logger.LogInformation("Retrieved {Count} lists for user ID: {UserId}", lists.Count, userId);
            return Ok(lists);
        }
        [Authorize]
        [HttpPut("update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateList([FromBody] ListModel list)
        {
            if (list == null || list.ListID <= 0 || string.IsNullOrEmpty(list.ListTittle) || string.IsNullOrEmpty(list.ListDescription))
            {
                _logger.LogWarning("Invalid list data provided for update.");
                return BadRequest("Invalid list data.");
            }
            var result = await _listService.UpdateListAsync(list);
            if (result)
            {
                _logger.LogInformation("List updated successfully: {ListTittle}", list.ListTittle);
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to update list: {ListTittle}", list.ListTittle);
                return BadRequest("Failed to update list.");
            }
        }
        [Authorize]
        [HttpDelete("delete/{listId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteList(int listId)
        {
            if (listId <= 0)
            {
                _logger.LogWarning("Invalid list ID provided: {ListId}", listId);
                return BadRequest("Invalid list ID.");
            }
            var result = await _listService.DeleteListAsync(listId);
            if (result)
            {
                _logger.LogInformation("List deleted successfully: {ListId}", listId);
                return Ok(result);
            }
            else
            {
                _logger.LogError("Failed to delete list: {ListId}", listId);
                return BadRequest("Failed to delete list.");
            }
        }
    }
}
