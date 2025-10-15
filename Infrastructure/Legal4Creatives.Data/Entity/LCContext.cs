using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Legal4Creatives.Data.Entity
{
    public partial class LCContext : DbContext
    {
        public LCContext()
        {
        }

        public LCContext(DbContextOptions<LCContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }
        public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }
        public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }
        public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }
        public virtual DbSet<AspNetUserRoles> AspNetUserRoles { get; set; }
        public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }
        public virtual DbSet<AspNetUsers> AspNetUsers { get; set; }
        public virtual DbSet<BusinessFormationLlcformSubmitUserDetails> BusinessFormationLlcformSubmitUserDetails { get; set; }
        public virtual DbSet<City> City { get; set; }
        public virtual DbSet<Cms> Cms { get; set; }
        public virtual DbSet<CopyRightRegistrationApplicationSubmitUserDetails> CopyRightRegistrationApplicationSubmitUserDetails { get; set; }
        public virtual DbSet<CorporationFormSubmitUserDetails> CorporationFormSubmitUserDetails { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<EfmigrationsHistory> EfmigrationsHistory { get; set; }
        public virtual DbSet<EmailTemplate> EmailTemplate { get; set; }
        public virtual DbSet<Faq> Faq { get; set; }
        public virtual DbSet<Industry> Industry { get; set; }
        public virtual DbSet<Logs> Logs { get; set; }
        public virtual DbSet<NewsLetter> NewsLetter { get; set; }
        public virtual DbSet<PaymentTransaction> PaymentTransaction { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<State> State { get; set; }
        public virtual DbSet<Subscription> Subscription { get; set; }
        public virtual DbSet<SubscriptionServices> SubscriptionServices { get; set; }
        public virtual DbSet<TradeMarkFormSubmitUserDetails> TradeMarkFormSubmitUserDetails { get; set; }
        public virtual DbSet<UserServicePurchaseDetails> UserServicePurchaseDetails { get; set; }
        public virtual DbSet<UserSubscriptionDetails> UserSubscriptionDetails { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRoleClaims>(entity =>
            {
                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.Id).HasColumnType("int(11)");

                entity.Property(e => e.RoleId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetRoleClaims)
                    .HasForeignKey(d => d.RoleId);
            });

            modelBuilder.Entity<AspNetRoles>(entity =>
            {
                entity.HasIndex(e => e.NormalizedName)
                    .HasName("RoleNameIndex")
                    .IsUnique();

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.NormalizedName)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.ShortDescription)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<AspNetUserClaims>(entity =>
            {
                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.Id).HasColumnType("int(11)");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserClaims)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserLogins>(entity =>
            {
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey })
                    .HasName("PRIMARY");

                entity.HasIndex(e => e.UserId);

                entity.Property(e => e.LoginProvider)
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.ProviderKey)
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserLogins)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserRoles>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId })
                    .HasName("PRIMARY");

                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.UserId).IsUnicode(false);

                entity.Property(e => e.RoleId).IsUnicode(false);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.RoleId);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserTokens>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name })
                    .HasName("PRIMARY");

                entity.Property(e => e.UserId).IsUnicode(false);

                entity.Property(e => e.LoginProvider)
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<AspNetUsers>(entity =>
            {
                entity.HasIndex(e => e.NormalizedEmail)
                    .HasName("EmailIndex");

                entity.HasIndex(e => e.NormalizedUserName)
                    .HasName("UserNameIndex")
                    .IsUnique();

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.AccessFailedCount).HasColumnType("int(11)");

                entity.Property(e => e.Address)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.City)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CompanyAddress)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CompanyEmail)
                    .HasMaxLength(750)
                    .IsUnicode(false);

                entity.Property(e => e.CompanyName)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.Country)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Email)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.EmailConfirmed).HasColumnType("bit(1)");

                entity.Property(e => e.FirstName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Industry)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IsTermsAccepted).HasColumnType("bit(1)");

                entity.Property(e => e.LastName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LockoutEnabled).HasColumnType("bit(1)");

                entity.Property(e => e.NormalizedEmail)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.NormalizedUserName)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneNumberConfirmed).HasColumnType("bit(1)");

                entity.Property(e => e.Profession)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.State)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.StripeCustomerId)
                    .HasMaxLength(750)
                    .IsUnicode(false);

                entity.Property(e => e.TwoFactorEnabled).HasColumnType("bit(1)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<BusinessFormationLlcformSubmitUserDetails>(entity =>
            {
                entity.ToTable("BusinessFormationLLCFormSubmitUserDetails");

                entity.HasIndex(e => e.UserId)
                    .HasName("FK_BusinessFormationLLCFormSubmitUserDetails_AspNetUsers_UserId");

                entity.HasIndex(e => e.UserServicePurchaseId)
                    .HasName("FK_BusinessFormationLLCFormSubmitUserDetails_UserServicePurchase");

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.AgentInformation)
                    .HasColumnName("Agent_Information")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.ImaCity)
                    .HasColumnName("IMA_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ImaState)
                    .HasColumnName("IMA_State")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ImaStreetAddress)
                    .HasColumnName("IMA_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.ImaZipPostalCode)
                    .HasColumnName("IMA_ZipPostalCode")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualCity)
                    .HasColumnName("Individual_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualFirstLastName)
                    .HasColumnName("Individual_FirstLastName")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualState)
                    .HasColumnName("Individual_State")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualStreetAddress)
                    .HasColumnName("Individual_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualZipPostalCode)
                    .HasColumnName("Individual_ZipPostalCode")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IsFutureFileDateSelect).HasColumnType("bit(1)");

                entity.Property(e => e.IsaCity)
                    .HasColumnName("ISA_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IsaState)
                    .HasColumnName("ISA_State")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IsaStreetAddress)
                    .HasColumnName("ISA_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.IsaZipPostalCode)
                    .HasColumnName("ISA_ZipPostalCode")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Llcidentifier)
                    .HasColumnName("LLCIdentifier")
                    .HasColumnType("smallint(4)");

                entity.Property(e => e.LlcmanagementStructure)
                    .HasColumnName("LLCManagementStructure")
                    .HasColumnType("smallint(4)");

                entity.Property(e => e.Llcname)
                    .HasColumnName("LLCName")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.OrganizerEmail)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.OrganizerName)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.OrganizerReEnterEmail)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.TypeOfServiceProcess).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.UserServicePurchaseId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.BusinessFormationLlcformSubmitUserDetails)
                    .HasForeignKey(d => d.UserId);

                entity.HasOne(d => d.UserServicePurchase)
                    .WithMany(p => p.BusinessFormationLlcformSubmitUserDetails)
                    .HasForeignKey(d => d.UserServicePurchaseId)
                    .HasConstraintName("FK_BusinessFormationLLCFormSubmitUserDetails_UserServicePurchase");
            });

            modelBuilder.Entity<City>(entity =>
            {
                entity.HasIndex(e => e.StateId)
                    .HasName("FK_City_State_StateId");

                entity.Property(e => e.CityId).HasColumnType("int(11)");

                entity.Property(e => e.CityName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.StateId).HasColumnType("int(11)");

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.State)
                    .WithMany(p => p.City)
                    .HasForeignKey(d => d.StateId);
            });

            modelBuilder.Entity<Cms>(entity =>
            {
                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.Content).IsRequired();

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Key)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.MetaDescription).IsRequired();

                entity.Property(e => e.MetaKeyword).IsRequired();

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<CopyRightRegistrationApplicationSubmitUserDetails>(entity =>
            {
                entity.HasIndex(e => e.UserId)
                    .HasName("FK_CopyRightRegistration_AspNetUsers_UserId");

                entity.HasIndex(e => e.UserServicePurchasedId)
                    .HasName("FK_CopyRightRegistration_UserServicePurchaseDetails_Id");

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.AdditionalNotes)
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.CcAddress)
                    .HasColumnName("CC_Address")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CcEmail)
                    .HasColumnName("CC_Email")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.CcPhone).HasColumnName("CC_Phone");

                entity.Property(e => e.CitizenshipOrDomicile)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.CopyRightAuthorDob).HasColumnName("CopyRightAuthorDOB");

                entity.Property(e => e.CopyRightAuthorDod)
                    .HasColumnName("CopyRightAuthorDOD")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.CreationWorkYear)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.IsAuthorWorkMadeForHire).HasColumnType("smallint(4)");

                entity.Property(e => e.NatureOfAuthorship)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.NatureOfWork).HasColumnType("smallint(4)");

                entity.Property(e => e.PreviousOrAlternateTitle)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.PrintName)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.RegistrationOfWork).HasColumnType("smallint(4)");

                entity.Property(e => e.Signature)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.TitleOfWork)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.UserServicePurchasedId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.WorkVersion).HasColumnType("smallint(4)");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.CopyRightRegistrationApplicationSubmitUserDetails)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_CopyRightRegistration_AspNetUsers_UserId");

                entity.HasOne(d => d.UserServicePurchased)
                    .WithMany(p => p.CopyRightRegistrationApplicationSubmitUserDetails)
                    .HasForeignKey(d => d.UserServicePurchasedId)
                    .HasConstraintName("FK_CopyRightRegistration_UserServicePurchaseDetails_Id");
            });

            modelBuilder.Entity<CorporationFormSubmitUserDetails>(entity =>
            {
                entity.HasIndex(e => e.UserId)
                    .HasName("FK_CorporationFormSubmitUserDetails_AspNetUsers_UserId");

                entity.HasIndex(e => e.UserServicePurchasedId)
                    .HasName("FK_CorporationFormSubmitUserDetails_UserServicePurchaseDetails_U");

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.AgentInformation)
                    .HasColumnName("Agent_Information")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CorporationName)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.FillingDateSelection).HasColumnType("smallint(4)");

                entity.Property(e => e.ImaCity)
                    .HasColumnName("IMA_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ImaCountry)
                    .HasColumnName("IMA_Country")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ImaStreetAddress)
                    .HasColumnName("IMA_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualCity)
                    .HasColumnName("Individual_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualFirstLastName)
                    .HasColumnName("Individual_FirstLastName")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualState)
                    .HasColumnName("Individual_State")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualStreetAddress)
                    .HasColumnName("Individual_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualZipPostalCode)
                    .HasColumnName("Individual_ZipPostalCode")
                    .HasMaxLength(400)
                    .IsUnicode(false);

                entity.Property(e => e.IsCorporationStatementConfirmed).HasColumnType("bit(1)");

                entity.Property(e => e.IsaCity)
                    .HasColumnName("ISA_City")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IsaCountry)
                    .HasColumnName("ISA_Country")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IsaStreetAddress)
                    .HasColumnName("ISA_StreetAddress")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.TotalNumberOfShares).HasColumnType("int(11)");

                entity.Property(e => e.TypeOfServiceProcess).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.UserServicePurchasedId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.CorporationFormSubmitUserDetails)
                    .HasForeignKey(d => d.UserId);

                entity.HasOne(d => d.UserServicePurchased)
                    .WithMany(p => p.CorporationFormSubmitUserDetails)
                    .HasForeignKey(d => d.UserServicePurchasedId)
                    .HasConstraintName("FK_CorporationFormSubmitUserDetails_UserServicePurchaseDetails_U");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.Property(e => e.CountryId).HasColumnType("int(11)");

                entity.Property(e => e.CountryCodeThreeLetterIso)
                    .HasColumnName("CountryCodeThreeLetterISO")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.CountryCodeTwoLetterIso)
                    .HasColumnName("CountryCodeTwoLetterISO")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.CountryName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EfmigrationsHistory>(entity =>
            {
                entity.HasKey(e => e.MigrationId)
                    .HasName("PRIMARY");

                entity.ToTable("__EFMigrationsHistory");

                entity.Property(e => e.MigrationId)
                    .HasMaxLength(95)
                    .IsUnicode(false);

                entity.Property(e => e.ProductVersion)
                    .IsRequired()
                    .HasMaxLength(32)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EmailTemplate>(entity =>
            {
                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.Body).IsRequired();

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.FromEmail)
                    .IsRequired()
                    .HasMaxLength(600)
                    .IsUnicode(false);

                entity.Property(e => e.FromName)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.Key)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.Subject)
                    .IsRequired()
                    .HasMaxLength(700)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(600)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<Faq>(entity =>
            {
                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.Answer)
                    .IsRequired()
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DisplayOrder).HasColumnType("int(11)");

                entity.Property(e => e.Question)
                    .IsRequired()
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Industry>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.DisplayOrder).HasColumnType("int(11)");

                entity.Property(e => e.IndustryName)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<Logs>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Level)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.TimeStamp)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Ts)
                    .HasColumnName("_ts")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .ValueGeneratedOnAddOrUpdate();
            });

            modelBuilder.Entity<NewsLetter>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.Email)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");
            });

            modelBuilder.Entity<PaymentTransaction>(entity =>
            {
                entity.HasIndex(e => e.UserId)
                    .HasName("FK_PaymentTransaction_AspNetUsers_UserId");

                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.AmoundPaid).HasColumnType("decimal(10,2)");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Discount).HasColumnType("decimal(10,2)");

                entity.Property(e => e.PaymentIntentId)
                    .IsRequired()
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.PaymentStatus)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.PaymentType)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.PromoCode)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.PaymentTransaction)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<Services>(entity =>
            {
                entity.HasIndex(e => e.IndustryId)
                    .HasName("FK__Services_Industry_Id");

                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.AlternatePriceText)
                    .HasMaxLength(787)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.FormMethodName)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.IndustryId)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.IsCallSchedulingEnableForService).HasColumnType("bit(1)");

                entity.Property(e => e.IsFormBasedService).HasColumnType("bit(1)");

                entity.Property(e => e.IsPaidService).HasColumnType("bit(1)");

                entity.Property(e => e.IsTemplateBasedService).HasColumnType("bit(1)");

                entity.Property(e => e.Price).HasColumnType("int(11)");

                entity.Property(e => e.ServiceDescription).IsRequired();

                entity.Property(e => e.ServiceName)
                    .IsRequired()
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Industry)
                    .WithMany(p => p.Services)
                    .HasForeignKey(d => d.IndustryId)
                    .HasConstraintName("FK__Services_Industry_Id");
            });

            modelBuilder.Entity<State>(entity =>
            {
                entity.HasIndex(e => e.CountryId)
                    .HasName("FK_State_Country_CountryId");

                entity.Property(e => e.StateId).HasColumnType("int(11)");

                entity.Property(e => e.CountryId).HasColumnType("int(11)");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.StateCode)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.StateName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.State)
                    .HasForeignKey(d => d.CountryId);
            });

            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.Amount).HasColumnType("int(11)");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Currency)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Description).IsRequired();

                entity.Property(e => e.DisplayOrder).HasColumnType("int(11)");

                entity.Property(e => e.PriceId)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.ProductId)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.RecurringInterval)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.SubscriptionName)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<SubscriptionServices>(entity =>
            {
                entity.HasIndex(e => e.SubscriptionId)
                    .HasName("FK_SubscriptionServices_Subscription_Id");

                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.NumberOfContractReview).HasColumnType("int(11)");

                entity.Property(e => e.NumberOfMins).HasColumnType("int(11)");

                entity.Property(e => e.NumberOfPhoneCalls)
                    .IsRequired()
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.SubscriptionId)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.HasOne(d => d.Subscription)
                    .WithMany(p => p.SubscriptionServices)
                    .HasForeignKey(d => d.SubscriptionId)
                    .HasConstraintName("FK_SubscriptionServices_Subscription_Id");
            });

            modelBuilder.Entity<TradeMarkFormSubmitUserDetails>(entity =>
            {
                entity.HasIndex(e => e.UserId)
                    .HasName("FK_TradeMarkFormSubmitUserDetails_AspNetUsers_UserId");

                entity.HasIndex(e => e.UserServicePurchasedId)
                    .HasName("FK_TradeMarkFormSubmitUserDetails_UserServicePurchase_Id");

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.Address)
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CllcAddress)
                    .HasColumnName("CLLC_Address")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.CllcCompanyName)
                    .HasColumnName("CLLC_CompanyName")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CllcPersonName)
                    .HasColumnName("CLLC_PersonName")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CllcRegisteredAgent)
                    .HasColumnName("CLLC_RegisteredAgent")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.CllcStateOrganized)
                    .HasColumnName("CLLC_StateOrganized")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.CllcTitle)
                    .HasColumnName("CLLC_Title")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ContactPersonName)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.DescribeTheMark)
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.Email)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.FedralApplicationInformation)
                    .HasMaxLength(1500)
                    .IsUnicode(false);

                entity.Property(e => e.GeneralPartnerStateOrganized)
                    .HasColumnName("General_Partner_StateOrganized")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IncludeColorAsMark).HasColumnType("smallint(4)");

                entity.Property(e => e.IndividualAddress)
                    .HasColumnName("Individual_Address")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualBusinessName)
                    .HasColumnName("Individual_BusinessName")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualName)
                    .HasColumnName("Individual_Name")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IndividualSoleProprietor)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.IsAnyFedralApplications).HasColumnType("smallint(4)");

                entity.Property(e => e.NameOfPersonAuthorizedToApplication)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerOfTheTradeMark).HasColumnType("smallint(4)");

                entity.Property(e => e.PartnerShipStateOrganized)
                    .HasColumnName("PartnerShip_StateOrganized")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.PartnershipAddress)
                    .HasColumnName("Partnership_Address")
                    .HasMaxLength(2000)
                    .IsUnicode(false);

                entity.Property(e => e.PartnershipGeneralPartner)
                    .HasColumnName("Partnership_GeneralPartner")
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.PartnershipName)
                    .HasColumnName("Partnership_Name")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.PartnershipTitle)
                    .HasColumnName("Partnership_Title")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.PrintName)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Signature)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.TypeOfTradeMark).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.UserServicePurchasedId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TradeMarkFormSubmitUserDetails)
                    .HasForeignKey(d => d.UserId);

                entity.HasOne(d => d.UserServicePurchased)
                    .WithMany(p => p.TradeMarkFormSubmitUserDetails)
                    .HasForeignKey(d => d.UserServicePurchasedId)
                    .HasConstraintName("FK_TradeMarkFormSubmitUserDetails_UserServicePurchase_Id");
            });

            modelBuilder.Entity<UserServicePurchaseDetails>(entity =>
            {
                entity.HasIndex(e => e.ServiceId)
                    .HasName("FK__UserServicePurchaseDetails_Services_ServiceId");

                entity.HasIndex(e => e.UserId)
                    .HasName("FK__UserServicePurchaseDetails_AspNetUsers_UserId");

                entity.Property(e => e.Id)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ServiceId)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(757)
                    .IsUnicode(false);

                entity.HasOne(d => d.Service)
                    .WithMany(p => p.UserServicePurchaseDetails)
                    .HasForeignKey(d => d.ServiceId)
                    .HasConstraintName("FK__UserServicePurchaseDetails_Services_ServiceId");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserServicePurchaseDetails)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__UserServicePurchaseDetails_AspNetUsers_UserId");
            });

            modelBuilder.Entity<UserSubscriptionDetails>(entity =>
            {
                entity.HasIndex(e => e.SubscriptionId)
                    .HasName("FK_UserSubscriptionDetails_Subscription_SubscriptionId");

                entity.HasIndex(e => e.UserId)
                    .HasName("FK_UserSubscriptionDetails_AspNetUsers_UserId");

                entity.Property(e => e.Id).IsUnicode(false);

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.DiscountPrice).HasColumnType("decimal(10,2)");

                entity.Property(e => e.PromoCode)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.StripeUserSubscribeId)
                    .IsRequired()
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.SubscriptionId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.SubscriptionStatus).HasColumnType("smallint(4)");

                entity.Property(e => e.UpdatedBy)
                    .HasMaxLength(767)
                    .IsUnicode(false);

                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Subscription)
                    .WithMany(p => p.UserSubscriptionDetails)
                    .HasForeignKey(d => d.SubscriptionId);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserSubscriptionDetails)
                    .HasForeignKey(d => d.UserId);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
