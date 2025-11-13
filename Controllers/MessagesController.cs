using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models;
using Fermy_BackEnd.Models.Data;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Text.Json;
using Sanad.Models;

namespace Fermy_BackEnd.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<MessagesController> _logger;
        private readonly IStringLocalizer<MessagesController> _localizer;

        public MessagesController(
            DbEntity context,
            IHttpClientFactory httpClientFactory,
            ILogger<MessagesController> logger,
            IStringLocalizer<MessagesController> localizer)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _localizer = localizer;
        }

        // Add message to a conversation (User -> AI)
        [HttpPost("add-message-to-conversation")]
        public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = _localizer["InvalidData"], Data = (object)null });

            if (dto.ConversationId <= 0)
                return BadRequest(new { Signal = false, Message = _localizer["ConversationIdRequired"], Data = (object)null });

            var conv = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == dto.ConversationId);

            if (conv == null)
                return NotFound(new { Signal = false, Message = _localizer["ConversationNotFound"], Data = (object)null });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { Signal = false, Message = _localizer["InvalidUser"], Data = (object)null });

            if (conv.User_Id != userId)
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { Signal = false, Message = _localizer["ContentRequired"], Data = (object)null });

            var userMessage = new Message
            {
                Role = dto.Role ?? "user",
                Content = dto.Content.Trim(),
                ConversationId = dto.ConversationId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Messages.Add(userMessage);
            await _context.SaveChangesAsync();

            // Call AI
            AiApiResponse? aiResponse = null;
            try
            {
                aiResponse = await CallAiApiAsync(dto.Content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI call failed");
            }

            var aiText = aiResponse?.response ?? aiResponse?.answer ?? _localizer["NoAIResponse"];
            var sourceDocs = aiResponse?.source_docs;

            var aiMessage = new Message
            {
                Role = "AI",
                Content = aiText,
                ConversationId = dto.ConversationId,
                CreatedAt = DateTime.UtcNow,
                SourceDocs = sourceDocs
            };

            _context.Messages.Add(aiMessage);
            await _context.SaveChangesAsync();

            var resultDto = new MessageDto
            {
                Id = aiMessage.Id,
                Role = aiMessage.Role,
                Content = aiMessage.Content,
                CreatedAt = aiMessage.CreatedAt,
                SourceDocs = aiMessage.SourceDocs
            };

            return Ok(new
            {
                Signal = true,
                Message = _localizer["MessageAdded"],
                Data = resultDto
            });
        }

        // Get messages for a conversation
        [HttpGet("get-message-by-conversationId/{conversationId:int}")]
        public async Task<IActionResult> GetConversationMessages(int conversationId)
        {
            var conv = await _context.Conversations.FindAsync(conversationId);
            if (conv == null)
                return NotFound(new { Signal = false, Message = _localizer["ConversationNotFound"], Data = (object)null });

            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { Signal = false, Message = _localizer["InvalidUser"], Data = (object)null });

            if (conv.User_Id != userId)
                return Forbid();

            var messages = await _context.Messages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.CreatedAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    Role = m.Role,
                    Content = m.Content,
                    CreatedAt = m.CreatedAt,
                    SourceDocs = m.SourceDocs
                })
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["MessagesFetched"],
                Data = messages
            });
        }

        // Get source docs for a specific message
        [HttpGet("get-sourcedocs-for-message/{messageId:guid}")]
        public async Task<IActionResult> GetSourceDocs(Guid messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null)
                return NotFound(new { Signal = false, Message = _localizer["MessageNotFound"], Data = (object)null });

            var conv = await _context.Conversations.FindAsync(message.ConversationId);
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { Signal = false, Message = _localizer["InvalidUser"], Data = (object)null });

            if (conv == null || conv.User_Id != userId)
                return Forbid();

            if (string.IsNullOrWhiteSpace(message.SourceDocs))
                return NotFound(new { Signal = false, Message = _localizer["NoSourceDocs"], Data = (object)null });

            return Ok(new
            {
                Signal = true,
                Message = _localizer["SourceDocsFetched"],
                Data = message.SourceDocs
            });
        }

        // Delete message
        [HttpDelete("delete-message-by-id/{messageId:guid}")]
        public async Task<IActionResult> DeleteMessage(Guid messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null)
                return NotFound(new { Signal = false, Message = _localizer["MessageNotFound"], Data = (object)null });

            var conv = await _context.Conversations.FindAsync(message.ConversationId);
            var userId = GetCurrentUserId();
            if (userId == Guid.Empty)
                return Unauthorized(new { Signal = false, Message = _localizer["InvalidUser"], Data = (object)null });

            if (conv == null || conv.User_Id != userId)
                return Forbid();

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["MessageDeleted"],
                Data = (object)null
            });
        }

        // Helper Methods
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

        private async Task<AiApiResponse?> CallAiApiAsync(string message)
        {
            var client = _httpClientFactory.CreateClient("AiApiClient");
            var payload = new { query = message };
            var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/v1/data/query/1", content);
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI API returned {Status}: {Body}", response.StatusCode, responseString);
                return new AiApiResponse { response = $"AI API error: {response.StatusCode}" };
            }

            try
            {
                return JsonSerializer.Deserialize<AiApiResponse>(responseString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to deserialize AI response");
                return new AiApiResponse { response = _localizer["InvalidAIResponse"] };
            }
        }
    }
}
