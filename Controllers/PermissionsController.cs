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
    public class PermissionsController : Controller
    {
        private readonly DbEntity _context;
        public PermissionsController(DbEntity context)
        {
            _context = context;
        }

        // Add new Permission
        [HttpPost("add-permission")]
        public async Task<IActionResult> AddPermission(PermissionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.Permissions
                .AnyAsync(p => p.Name == dto.Name && p.Endpoint == dto.Endpoint && p.Method == dto.Method);
            if (exists)
                return Conflict(new { success = false, message = "Permission already exists" });

            var permission = new Permission
            {
                Name = dto.Name,
                Endpoint = dto.Endpoint.ToLower(),
                Method = dto.Method.ToUpper(),
                Description = dto.Description
            };

            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Permission added successfully", permission });
        }

        // All Permissions
        [HttpGet("all-permissions")]
        public async Task<IActionResult> GetPermissions()
        {
            var permissions = await _context.Permissions.ToListAsync();
            return Ok(new { success = true, data = permissions });
        }

        // Update Permission
        [HttpPut("update-permission/{id:guid}")]
        public async Task<IActionResult> UpdatePermission(Guid id, PermissionDto dto)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null)
                return NotFound(new { success = false, message = "Permission not found" });

            permission.Name = dto.Name;
            permission.Endpoint = dto.Endpoint.ToLower();
            permission.Method = dto.Method.ToUpper();
            permission.Description = dto.Description;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Permission updated successfully", data = permission });
        }

        // DELETE PERMISSION BY ID
        [HttpDelete("delete-permission/{id:guid}")]
        public async Task<IActionResult> DeletePermission(Guid id)
        {
            var permission = await _context.Permissions
                .Include(p => p.Roles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (permission == null)
                return NotFound(new { success = false, message = "Permission not found" });

            if (permission.Roles == null || permission.Roles.Count == 0)
            {
                _context.Permissions.Remove(permission);
            }
            else
            {
                return BadRequest(new { success = false, message = "Cannot delete permission assigned to roles" });
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Permission deleted successfully" });
        }
    }
}
