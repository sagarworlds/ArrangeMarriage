using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ArrangeMarriage.Domain.Entities;

namespace ArrangeMarriage.Application.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipPackage>> GetPackagesAsync();

        Task<MembershipPackage> CreatePackageAsync(MembershipPackage package);

        /// <summary>Creates a subscription for <paramref name="userId"/> to <paramref name="packageId"/>.</summary>
        /// <exception cref="KeyNotFoundException">The user or package does not exist.</exception>
        Task<Subscription> SubscribeAsync(Guid userId, Guid packageId, bool markPaid);

        Task<IEnumerable<Subscription>> GetUserSubscriptionsAsync(Guid userId);

        Task<bool> UpdateSubscriptionStatusAsync(Guid subscriptionId, string paymentStatus);
    }
}
