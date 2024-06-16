using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository;
using BHW.Data.Infrastructure.Repository.Interface;
using BHW.Data.Infrastructure.Repository.Interface.QuizCategory;
using BHW.Data.Infrastructure.UnitOfWork.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
       
        private IConfiguration _configuration;
        private IHttpContextAccessor _httpContextAccessor;
       

        public UnitOfWork(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            
            AuthRepository = new AuthRepository(_context, _configuration, _httpContextAccessor);
            QuizRepository = new QuizRepository(_context, _configuration, _httpContextAccessor);
            QuizAnswersRepository = new QuizAnswersRepository(_context, _configuration, _httpContextAccessor);
            QuizCategoryRepository = new QuizCategoryRepository(_context, _configuration, _httpContextAccessor);
            QuizQuestionRepository = new QuizQuestionRepository(_context, _configuration, _httpContextAccessor);
            QuizQuestionImagesRepository = new QuizQuestionImageRepository(_context, _configuration, _httpContextAccessor);
            QuizQuestionTypesRepository = new QuizQuestionTypesRepository(_context, _configuration, _httpContextAccessor);
            CreateQuizRepository = new CreateQuizRepository(_context, _configuration, _httpContextAccessor);
            EmployeeRepository = new EmployeeRepository(_context, _configuration, _httpContextAccessor);
            QuizRecordRepository = new QuizRecordRepository(_context, _configuration, _httpContextAccessor);
            VideoCategoryRepository = new VideoCategoryRepository(_context, _configuration, _httpContextAccessor);
            TrainingVideoRepository = new TrainingVideoRepository(_context, _configuration, _httpContextAccessor);
            AdminCourseRepository = new AdminCourseRepository(_context, _configuration, _httpContextAccessor);
            TrainingRecordRepository = new TrainingRecordRepository(_context, _configuration, _httpContextAccessor);
            PhishingCategoryRepository = new PhishingCategoryRepository(_context, _configuration, _httpContextAccessor);
            EmailTemplateRepository = new EmailTemplateRepository(_context, _configuration, _httpContextAccessor);
            AdminPhishingRepository = new AdminPhishingRepository(_context, _configuration, _httpContextAccessor);
            PhishingRecordRepository = new PhishingRecordRepository(_context, _configuration, _httpContextAccessor);
            PhishingDomainRepository = new PhishingDomainRepository(_context, _configuration, _httpContextAccessor);
            RootDomainRepository = new RootDomainRepository(_context, _configuration, _httpContextAccessor);
            BackgroundJobRepository = new BackgroundJobRepository(_context, _configuration, _httpContextAccessor);
            AdminUserRepository = new AdminUserRepository(_context, _configuration, _httpContextAccessor);
            UserDepartmentRepository = new UserDepartmentRepository(_context, _configuration, _httpContextAccessor);
            UserDesignationRepository = new UserDesignationRepository(_context, _configuration, _httpContextAccessor);
            UserGroupRepository = new UserGroupRepository(_context, _configuration, _httpContextAccessor);
            NotifyTypeRepository = new NotifyTypeRepository(_context, _configuration, _httpContextAccessor);
            AdminNotificationRepository = new AdminNotificationRepository(_context, _configuration, _httpContextAccessor);
            UserActiveCampaignRepository = new UserActiveCampaignRepository(_context, _configuration, _httpContextAccessor);
            EmailDeliveryStatusRepository = new EmailDeliveryStatusRepository(_context, _configuration, _httpContextAccessor);
            //User Dashboard V2
            PhishingCampaignRepository = new PhishingCampaignRepository(_context, _configuration, _httpContextAccessor);
            UserPhishingReportRepository = new UserPhishingReportRepository(_context, _configuration, _httpContextAccessor);
            PhishingHistoryRepository = new PhishingHistoryRepository(_context, _configuration, _httpContextAccessor);
            TrainingCategoryRepository = new TrainingCategoryRepository(_context, _configuration, _httpContextAccessor);
            TrainingCampaignRepository = new TrainingCampaignRepository(_context, _configuration, _httpContextAccessor);
            TrainingCampaignV2Repositiry = new TrainingCampaignV2Repositiry(_context, _configuration, _httpContextAccessor);
            UserTrainingReportRepositiry = new UserTrainingReportRepositiry(_context, _configuration, _httpContextAccessor);

        }
       
        public IAuthRepository AuthRepository { get; private set; }
        public IQuizRepository QuizRepository { get; private set; }
        public IQuizAnswersRepository QuizAnswersRepository { get; private set; }
        public IQuizQuestionRepository QuizQuestionRepository { get; private set; }
        public IQuizCategoryRepository QuizCategoryRepository { get; private set; }

        public IQuizQuestionImagesRepository QuizQuestionImagesRepository { get; private set; }
        public IQuizQuestionTypesRepository QuizQuestionTypesRepository { get; private set; }
        public ICreateQuizRepository CreateQuizRepository { get; private set; }
        public IEmployeeRepository EmployeeRepository { get; private set; }
        public IQuizRecordRepository QuizRecordRepository { get; private set; } 
        public IVideoCategoryRepository VideoCategoryRepository { get; private set; } 
        public ITrainingVideoRepository TrainingVideoRepository { get; private set; }
        public IAdminCourseRepository AdminCourseRepository { get; private set; }
        public ITrainingRecordRepository TrainingRecordRepository { get; private set; }
        public IPhishingCategoryRepository PhishingCategoryRepository { get; private set; }
        public IEmailTemplateRepository EmailTemplateRepository { get; private set; }
        public IAdminPhishingRepository AdminPhishingRepository { get; private set; }
        public IPhishingRecordRepository PhishingRecordRepository { get; private set; }
        public IPhishingDomainRepository PhishingDomainRepository { get; private set; }
        public IRootDomainRepository RootDomainRepository { get; private set; }
        public IBackgroundJobRepository BackgroundJobRepository { get; private set; }
        public IAdminUserRepository AdminUserRepository { get; private set; }
        public IUserDepartmentRepository UserDepartmentRepository { get; private set; }
        public IUserDesignationRepository UserDesignationRepository { get; private set; }
        public IUserGroupRepository UserGroupRepository { get; private set; }
        public INotifyTypeRepository NotifyTypeRepository { get; private set; }
        public IAdminNotificationRepository AdminNotificationRepository { get; private set; }
        public IUserActiveCampaignRepository UserActiveCampaignRepository { get; private set; }
        public IEmailDeliveryStatusRepository EmailDeliveryStatusRepository { get; private set; }
        //User Dashboard V2
        public IPhishingCampaignRepository PhishingCampaignRepository { get; private set; }
        public IUserPhishingReportRepository UserPhishingReportRepository { get; private set; }
        public IPhishingHistoryRepository PhishingHistoryRepository { get; private set; }
        public ITrainingCategoryRepository TrainingCategoryRepository { get; private set; }
        public ITrainingCampaignRepository TrainingCampaignRepository { get; private set; }
        public ITrainingCampaignV2Repositiry TrainingCampaignV2Repositiry { get; private set; }
        public IUserTrainingReportRepositiry UserTrainingReportRepositiry { get; private set; }
        public async Task<int> SaveChanges()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public Task Save()
        {
            throw new NotImplementedException();
        }
    }
}
