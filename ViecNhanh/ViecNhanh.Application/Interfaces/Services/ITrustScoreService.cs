using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface ITrustScoreService
    {
        Task<double> CalculateTrustScoreAsync(ulong userId);
        Task UpdateTrustScoreAsync(ulong userId);
        Task<string> GetTrustLevelAsync(double score);
        Task RecalculateAllScoresAsync();
    }
}
