using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using OnlineTesting.Domain.Content;
using OnlineTesting.Domain.Payments;
using OnlineTesting.Domain.Progress;
using OnlineTesting.Domain.Subscriptions;
using OnlineTesting.Domain.Teacher;
using OnlineTesting.Domain.Tests;
using OnlineTesting.Domain.Users;

namespace OnlineTesting.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<ExternalLogin> ExternalLogins { get; }
    DbSet<PhoneLoginCode> PhoneLoginCodes { get; }
    DbSet<Language> Languages { get; }
    DbSet<Topic> Topics { get; }
    DbSet<TopicTranslation> TopicTranslations { get; }
    DbSet<Question> Questions { get; }
    DbSet<QuestionTranslation> QuestionTranslations { get; }
    DbSet<Answer> Answers { get; }
    DbSet<AnswerTranslation> AnswerTranslations { get; }
    DbSet<Bilet> Bilets { get; }
    DbSet<BiletQuestion> BiletQuestions { get; }
    DbSet<Attempt> Attempts { get; }
    DbSet<AttemptQuestion> AttemptQuestions { get; }
    DbSet<UserDailyActivity> UserDailyActivities { get; }
    DbSet<TeacherApplication> TeacherApplications { get; }
    DbSet<Group> Groups { get; }
    DbSet<GroupMember> GroupMembers { get; }
    DbSet<TestLink> TestLinks { get; }
    DbSet<SubscriptionPlan> SubscriptionPlans { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<PaymentOrder> PaymentOrders { get; }
    DbSet<PaymeTransaction> PaymeTransactions { get; }
    DbSet<ClickTransaction> ClickTransactions { get; }
    DbSet<RoadSignCategory> RoadSignCategories { get; }
    DbSet<RoadSignCategoryTranslation> RoadSignCategoryTranslations { get; }
    DbSet<RoadSign> RoadSigns { get; }
    DbSet<RoadSignTranslation> RoadSignTranslations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}