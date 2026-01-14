using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Services
{
    public interface IGeocodingService
    {
        Task<(double Latitude, double Longitude)?> GeocodeAddressAsync(string address);
        Task<string?> ReverseGeocodeAsync(double latitude, double longitude);
    }
}
