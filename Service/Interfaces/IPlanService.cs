using MVC_02.ViewModel.plan;

namespace MVC_02.Service.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> updatePlanAsync(int id, EditPlanViewModel Plan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
