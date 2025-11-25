using System;
using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public enum ActivityEventType
    {
        Register,
        SubscriptionRequested,
        SubscriptionConfirmed,
        SubscriptionReject,
        ContactLawyer,
        ServiceProviderRequest,
        ActivationReject,
        ActivationConfirmed,
        AddCompany,
        AddUser,
        Login,
        Logout,
    }

    public class ActivityLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? UserId { get; set; }
        public virtual User? User { get; set; }

        public ActivityEventType EventType { get; set; }

        public Guid? RelatedEntityId { get; set; }
        public string? Details { get; set; }      

        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
