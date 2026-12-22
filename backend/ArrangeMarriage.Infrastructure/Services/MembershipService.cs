using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ArrangeMarriage.Application.Interfaces;
using ArrangeMarriage.Domain.Entities;
using ArrangeMarriage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ArrangeMarriage.Infrastructure.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly ApplicationDbContext _context;

        public MembershipService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MembershipPackage>> GetPackagesAsync()
        {
            return await _context.MembershipPackages
                .AsNoTracking()
                .OrderBy(p => p.Price)
                .ToListAsync();
        }

        public async Task<MembershipPackage> CreatePackageAsync(MembershipPackage package)
        {
            var created = new MembershipPackage
            {
                PackageId = Guid.NewGuid(),
                Name = package.Name.Trim(),
                Description = package.Description?.Trim(),
                Price = package.Price,
                DurationDays = package.DurationDays,
                FeaturesJson = package.FeaturesJson,
                CreatedAt = DateTime.UtcNow
            };

            _context.MembershipPackages.Add(created);
            await _context.SaveChangesAsync();
            return created;
        }

        public async Task<Subscription> SubscribeAsync(Guid userId, Guid packageId, bool markPaid)
        {
            if (!await _context.Users.AnyAsync(u => u.UserId == userId))
            {
                throw new KeyNotFoundException($"User {userId} not found.");
            }

            var package = await _context.MembershipPackages.AsNoTracking().FirstOrDefaultAsync(p => p.PackageId == packageId);
            if (package == null)
            {
                throw new KeyNotFoundException($"Membership package {packageId} not found.");
            }

            var start = DateTime.UtcNow.Date;
            var subscription = new Subscription
            {
                SubscriptionId = Guid.NewGuid(),
                UserId = userId,
                PackageId = packageId,
                StartDate = start,
                EndDate = start.AddDays(package.DurationDays),
                PaymentStatus = markPaid ? "Paid" : "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            subscription.Package = package;
            return subscription;
        }

        public async Task<IEnumerable<Subscription>> GetUserSubscriptionsAsync(Guid userId)
        {
            return await _context.Subscriptions
                .AsNoTracking()
                .Include(s => s.Package)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateSubscriptionStatusAsync(Guid subscriptionId, string paymentStatus)
        {
            var sub = await _context.Subscriptions.FindAsync(subscriptionId);
            if (sub == null) return false;

            sub.PaymentStatus = paymentStatus;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
