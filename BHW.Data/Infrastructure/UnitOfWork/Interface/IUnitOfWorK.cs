using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository;
using BHW.Data.Infrastructure.Repository.Interface;
using BHW.Data.Infrastructure.Repository.Interface.QuizCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Data.Infrastructure.UnitOfWork.Interface
{
    public interface IUnitOfWork
    {
        IQuizQuestionTypesRepository QuizQuestionTypesRepository { get; }
        IQuizCategoryRepository QuizCategoryRepository { get; }
        IAuthRepository AuthRepository { get; }
        IQuizRepository QuizRepository { get; }
        IQuizAnswersRepository QuizAnswersRepository { get; }
        IQuizQuestionRepository QuizQuestionRepository { get; }
        IQuizQuestionImagesRepository QuizQuestionImagesRepository { get; }
        ICreateQuizRepository CreateQuizRepository { get; }
        IEmployeeRepository EmployeeRepository { get; }
        IQuizRecordRepository QuizRecordRepository { get; }
        IVideoCategoryRepository VideoCategoryRepository { get; }
        ITrainingVideoRepository TrainingVideoRepository { get; }
        IAdminCourseRepository AdminCourseRepository { get; }
        ITrainingRecordRepository TrainingRecordRepository { get; }
        IPhishingCategoryRepository PhishingCategoryRepository { get; }
        IEmailTemplateRepository EmailTemplateRepository { get; }
        IAdminPhishingRepository AdminPhishingRepository { get; }
        IPhishingRecordRepository PhishingRecordRepository { get; }
        IPhishingDomainRepository PhishingDomainRepository { get; }
        IRootDomainRepository RootDomainRepository { get; }
        IBackgroundJobRepository BackgroundJobRepository { get; }
        IAdminUserRepository AdminUserRepository { get; }
        IUserDepartmentRepository UserDepartmentRepository { get; }
        IUserDesignationRepository UserDesignationRepository { get; }
        IUserGroupRepository  UserGroupRepository { get; }
        INotifyTypeRepository NotifyTypeRepository { get; }
        IAdminNotificationRepository AdminNotificationRepository { get; }
        IUserActiveCampaignRepository UserActiveCampaignRepository { get; }
        IEmailDeliveryStatusRepository EmailDeliveryStatusRepository {  get; }
        //New Template
        IPhishingCampaignRepository PhishingCampaignRepository { get; }
        IUserPhishingReportRepository UserPhishingReportRepository { get; }
        IPhishingHistoryRepository PhishingHistoryRepository { get; }
        ITrainingCategoryRepository TrainingCategoryRepository { get; }
        ITrainingCampaignRepository TrainingCampaignRepository { get; }
        ITrainingCampaignV2Repositiry TrainingCampaignV2Repositiry { get; }
        IUserTrainingReportRepositiry UserTrainingReportRepositiry { get; }
        Task Save();
        Task<int> SaveChanges();
       
    }
}

