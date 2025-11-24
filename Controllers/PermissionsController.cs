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
            var permissions = await _context.Permissions
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Endpoint = p.Endpoint,
                    Method = p.Method,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionsFetched"],
                Data = permissions
            });
        }

        [HttpGet("permissions/{id:guid}")]
        public async Task<IActionResult> GetPermissionById(Guid id)
        {
            var permission = await _context.Permissions
                .Where(p => p.Id == id)
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Endpoint = p.Endpoint,
                    Method = p.Method,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (permission == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = _localizer["PermissionNotFound"]
                });

            return Ok(new
            {
                Signal = true,
                Message = _localizer["PermissionFetched"],
                Data = permission
            });
        }



        [HttpPut("update-permission/{id:guid}")]
        public async Task<IActionResult> UpdatePermission(Guid id, [FromBody] PermissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Signal = false,
                    Message = _localizer["InvalidData"],
                    Data = ModelState
                });
            }

            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null)
            {
                return NotFound(new
                {
                    Signal = false,
                    Message = _localizer["PermissionNotFound"],
                    Data = (object)null
                });
            }

            var name = dto.Name?.Trim();
            var endpoint = dto.Endpoint?.Trim().ToLower();
            var method = dto.Method?.Trim().ToUpper();
            var description = dto.Description?.Trim();

            var validMethods = new[] { "GET", "POST", "PUT", "PATCH", "DELETE" };
            if (!validMethods.Contains(method))
            {
                return BadRequest(new
                {
                    Signal = false,
                    Message = _localizer["InvalidHttpMethod"],
                    Data = method
                });
            }
            var existing = await _context.Permissions
                .Where(p => p.Id != id &&
                            p.Endpoint.ToLower() == endpoint &&
                            p.Method.ToUpper() == method)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                return Conflict(new
                {
                    Signal = false,
                    Message = _localizer["PermissionAlreadyExists"],
                    Data = new
                    {
                        endpoint,
                        method
                    }
                });
            }

            if (dto.Name != null)
                permission.Name = name;

            if (dto.Endpoint != null)
                permission.Endpoint = endpoint;

            if (dto.Method != null)
                permission.Method = method;

            if (dto.Description != null)
                permission.Description = description;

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
