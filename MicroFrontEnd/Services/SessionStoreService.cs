using Microsoft.Extensions.Caching.Memory;
using SharedLibrary;
using System.Net;


namespace MicroFrontEnd.Services
{
    public class SessionStoreService : ISessionStoreService
    {
        private readonly IMemoryCache _imemoryCache;

        public SessionStoreService(IMemoryCache memoryCache)
        {
            _imemoryCache = memoryCache;
        }

        public void CreateSessionGateway(Guid id, CookieContainer cookieContainer)
        {
            SessionGateway sessionGateway = new SessionGateway
                (
                    id,
                    cookieContainer,
                    DateTimeOffset.UtcNow.AddMinutes(15)
                );
        }

        public void FindSessionGatewayById(string sessionId)
        {


        }
        public void DeleteSessionGatewayById(string sessionId)
        {


        }
    }
}
