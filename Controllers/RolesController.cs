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
                return BadRequest(ModelState);

            var exists = await _context.Roles.AnyAsync(r => r.Name == dto.Name);
            if (exists)
                return Conflict(new { success = false, message = "Role name already exists" });

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.Now
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Role added successfully", data = role });
        }

        // Get all Roles with Permissions
        [HttpGet("all-roles-with-permissions")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _context.Roles
                .Include(r => r.Permissions) // استخدام Permissions مباشرة
                .ToListAsync();

            var result = roles.Select(r => new
            {
                r.Id,
                r.Name,
                r.Description,
                r.CreatedAt,
                Permissions = r.Permissions?.Select(p => new {
                    p.Id,
                    p.Name,
                    p.Endpoint,
                    p.Method,
                    p.Description,
                    p.CreatedAt
                }).ToList()
            });

            return Ok(new { success = true, data = result });
        }

        // Get Role by Id with Permissions
        [HttpGet("role-by-id-with-permissions/{id}")]
        public async Task<IActionResult> GetRole(Guid id)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return NotFound(new { success = false, message = "Role not found" });

            var result = new
            {
                role.Id,
                role.Name,
                role.Description,
                role.CreatedAt,
                Permissions = role.Permissions?.Select(p => new {
                    p.Id,
                    p.Name,
                    p.Endpoint,
                    p.Method,
                    p.Description,
                    p.CreatedAt
                }).ToList()
            };

            return Ok(new { success = true, data = result });
        }

        // Update Role
        [HttpPut("update-roles/{id}")]
        public async Task<IActionResult> UpdateRole(Guid id, RoleInputDto dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
                return NotFound(new { success = false, message = "Role not found" });

            role.Name = dto.Name;
            role.Description = dto.Description;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Role updated successfully", data = role });
        }

        // Delete Role
        [HttpDelete("delete-role/{id}")]
        public async Task<IActionResult> DeleteRole(Guid id)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions) // استخدام Permissions بدلاً من RolePermissions
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                return NotFound(new { success = false, message = "Role not found" });

            if (role.Users == null || role.Users.Count == 0)
            {
                role.Permissions.Clear(); // فصل Permissions قبل الحذف
                _context.Roles.Remove(role);
            }
            else
            {
                return BadRequest(new { success = false, message = "Cannot delete role assigned to users" });
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Role deleted successfully" });
        }

        // Manage Role Permissions
        [HttpPost("manage-role-permissions/{roleId}")]
        public async Task<IActionResult> UpdateRolePermissions(Guid roleId, [FromBody] List<Guid> permissionIds)
        {
            var role = await _context.Roles
                .Include(r => r.Permissions)
                .FirstOrDefaultAsync(r => r.Id == roleId);

            if (role == null)
                return NotFound(new { success = false, message = "Role not found" });

            // إزالة كل Permissions الحالية
            role.Permissions.Clear();

            if (permissionIds != null && permissionIds.Any())
            {
                var permissions = await _context.Permissions
                    .Where(p => permissionIds.Contains(p.Id))
                    .ToListAsync();

                foreach (var p in permissions)
                {
                    role.Permissions.Add(p);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Role permissions updated" });
        }
    }
}
