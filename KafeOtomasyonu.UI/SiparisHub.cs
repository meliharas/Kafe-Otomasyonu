using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace KafeOtomasyonu.UI
{
    // Bu sınıf, sunucu ile tarayıcılar (Garson - Mutfak) arasındaki köprüdür.
    public class SiparisHub : Hub
    {
        // 1. Eğer istersen JavaScript tarafından bu metodu tetikleyebilirsin:
        public async Task YeniSiparisBildir()
        {
            await Clients.All.SendAsync("ReceiveNewOrder");
        }

        // 2. IHubContext<SiparisHub> üzerinden Controller'dan yayın yapacaksan 
        // buranın boş olması bile yeterlidir. Ama yukarıdaki metodun durması zarar vermez.
    }
}