using Quaply.Data;
using Quaply.Data.Interfaces;
using Quaply.Data.Models;
using Quaply.Data.Querying.Base;
using Quaply.Data.Querying.WorkExperiences;
using Quaply.Service.Interfaces;
using Quaply.Service.Utilities;

namespace Quaply.Service;

public sealed record WorkExperienceMetrics(
    int PositionCount,
    int CompanyCount,
    int TotalMonths
);

public class WorkExperienceService(
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider
) : IWorkExperienceService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly TimeProvider _timeProvider = timeProvider;

    public Task<WorkExperience?> GetWorkExperienceByIdAsync(int id)
    {
        return _unitOfWork.WorkExperiences.GetByIdAsync(id);
    }

    public async Task<PagedResult<WorkExperience>> GetWorkExperiencesPagedAsync(
        ItemsQuery<WorkExperienceSortField> query
    )
    {
        return await _unitOfWork.WorkExperiences.GetManyPagedAsync(query);
    }

    public async Task<
        PagedResult<WorkExperience>
    > GetDeletedWorkExperiencesPagedAsync(
        DeletedItemsQuery<DeletedWorkExperienceSortField> query
    )
    {
        return await _unitOfWork.WorkExperiences.GetManyDeletedPagedAsync(
            query
        );
    }

    public Task<int> GetWorkExperienceCountAsync()
    {
        return _unitOfWork.WorkExperiences.CountAsync();
    }

    public Task<int> GetDeletedWorkExperienceCountAsync()
    {
        return _unitOfWork.WorkExperiences.CountDeletedAsync();
    }

    public async Task<WorkExperienceMetrics> GetWorkExperienceMetricsAsync()
    {
        List<WorkExperiencePeriod> periods = await _unitOfWork
            .WorkExperiences.GetWorkExperiencePeriodsAsync()
            .ToListAsync();

        DateOnly today = DateOnly.FromDateTime(
            _timeProvider.GetLocalNow().DateTime
        );

        return BuildMetrics(periods, today);
    }

    public async Task CreateWorkExperienceAsync(WorkExperience workExperience)
    {
        _unitOfWork.WorkExperiences.Add(workExperience);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateWorkExperienceAsync(WorkExperience workExperience)
    {
        _unitOfWork.WorkExperiences.Update(workExperience);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteWorkExperienceAsync(int id)
    {
        WorkExperience? workExperience =
            await _unitOfWork.WorkExperiences.GetByIdAsync(id);
        if (workExperience == null)
        {
            return;
        }

        // Remove links to ResumeWorkExperience
        IEnumerable<ResumeWorkExperience> links = await _unitOfWork
            .ResumeWorkExperiences.GetManyByWorkExperienceIdAsync(id)
            .ToListAsync();
        _unitOfWork.ResumeWorkExperiences.PurgeRange(links);

        // and set WorkExperienceId to null for Projects
        IEnumerable<Project> projects = await _unitOfWork
            .Projects.GetManyByWorkExperienceIdAsync(id)
            .ToListAsync();
        foreach (Project project in projects)
        {
            project.WorkExperienceId = null;
            _unitOfWork.Projects.Update(project);
            // TODO: Consider using the Remove (aka Delete) method via ProjectService.
            _unitOfWork.Projects.Remove(project);
        }

        _unitOfWork.WorkExperiences.Remove(workExperience);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteRangeWorkExperiencesAsync(IEnumerable<int> ids)
    {
        if (!ids.Any())
        {
            return;
        }

        List<WorkExperience> workExperiences = await _unitOfWork
            .WorkExperiences.GetManyByIdsAsync(ids)
            .ToListAsync();

        if (workExperiences.Count == 0)
        {
            return;
        }

        // Remove links to ResumeWorkExperience
        List<ResumeWorkExperience> links = await _unitOfWork
            .ResumeWorkExperiences.GetManyByWorkExperienceIdsAsync(ids)
            .ToListAsync();
        _unitOfWork.ResumeWorkExperiences.PurgeRange(links);

        // and set WorkExperienceId to null for Projects
        List<Project> projects = await _unitOfWork
            .Projects.GetManyByWorkExperienceIdsAsync(ids)
            .ToListAsync();
        foreach (Project project in projects)
        {
            project.WorkExperienceId = null;
            _unitOfWork.Projects.Update(project);
            // TODO: Consider using the Remove (aka Delete) method via ProjectService.
            _unitOfWork.Projects.Remove(project);
        }

        _unitOfWork.WorkExperiences.RemoveRange(workExperiences);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PurgeWorkExperienceAsync(int id)
    {
        WorkExperience? workExperience =
            await _unitOfWork.WorkExperiences.GetByIdIncludingDeletedAsync(id);
        if (workExperience is null)
        {
            return;
        }

        if (workExperience.DeletedAt is null)
        {
            throw new InvalidOperationException(
                "The work experience must be soft-deleted before it can be permanently hard-deleted."
            );
        }

        _unitOfWork.WorkExperiences.Purge(workExperience);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PurgeRangeWorkExperiencesAsync(IEnumerable<int> ids)
    {
        if (!ids.Any())
        {
            return;
        }

        List<WorkExperience> workExperiences = await _unitOfWork
            .WorkExperiences.GetManyByIdsIncludingDeletedAsync(ids)
            .ToListAsync();

        if (workExperiences.Any(entity => entity.DeletedAt is null))
        {
            throw new InvalidOperationException(
                "All work experiences must be soft-deleted before they can be permanently hard-deleted."
            );
        }

        _unitOfWork.WorkExperiences.PurgeRange(workExperiences);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task PurgeDeletedWorkExperiencesAsync()
    {
        List<WorkExperience> workExperiences = await _unitOfWork
            .WorkExperiences.GetManyDeletedAsync()
            .ToListAsync();

        if (workExperiences.Count == 0)
        {
            return;
        }

        _unitOfWork.WorkExperiences.PurgeRange(workExperiences);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RestoreWorkExperienceAsync(int id)
    {
        WorkExperience? workExperience =
            await _unitOfWork.WorkExperiences.GetByIdIncludingDeletedAsync(id);
        if (workExperience is null)
        {
            return;
        }

        if (workExperience.DeletedAt is null)
        {
            return;
        }

        _unitOfWork.WorkExperiences.Restore(workExperience);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RestoreRangeWorkExperiencesAsync(IEnumerable<int> ids)
    {
        if (!ids.Any())
        {
            return;
        }

        List<WorkExperience> workExperiences = await _unitOfWork
            .WorkExperiences.GetManyByIdsIncludingDeletedAsync(ids)
            .ToListAsync();

        List<WorkExperience> toRestore =
        [
            .. workExperiences.Where(entity => entity.DeletedAt is not null),
        ];

        if (toRestore.Count == 0)
        {
            return;
        }

        _unitOfWork.WorkExperiences.RestoreRange(toRestore);
        await _unitOfWork.SaveChangesAsync();
    }

    // internal static so it can be unit-tested without a database.
    internal static WorkExperienceMetrics BuildMetrics(
        IReadOnlyList<WorkExperiencePeriod> periods,
        DateOnly today
    )
    {
        int companyCount = periods
            .Select(period => period.CompanyName.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        return new WorkExperienceMetrics(
            PositionCount: periods.Count,
            CompanyCount: companyCount,
            TotalMonths: CountMergedMonths(periods, today)
        );
    }

    private static int CountMergedMonths(
        IReadOnlyList<WorkExperiencePeriod> periods,
        DateOnly today
    )
    {
        // Each job becomes a range of month indexes. Open-ended jobs run until
        // today; planned end dates are capped at today. Ranges whose start month
        // is after their end month are skipped because the CHECK constraints do
        // not prevent them.
        List<(int Start, int End)> ranges =
        [
            .. periods
                .Select(period =>
                    (
                        Start: MonthSpan.ToMonthIndex(period.StartDate),
                        End: MonthSpan.ToMonthIndex(
                            period.EndDate is { } end && end < today
                                ? end
                                : today
                        )
                    )
                )
                .Where(range => range.Start <= range.End)
                .OrderBy(range => range.Start),
        ];

        if (ranges.Count == 0)
        {
            return 0;
        }

        int totalMonths = 0;
        int currentStart = ranges[0].Start;
        int currentEnd = ranges[0].End;

        foreach ((int start, int end) in ranges.Skip(1))
        {
            // Overlapping or adjacent months are merged, so a month covered by
            // several jobs is counted once.
            if (start <= currentEnd + 1)
            {
                currentEnd = Math.Max(currentEnd, end);
                continue;
            }

            totalMonths += currentEnd - currentStart + 1;
            currentStart = start;
            currentEnd = end;
        }

        return totalMonths + currentEnd - currentStart + 1;
    }
}
