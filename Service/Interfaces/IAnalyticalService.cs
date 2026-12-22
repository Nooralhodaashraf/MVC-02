using MVC_02.ViewModel.Analytical;

namespace MVC_02.Service.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
