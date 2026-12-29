using CommunityToolkit.Mvvm.ComponentModel;
using Quaply.Data.Models;
using Quaply.Data.Querying.Base;
using Quaply.Data.Querying.WorkExperiences;
using Quaply.Service;
using Quaply.Service.Interfaces;
using Quaply.Ui.Interfaces;
using Quaply.Ui.Models;
using Quaply.Ui.Utilities;
using Quaply.Ui.ViewModels.Base;

namespace Quaply.Ui.ViewModels;

public partial class WorkExperienceIndexViewModel(
    INavigator navigator,
    IWorkExperienceService service,
    IDialogPresenter dialogPresenter
)
    : IndexViewModel<
        WorkExperience,
        WorkExperienceItem,
        WorkExperienceSortField
    >(
        navigator,
        dialogPresenter,
        defaultSortField: WorkExperienceSortField.UpdatedAt
    )
{
    // Prevents overlapping refreshes: a DbContext is not thread-safe.
    private readonly SemaphoreSlim _metricsLock = new(1, 1);

    // --- Widget: total working time ---

    [ObservableProperty]
    public partial string TotalDurationText { get; private set; } =
        string.Empty;

    // --- Widget: positions / companies ---

    [ObservableProperty]
    public partial string PositionCountText { get; private set; } =
        string.Empty;

    [ObservableProperty]
    public partial string CompanyCountText { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsMetricsLoading { get; private set; }

    protected override string EntityName => "work experience";

    protected override string EntityNamePlural => "work experiences";

    protected override Task<PagedResult<WorkExperience>> FetchPageAsync(
        ItemsQuery<WorkExperienceSortField> query
    )
    {
        return service.GetWorkExperiencesPagedAsync(query);
    }

    protected override Task<int> FetchTotalCountAsync()
    {
        return service.GetWorkExperienceCountAsync();
    }

    protected override WorkExperienceItem CreateItem(WorkExperience entity)
    {
        return new(entity);
    }

    protected override Task DeleteItemAsync(int id)
    {
        return service.DeleteWorkExperienceAsync(id);
    }

    protected override Task DeleteItemsAsync(IReadOnlyList<int> ids)
    {
        return service.DeleteRangeWorkExperiencesAsync(ids);
    }

    protected override Task OpenRecoveryAsync()
    {
        return Navigator.PushAsync<WorkExperienceRecoveryViewModel>();
    }

    protected override Task OpenAddEditorAsync()
    {
        return Navigator.PushAsync<
            WorkExperienceEditorViewModel,
            WorkExperienceEditorParameter
        >(WorkExperienceEditorParameter.ForAdd());
    }

    protected override Task OpenEditEditorAsync(WorkExperienceItem item)
    {
        return Navigator.PushAsync<
            WorkExperienceEditorViewModel,
            WorkExperienceEditorParameter
        >(WorkExperienceEditorParameter.ForEdit(item.Id));
    }

    protected override Task OpenDuplicateEditorAsync(WorkExperienceItem item)
    {
        return Navigator.PushAsync<
            WorkExperienceEditorViewModel,
            WorkExperienceEditorParameter
        >(WorkExperienceEditorParameter.ForDuplicate(item.Id));
    }

    // The warning adapts to what the user is actually about to lose:
    // the "unlinked from resumes" part only appears when it is true.
    protected override string BuildDeleteWarning(
        IReadOnlyList<WorkExperienceItem> items
    )
    {
        string subject =
            items.Count == 1
                ? $"'{items[0].CompanyName}'"
                : $"{items.Count} work experiences";

        string pronoun = items.Count == 1 ? "it" : "them";

        return $"This will move {subject} to the trash, "
            + $"along with all projects belonging to {pronoun}.\n\n"
            + $"Any other items linked to {pronoun} will be unlinked. "
            + "You can restore them from the trash later, "
            + "but those links will not be restored.";
    }

    protected override async Task LoadMetricsAsync()
    {
        await _metricsLock.WaitAsync();
        try
        {
            IsMetricsLoading = true;

            WorkExperienceMetrics summary =
                await service.GetWorkExperienceMetricsAsync();

            TotalDurationText = DateSpanFormatter.FormatMonths(
                summary.TotalMonths
            );
            PositionCountText = $"{summary.PositionCount} positions";
            CompanyCountText = $"at {summary.CompanyCount} companies";
        }
        finally
        {
            IsMetricsLoading = false;
            _metricsLock.Release();
        }
    }
}
