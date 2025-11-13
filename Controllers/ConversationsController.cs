using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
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
        private readonly IStringLocalizer<ConversationsController> _localizer;

        public ConversationsController(DbEntity context, ILogger<ConversationsController> logger, IStringLocalizer<ConversationsController> localizer)
        {
            _context = context;
            _logger = logger;
            _localizer = localizer;
        }

        [HttpPost("add-conversation")]
        public async Task<IActionResult> CreateConversation([FromBody] CreateConversationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { signal = false, data = (object?)null, message = _localizer["InvalidData"] });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { signal = false, data = (object?)null, message = _localizer["InvalidUser"] });

            var conversation = new Conversation
            {
                Title = dto.Title?.Trim() ?? _localizer["NewConversationTitle"],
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

            return CreatedAtAction(nameof(GetConversation), new { id = conversation.Id },
                new { signal = true, data = result, message = _localizer["ConversationCreated"] });
        }

        [HttpGet("get-conversation-by-id/{id:int}")]
        public async Task<IActionResult> GetConversation(int id)
        {
            var conv = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (conv == null)
                return NotFound(new { signal = false, data = (object?)null, message = _localizer["ConversationNotFound"] });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { signal = false, data = (object?)null, message = _localizer["InvalidUser"] });

            if (conv.User_Id != userId)
                return Forbid();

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

            return Ok(new { signal = true, data = dto, message = _localizer["ConversationFetched"] });
        }

        [HttpGet("get-user-conversations/{userId:guid}")]
        public async Task<IActionResult> GetUserConversations(Guid userId)
        {
            var currentUser = GetCurrentUserId();
            if (currentUser == Guid.Empty)
                return Unauthorized(new { signal = false, data = (object?)null, message = _localizer["InvalidUser"] });

            if (currentUser != userId)
                return Forbid();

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

            return Ok(new
            {
                signal = true,
                data = conversations,
                message = conversations.Any() ? _localizer["ConversationsFetched"] : _localizer["NoConversationsFound"]
            });
        }

        [HttpDelete("delete-conversation/{id:int}")]
        public async Task<IActionResult> DeleteConversation(int id)
        {
            var conv = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (conv == null)
                return NotFound(new { signal = false, data = (object?)null, message = _localizer["ConversationNotFound"] });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { signal = false, data = (object?)null, message = _localizer["InvalidUser"] });

            if (conv.User_Id != userId)
                return Forbid();

            _context.Messages.RemoveRange(conv.Messages);
            _context.Conversations.Remove(conv);
            await _context.SaveChangesAsync();

            return Ok(new { signal = true, data = (object?)null, message = _localizer["ConversationDeleted"] });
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
