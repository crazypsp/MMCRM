using Microsoft.EntityFrameworkCore;
using MMCRM.Business.Common;
using MMCRM.Business.Jobs.Interface;
using MMCRM.Data.Context;
using MMCRM.Entities.Jobs;

// ✅ Enum ayrımı (çok kritik)
using EntityJobStatus = MMCRM.Entities.Common.JobStatus;
using EntityJobType = MMCRM.Entities.Common.JobType;

using BusinessJobStatus = MMCRM.Business.Jobs.JobStatus;
using BusinessJobType = MMCRM.Business.Jobs.JobType;

namespace MMCRM.Business.Jobs.Manager
{
    public sealed class JobManager : IJobManager
    {
        private readonly MmcrmDbContext _db;

        public JobManager(MmcrmDbContext db)
        {
            _db = db;
        }

        public async Task<BackgroundJob?> ClaimNextAsync(Guid officeId, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // ✅ Join yerine query syntax: CS0411 kesin biter
            var job = await
                (from j in _db.BackgroundJobs
                 join c in _db.ClientCompanies on j.CompanyId equals c.Id
                 where j.Status == EntityJobStatus.Pending
                       && c.AccountantOfficeId == officeId
                 orderby j.CreatedAtUtc
                 select j)
                .FirstOrDefaultAsync(ct);

            if (job is null)
            {
                await tx.CommitAsync(ct);
                return null;
            }

            job.Status = EntityJobStatus.Running;
            job.StartedAtUtc = DateTime.UtcNow;
            job.ProgressPercent = 1;
            job.Message = "Agent tarafından alındı.";

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return job;
        }

        public async Task<BackgroundJob> EnqueueAsync(
            Guid companyId,
            JobClient client,
            BusinessJobType type,
            string payloadJson,
            Guid createdByUserId,
            CancellationToken ct)
        {
            var job = new BackgroundJob
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,

                // Entity'de bunlar int alan: dokunmuyoruz
                Client = (int)client,
                Type = (int)type,

                // ✅ Entity enum alanlar: doğru tipe map
                Status = ToEntityStatus(BusinessJobStatus.Queued), // Queued -> Pending
                JobType = ToEntityJobType(type),

                PayloadJson = payloadJson,
                CreatedByUserId = createdByUserId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedAtUtc2 = DateTime.UtcNow,
                ProgressPercent = 0
            };

            _db.BackgroundJobs.Add(job);
            await _db.SaveChangesAsync(ct);

            return job;
        }

        public async Task<BackgroundJob?> GetAsync(Guid jobId, CancellationToken ct)
        {
            return await _db.BackgroundJobs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == jobId, ct);
        }

        public async Task<List<BackgroundJob>> ListCompanyJobsAsync(Guid companyId, int take, CancellationToken ct)
        {
            return await _db.BackgroundJobs
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(take)
                .ToListAsync(ct);
        }

        public async Task UpdateProgressAsync(
            Guid jobId,
            BusinessJobStatus status,
            int progressPercent,
            string? message,
            string? error,
            CancellationToken ct)
        {
            var job = await _db.BackgroundJobs
                .FirstOrDefaultAsync(x => x.Id == jobId, ct);

            if (job is null)
                throw new NotFoundException("Job bulunamadı.");

            // ✅ Business -> Entity map
            job.Status = ToEntityStatus(status);

            job.ProgressPercent = Math.Clamp(progressPercent, 0, 100);
            job.Message = message;
            job.Error = error;

            if (status == BusinessJobStatus.Succeeded || status == BusinessJobStatus.Failed)
                job.FinishedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }

        // -------------------------
        // Mapping (yapıyı bozmadan)
        // -------------------------

        private static EntityJobStatus ToEntityStatus(BusinessJobStatus status)
        {
            return status switch
            {
                BusinessJobStatus.Queued => EntityJobStatus.Pending,   // ✅ farklı isim
                BusinessJobStatus.Running => EntityJobStatus.Running,
                BusinessJobStatus.Succeeded => EntityJobStatus.Succeeded,
                BusinessJobStatus.Failed => EntityJobStatus.Failed,
                _ => EntityJobStatus.Pending
            };
        }

        private static EntityJobType ToEntityJobType(BusinessJobType type)
        {
            // Değerler aynı sayısal karşılığa sahipse cast yeterli.
            return (EntityJobType)(int)type;
        }
    }
}
