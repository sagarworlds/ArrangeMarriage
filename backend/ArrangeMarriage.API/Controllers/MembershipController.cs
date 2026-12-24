using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ArrangeMarriage.API.Security;
using ArrangeMarriage.Application.Interfaces;
using ArrangeMarriage.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArrangeMarriage.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class MembershipController : ControllerBase
    {
        private static readonly string[] AllowedSubscriptionStatuses = { "Paid", "Pending", "Expired" };

        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [AllowAnonymous]
        [HttpGet("packages")]
        public async Task<IActionResult> GetPackages()
        {
            return Ok(await _membershipService.GetPackagesAsync());
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost("packages")]
        public async Task<IActionResult> CreatePackage([FromBody] MembershipPackage package)
        {
            if (string.IsNullOrWhiteSpace(package.Name) || package.Price < 0 || package.DurationDays <= 0)
            {
                return BadRequest("Package name, non-negative price, and positive duration are required.");
            }

            // The column is jsonb: the database refuses anything that is not valid JSON, so say so up front.
            if (package.FeaturesJson != null && !IsValidJson(package.FeaturesJson))
            {
                return BadRequest("FeaturesJson must be valid JSON.");
            }

            return Ok(await _membershipService.CreatePackageAsync(package));
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request)
        {
            if (!User.CanAccessUser(request.UserId)) return Forbid();

            // Only staff can mark a subscription Paid directly; members start as Pending.
            var markPaid = User.IsStaff() && string.Equals(request.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase);

            try
            {
                return Ok(await _membershipService.SubscribeAsync(request.UserId, request.PackageId, markPaid));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("subscriptions/{userId}")]
        public async Task<IActionResult> GetUserSubscriptions(Guid userId)
        {
            if (!User.CanAccessUser(userId)) return Forbid();
            return Ok(await _membershipService.GetUserSubscriptionsAsync(userId));
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPut("subscriptions/{subscriptionId}/status")]
        public async Task<IActionResult> UpdateSubscriptionStatus(Guid subscriptionId, [FromBody] SubscriptionStatusUpdate request)
        {
            var matched = AllowedSubscriptionStatuses.FirstOrDefault(
                s => string.Equals(s, request.PaymentStatus, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                return BadRequest("Status must be Paid, Pending, or Expired.");
            }

            var updated = await _membershipService.UpdateSubscriptionStatusAsync(subscriptionId, matched);
            if (!updated) return NotFound();
            return Ok("Subscription status updated successfully");
        }

        private static bool IsValidJson(string text)
        {
            try
            {
                using var _ = JsonDocument.Parse(text);
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }

    public class SubscribeRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid PackageId { get; set; }

        public string? PaymentStatus { get; set; }
    }

    public class SubscriptionStatusUpdate
    {
        [Required]
        public string PaymentStatus { get; set; } = string.Empty;
    }
}
