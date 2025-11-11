using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using  Fermy_BackEnd.DTOs;
using  Fermy_BackEnd.Models.Data;
using System.Security.Claims;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConversationsController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly ILogger<ConversationsController> _logger;

        public ConversationsController(DbEntity context, ILogger<ConversationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("add-conversation")]
        public async Task<ActionResult<ConversationDto>> CreateConversation([FromBody] CreateConversationDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty) return Unauthorized(new { success = false, message = "Invalid user." });

            var conversation = new Conversation
            {
                Title = dto.Title?.Trim() ?? "New Conversation",
                User_Id = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            var result = new ConversationDto
            {
                Id = conversation.Id,
                Title = conversation.Title,
                CreatedAt = conversation.CreatedAt,
                Messages = new List<MessageDto>()
            };

            return CreatedAtAction(nameof(GetConversation), new { id = conversation.Id }, new { success = true, data = result });
        }

        [HttpGet("get-conversation-by-id/{id:int}")]
        public async Task<ActionResult<ConversationDto>> GetConversation(int id)
        {
            var conv = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (conv == null) return NotFound(new { success = false, message = "Conversation not found" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty) return Unauthorized(new { success = false, message = "Invalid user." });
            if (conv.User_Id != userId) return Forbid();

            var dto = new ConversationDto
            {
                Id = conv.Id,
                Title = conv.Title,
                CreatedAt = conv.CreatedAt,
                Messages = conv.Messages.Select(m => new MessageDto
                {
                    Id = m.Id,
                    Role = m.Role,
                    Content = m.Content,
                    CreatedAt = m.CreatedAt,
                    SourceDocs = m.SourceDocs
                }).ToList()
            };

            return Ok(new { success = true, data = dto });
        }

        [HttpGet("get-user-conversations/{userId:guid}")]
        public async Task<ActionResult<IEnumerable<ConversationDto>>> GetUserConversations(Guid userId)
        {
            var currentUser = GetCurrentUserId();
            if (currentUser == Guid.Empty) return Unauthorized(new { success = false, message = "Invalid user." });
            if (currentUser != userId) return Forbid();

            var conversations = await _context.Conversations
                .Where(c => c.User_Id == userId)
                .Include(c => c.Messages)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ConversationDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    CreatedAt = c.CreatedAt,
                    Messages = c.Messages.Select(m => new MessageDto
                    {
                        Id = m.Id,
                        Role = m.Role,
                        Content = m.Content,
                        CreatedAt = m.CreatedAt
                    }).ToList()
                })
                .ToListAsync();

            return Ok(new { success = true, data = conversations });
        }

        [HttpDelete("delete-conversation/{id:int}")]
        public async Task<IActionResult> DeleteConversation(int id)
        {
            var conv = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (conv == null) return NotFound(new { success = false, message = "Conversation not found" });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty) return Unauthorized(new { success = false, message = "Invalid user." });
            if (conv.User_Id != userId) return Forbid();

            _context.Messages.RemoveRange(conv.Messages);
            _context.Conversations.Remove(conv);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Conversation deleted successfully" });
        }

        private Guid GetCurrentUserId()
        {
            try
            {
                var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                return claim != null && Guid.TryParse(claim.Value, out var id) ? id : Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to extract user ID from claims");
                return Guid.Empty;
            }
        }
    }
}