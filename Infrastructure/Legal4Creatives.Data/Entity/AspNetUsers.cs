using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class AspNetUsers
    {
        public AspNetUsers()
        {
            AspNetUserClaims = new HashSet<AspNetUserClaims>();
            AspNetUserLogins = new HashSet<AspNetUserLogins>();
            AspNetUserRoles = new HashSet<AspNetUserRoles>();
            BusinessFormationLlcformSubmitUserDetails = new HashSet<BusinessFormationLlcformSubmitUserDetails>();
            CopyRightRegistrationApplicationSubmitUserDetails = new HashSet<CopyRightRegistrationApplicationSubmitUserDetails>();
            CorporationFormSubmitUserDetails = new HashSet<CorporationFormSubmitUserDetails>();
            PaymentTransaction = new HashSet<PaymentTransaction>();
            TradeMarkFormSubmitUserDetails = new HashSet<TradeMarkFormSubmitUserDetails>();
            UserServicePurchaseDetails = new HashSet<UserServicePurchaseDetails>();
            UserSubscriptionDetails = new HashSet<UserSubscriptionDetails>();
        }

        public string Id { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Email { get; set; }
        public string NormalizedEmail { get; set; }
        public short EmailConfirmed { get; set; }
        public string PasswordHash { get; set; }
        public string SecurityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
        public string PhoneNumber { get; set; }
        public short PhoneNumberConfirmed { get; set; }
        public short TwoFactorEnabled { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public short LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ProfileImage { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public short IsTermsAccepted { get; set; }
        public string Address { get; set; }
        public string Profession { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
        public string Industry { get; set; }
        public string StripeCustomerId { get; set; }

        public virtual ICollection<AspNetUserClaims> AspNetUserClaims { get; set; }
        public virtual ICollection<AspNetUserLogins> AspNetUserLogins { get; set; }
        public virtual ICollection<AspNetUserRoles> AspNetUserRoles { get; set; }
        public virtual ICollection<BusinessFormationLlcformSubmitUserDetails> BusinessFormationLlcformSubmitUserDetails { get; set; }
        public virtual ICollection<CopyRightRegistrationApplicationSubmitUserDetails> CopyRightRegistrationApplicationSubmitUserDetails { get; set; }
        public virtual ICollection<CorporationFormSubmitUserDetails> CorporationFormSubmitUserDetails { get; set; }
        public virtual ICollection<PaymentTransaction> PaymentTransaction { get; set; }
        public virtual ICollection<TradeMarkFormSubmitUserDetails> TradeMarkFormSubmitUserDetails { get; set; }
        public virtual ICollection<UserServicePurchaseDetails> UserServicePurchaseDetails { get; set; }
        public virtual ICollection<UserSubscriptionDetails> UserSubscriptionDetails { get; set; }
    }
}
