using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RolesController : ControllerBase
    {
        private readonly DbEntity _context;

        public RolesController(DbEntity context)
        {
            _context = context;
        }

        // Add Role
        [HttpPost("add-role")]
        public async Task<IActionResult> AddRole(RoleInputDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { Signal = false, Message = "Invalid input data", Data = (object)null });

            if (await _context.Roles.AnyAsync(r => r.Name == dto.Name))
                return Conflict(new { Signal = false, Message = "Role name already exists", Data = (object)null });

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return Ok(new { Signal = true, Message = "Role added successfully", Data = role });
        }

        // Get all Roles with Permissions
        [HttpGet("all-roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.Permissions)
                .ToListAsync();

            var result = roles.Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                CreatedAt = r.CreatedAt
            });

            return Ok(new { Signal = true, Message = "Roles fetched successfully", Data = result });
        }

        // Get Role by Id with Permissions
        [HttpGet("role-by-id-with-permissions/{id}")]
        public async Task<IActionResult> GetRole(Guid id)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = "Role not found",
                    Data = (object)null
                });

            var roleDto = new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                CreatedAt = role.CreatedAt,
                Permissions = role.Permissions?.Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Endpoint = p.Endpoint,
                    Method = p.Method,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt
                }).ToList()
            };

            return Ok(new
            {
                Signal = true,
                Message = "Role fetched successfully",
                Data = roleDto
            });
        }

        // Update Role
        [HttpPut("update-roles/{id:guid}")]
        public async Task<IActionResult> UpdateRole(Guid id, [FromBody] RoleInputDto dto)
        {
            var role = await _context.Roles.FindAsync(id);

            if (role == null)
                return NotFound(new
                {
                    Signal = false,
                    Message = "Role not found",
                    Data = (object)null
                });

            if (dto.Name != null)
                role.Name = dto.Name;

            if (dto.Description != null)
                role.Description = dto.Description;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Role updated successfully",
                Data = new
                {
                    role.Id,
                    role.Name,
                    role.Description
                }
            });
        }


        // Delete Role
        [HttpDelete("delete-role/{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return NotFound(new { Signal = false, Message = "Role not found", Data = (object)null });

            if (role.Users != null && role.Users.Count > 0)
                return BadRequest(new { Signal = false, Message = "Cannot delete role assigned to users", Data = (object)null });

            role.Permissions.Clear();
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

            return Ok(new { Signal = true, Message = "Role deleted successfully", Data = (object)null });
        }

        // Manage Role Permissions
        [HttpPost("manage-role-permissions/{roleId}")]
        public async Task<IActionResult> UpdateRolePermissions(Guid roleId, [FromBody] List<Guid> permissionIds)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null)
                return NotFound(new { Signal = false, Message = "Role not found", Data = (object)null });

            role.Permissions.Clear();

            if (permissionIds != null && permissionIds.Any())
            {
                var permissions = await _context.Permissions
                    .Where(p => permissionIds.Contains(p.Id))
                    .ToListAsync();

                foreach (var p in permissions)
                    role.Permissions.Add(p);
            }

            await _context.SaveChangesAsync();
            return Ok(new { Signal = true, Message = "Role permissions updated successfully", Data = (object)null });
        }
    }
}
