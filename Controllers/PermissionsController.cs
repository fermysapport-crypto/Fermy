using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using Microsoft.Extensions.Localization;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PermissionsController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IStringLocalizer<PermissionsController> _localizer;

        public PermissionsController(DbEntity context, IStringLocalizer<PermissionsController> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        // Add new Permission
        [HttpPost("add-permission")]
        public async Task<IActionResult> AddPermission([FromBody] PermissionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = _localizer["InvalidData"], Data = (object)null });

            var exists = await _context.Permissions
                .AnyAsync(p => p.Name == dto.Name && p.Endpoint == dto.Endpoint && p.Method == dto.Method);

            if (exists)
                return Conflict(new { Signal = false, Message = _localizer["PermissionExists"], Data = (object)null });

            var permission = new Permission
            {
                Name = dto.Name.Trim(),
                Endpoint = dto.Endpoint.ToLower(),
                Method = dto.Method.ToUpper(),
                Description = dto.Description?.Trim()
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionAdded"],
                Data = permission
            });
        }

        // Get all Permissions
        [HttpGet("all-permissions")]
        public async Task<IActionResult> GetPermissions()
        {
            var permissions = await _context.Permissions.ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionsFetched"],
                Data = permissions
            });
        }

        // Update Permission
        [HttpPut("update-permission/{id:guid}")]
        public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] PermissionDto dto)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null)
                return NotFound(new { Signal = false, Message = _localizer["PermissionNotFound"], Data = (object)null });

            permission.Name = dto.Name.Trim();
            permission.Endpoint = dto.Endpoint.ToLower();
            permission.Method = dto.Method.ToUpper();
            permission.Description = dto.Description?.Trim();

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionUpdated"],
                Data = permission
            });
        }

        // Delete Permission
        [HttpDelete("delete-permission/{id:guid}")]
        public async Task<IActionResult> DeletePermission(Guid id)
        {
            var permission = await _context.Permissions
                .Include(p => p.Roles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
                return NotFound(new { Signal = false, Message = _localizer["PermissionNotFound"], Data = (object)null });

            if (permission.Roles != null && permission.Roles.Any())
                return BadRequest(new { Signal = false, Message = _localizer["PermissionInUse"], Data = (object)null });

            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionDeleted"],
                Data = (object)null
            });
        }
    }
}
