using BHW.Common.AdminModels;
using BHW.Common.Models;
using BHW.Data.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<SystemUsers> SystemUsers { get; set; }
        public DbSet<Quiz> Quiz { get; set; }
        public DbSet<QuizCategories> QuizCategories { get; set; }
        public DbSet<QuizQuestionImages> QuizQuestionImages { get; set; }
        public DbSet<QuizQuestionTypes> QuizQuestionTypes { get; set; }
        public DbSet<QuizQuestions> QuizQuestions { get; set; }
        public DbSet<QuizesAnswers> QuizesAnswers { get; set; }
        public DbSet<CreateQuiz> CreateQuiz { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<QuizRecord> QuizRecord { get; set; }
        public DbSet<DeliveryStatus> DeliveryStatus { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<VideoCategory> VideoCategory { get; set; }
        public DbSet<TrainingRecord> EmployeeTrainingRecord { get; set; }
        public DbSet<AdminCourse> AdminCourse { get; set; }
        public DbSet<PhishingCategory>  PhishingCategories { get; set; }
        public DbSet<EmailTemplate> EmailTemplate { get; set; }
        public DbSet<AdminPhishing> AdminPhishing { get; set; }
        public DbSet<PhishingRecord> PhishingRecord { get; set; }
        public DbSet<LandingPage> LandingPage { get; set; }
        public DbSet<PhishingDomain> PhishingDomain { get; set; }
        public DbSet<RootDomain> RootDomain { get; set; }
        public DbSet<BackgroundJob> BackgroundJob { get; set; }
        public DbSet<AdminUser> AdminUser { get; set; }
        public DbSet<UserDepartment> UserDepartment { get; set; }
        public DbSet<UserGroup> UserGroup { get; set; }
        public DbSet<UserDesignation> UserDesignation { get; set; }
        public DbSet<NotificationType> NotificationType { get; set; }
        public DbSet<AdminNotification> AdminNotification { get; set; }
        public DbSet<UserActiveCampaign> UserActiveCampaign { get; set; }
        public DbSet<PhishingCampaign> PhishingCampaign { get; set; }
        public DbSet<UserPhishingReport> UserPhishingReport { get; set; }
        public DbSet<PhishingCampaignHistory> PhishingCampaignHistory { get; set; }
        //public DbSet<TrainingCampaign> TrainingCampaign { get; set; }
        public DbSet<TrainingCampaignV2> TrainingCampaignV2 { get; set; }
        public DbSet<TrainingCategory> TrainingCategory { get; set; }
        public DbSet<UserTrainingReport> UserTrainingReport { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
