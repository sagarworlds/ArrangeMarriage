using System;
using System.Linq;
using System.Threading.Tasks;
using ArrangeMarriage.API.Dtos;
using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.API.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin,Staff")]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var totalUsers = await _context.Users.CountAsync();
            var verifiedUsers = await _context.Users.CountAsync(u => u.IsVerified);
            var totalProfiles = await _context.Profiles.CountAsync();
            var totalProposals = await _context.Proposals.CountAsync();
            var totalMeetings = await _context.Meetings.CountAsync();
            var successfulMarriages = await _context.MarriageSuccesses.CountAsync();
            var pendingDocumentsCount = await _context.Documents.CountAsync(d => !d.IsVerified);
            var activeSubscriptions = await _context.Subscriptions.CountAsync(s => s.PaymentStatus == "Paid");

            // Sum in memory to stay provider-agnostic across PostgreSQL and EF InMemory.
            var payments = await _context.Payments.AsNoTracking().ToListAsync();
            var totalRevenue = payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.Amount);
            var pendingPaymentsCount = payments.Count(p => p.Status == PaymentStatus.Pending || p.Status == PaymentStatus.Overdue);

            return Ok(new
            {
                totalUsers,
                verifiedUsers,
                unverifiedUsers = totalUsers - verifiedUsers,
                totalProfiles,
                totalProposals,
                totalMeetings,
                successfulMarriages,
                totalRevenue,
                pendingPaymentsCount,
                activeSubscriptions,
                pendingDocumentsCount
            });
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return Ok(users.Select(UserResponse.From));
        }

        [HttpGet("payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _context.Payments
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(payments);
        }

        [HttpGet("proposals")]
        public async Task<IActionResult> GetAllProposals()
        {
            var proposals = await _context.Proposals
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(proposals);
        }

        [HttpGet("meetings")]
        public async Task<IActionResult> GetAllMeetings()
        {
            var meetings = await _context.Meetings
                .AsNoTracking()
                .OrderByDescending(m => m.MeetingDate)
                .ToListAsync();

            return Ok(meetings);
        }
    }
}
