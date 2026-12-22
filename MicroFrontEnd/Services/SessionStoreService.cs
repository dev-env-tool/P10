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
                    DateTimeOffset.UtcNow.AddMinutes(1)
                );
            
            using (var entry = _imemoryCache.CreateEntry(id))
            {
                entry.Value = sessionGateway;
                entry.AbsoluteExpiration =
                    sessionGateway.ExpirationSessionDateTime;
            }
            bool test = _imemoryCache.TryGetValue(sessionGateway.Id, out SessionGateway sessionGateway2);
            Guid guid = sessionGateway2.Id;
        }

        public SessionGateway FindSessionGatewayById(Guid sessionId)
        {
            bool test = _imemoryCache.TryGetValue(sessionId, out SessionGateway sessionGateway);
            return sessionGateway;
        }
        public void DeleteSessionGatewayById(string sessionId)
        {


        }
    }
}
