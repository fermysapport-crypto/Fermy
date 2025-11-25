using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Helpers;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AdminDashboardController : Controller
    {
        private readonly DbEntity _context;
        private readonly ActivityLogger _activityLogger;
        private readonly NotificationService _notification;
        public AdminDashboardController (DbEntity context, ActivityLogger activityLogger, NotificationService notification)
        {
            _context = context;
            _activityLogger = activityLogger;
            _notification = notification;
        }

        [HttpGet("dashboard/GetOverview")]
        public async Task<IActionResult> GetOverview()
        {
            var totalUsers = await _context.Users.CountAsync();

            var activeSubscriptions = await _context.RequestPlans
                .CountAsync(r => r.Status == "Approved");

            var newRegistrations = await _context.Users
                .CountAsync(u => u.CreatedAt >= DateTime.UtcNow.AddDays(-1));

            var revenue = await _context.RequestPlans
                .Where(r => r.Status == "Approved")
                .Join(
                    _context.Plans,
                    req => req.PlanId,
                    plan => plan.Id,
                    (req, plan) => plan.Price
                )
                .SumAsync();

            var logs = await _context.ActivityLogs.OrderByDescending(l => l.CreatedAt).Take(20).ToListAsync();


            return Ok(new
            {
                Signal = true,
                Message = "Dashboard overview loaded",
                Data = new
                {
                    TotalUsers = totalUsers,
                    ActiveSubscriptions = activeSubscriptions,
                    NewRegistrations = newRegistrations,
                    Revenue = revenue,
                    RecentActivity = logs
                }
            });
        }


        [HttpGet("dashboard/GetServiceProviders")]
        public async Task<IActionResult> GetServiceProviders([FromQuery] bool? isActive)
        {
            var query = _context.Users
                .Include(u => u.ServiceProvider)
                .Where(u => u.ServiceProvider != null)
                .AsQueryable();

            // Filter by activation status
            if (isActive.HasValue)
                query = query.Where(u => u.ServiceProvider.IsActivated == isActive.Value);

            var results = await query.Select(u => new UserWithServiceProviderDto
            {
                UserId = u.Id,
                Name = u.Name,
                Email = u.Email,

                License = u.ServiceProvider.License,
                BarNumber = u.ServiceProvider.BarNumber,
                Services = u.ServiceProvider.Services,
                Specializations = u.ServiceProvider.Specializations,
                ExperienceYears = u.ServiceProvider.ExperienceYears,
                IsActivated = u.ServiceProvider.IsActivated
            })
            .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Service providers fetched successfully",
                Data = results
            });
        }

        [HttpPut("dashboard/UpdateServiceProviderStatus/{id}")]
        public async Task<IActionResult> UpdateServiceProviderStatus(Guid id, [FromBody] int num)
        {
            if (num !=1 || num != 0)
                return BadRequest(new
                {
                    Signal = false,
                    Message = "Status must be 1 (approve) or 0 (reject)."
                });

            var provider = await _context.ServiceProviders
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (provider == null)
            {
                return NotFound(new
                {
                    Signal = false,
                    Message = "Service provider not found"
                });
            }

            // APPROVE
            if (num == 1)
            {
                if (provider.IsActivated)
                {
                    return BadRequest(new
                    {
                        Signal = false,
                        Message = "Service provider is already activated"
                    });
                }

                provider.IsActivated = true;
                await _context.SaveChangesAsync();

                await _activityLogger.LogAsync(ActivityEventType.ActivationConfirmed, provider.UserId, provider.Id);

                await _notification.PushAsync(provider.UserId,
                    "Service Provider Approved",
                    "Your service provider has been activated.");

                return Ok(new
                {
                    Signal = true,
                    Message = "Service provider approved successfully",
                    Data = provider
                });
            }

            // REJECT
            if (num == 0)
            {
                if (!provider.IsActivated)
                {
                    return BadRequest(new
                    {
                        Signal = false,
                        Message = "Service provider is already rejected"
                    });
                }

                provider.IsActivated = false;
                await _context.SaveChangesAsync();

                await _activityLogger.LogAsync(ActivityEventType.ActivationReject, provider.UserId, provider.Id);

                await _notification.PushAsync(provider.UserId,
                    "Service Provider Rejected",
                    "Your service provider request was rejected.");

                return Ok(new
                {
                    Signal = true,
                    Message = "Service provider rejected successfully",
                    Data = provider
                });
            }

            return BadRequest(new
            {
                Signal = false,
                Message = "Invalid status."
            });
        }

        [HttpGet("dashboard/GetAllRequestsPlans")]
        public async Task<IActionResult> GetAllRequestsPlans()
        {
            var requests = await _context.RequestPlans
                .Include(r => r.User)
                .Include(r => r.company)
                .Include(r => r.Plan)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Requests fetched successfully",
                Data = requests
            });
        }

        [HttpGet("dashboard/GetUserRequestsPlan/{userId:guid}")]
        public async Task<IActionResult> GetUserRequestsPlan(Guid userId)
        {
            var requests = await _context.RequestPlans
                .Where(r => r.UserId == userId)
                .Include(r => r.Plan)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "User requests fetched",
                Data = requests
            });
        }

        [HttpGet("dashboard/GetCompanyRequestsPlans/{companyId:guid}")]
        public async Task<IActionResult> GetCompanyRequestsPlans(Guid companyId)
        {
            var requests = await _context.RequestPlans
                .Where(r => r.companyId == companyId)
                .Include(r => r.User)
                .Include(r => r.Plan)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Company requests fetched",
                Data = requests
            });
        }
        [HttpPost("dashboard/UpdatePlanRequestStatus/{id:guid}")]
        public async Task<IActionResult> UpdatePlanRequestStatus(Guid id, [FromBody] int status)
        {
            
            if (status != 1 && status != 0)
            {
                return BadRequest(new
                {
                    Signal = false,
                    Message = "Status must be 1 (approve) or 0 (reject)"
                });
            }

            var req = await _context.RequestPlans.FindAsync(id);
            if (req == null)
                return NotFound(new { Signal = false, Message = "Request not found" });

            req.UpdatedAt = DateTime.UtcNow;

            // APPROVE
            if (status == 1)
            {
                req.Status = "Approved";

                if (req.companyId != Guid.Empty)
                {
                    var company = await _context.Companies.FindAsync(req.companyId);
                    if (company != null)
                        company.PlanId = req.PlanId;
                }
                else
                {
                    var user = await _context.Users.FindAsync(req.UserId);
                    if (user != null)
                        user.PlanId = req.PlanId;
                }

                await _context.SaveChangesAsync();

                await _activityLogger.LogAsync(ActivityEventType.SubscriptionConfirmed, req.UserId, req.Id);
                await _notification.PushAsync(req.UserId,
                    "Plan Approved",
                    "Your plan request has been approved!");

                return Ok(new
                {
                    Signal = true,
                    Message = "Plan approved successfully",
                    Data = req
                });
            }

            // REJECT
            if (status == 0)
            {
                req.Status = "Rejected";

                await _context.SaveChangesAsync();

                await _activityLogger.LogAsync(ActivityEventType.SubscriptionReject, req.UserId, req.Id);
                await _notification.PushAsync(req.UserId,
                    "Plan Rejected",
                    "Your plan request has been rejected.");

                return Ok(new
                {
                    Signal = true,
                    Message = "Plan rejected successfully",
                    Data = req
                });
            }

            return BadRequest(new { Signal = false, Message = "Invalid status" });
        }
        [HttpGet("dashboard/GetPlanRequestsSummary")]
        public async Task<IActionResult> GetPlanRequestsSummary()
        {
            var total = await _context.RequestPlans.CountAsync();
            var pending = await _context.RequestPlans.CountAsync(r => r.Status == "Pending");
            var approved = await _context.RequestPlans.CountAsync(r => r.Status == "Approved");
            var rejected = await _context.RequestPlans.CountAsync(r => r.Status == "Rejected");

            var today = DateTime.UtcNow.Date;
            var weekAgo = DateTime.UtcNow.AddDays(-7);
            var monthAgo = DateTime.UtcNow.AddDays(-30);

            var todayRequests = await _context.RequestPlans.CountAsync(r => r.CreatedAt >= today);
            var weekRequests = await _context.RequestPlans.CountAsync(r => r.CreatedAt >= weekAgo);
            var monthRequests = await _context.RequestPlans.CountAsync(r => r.CreatedAt >= monthAgo);

            var topRequestedPlans = await _context.RequestPlans
                .GroupBy(r => r.PlanId)
                .Select(g => new { PlanId = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();

            var topUsers = await _context.RequestPlans
                .GroupBy(r => r.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5)
                .ToListAsync();

            return Ok(new
            {
                Signal = true,
                Message = "Summary fetched successfully",
                Data = new
                {
                    total,
                    pending,
                    approved,
                    rejected,
                    todayRequests,
                    weekRequests,
                    monthRequests,
                    topRequestedPlans,
                    topUsers
                }
            });
        }

    }
}
