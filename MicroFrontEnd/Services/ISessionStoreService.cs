using SharedLibrary;
using System.Net;

namespace MicroFrontEnd.Services
{
    public interface ISessionStoreService
    {
        public void CreateSessionGateway(Guid id, CookieContainer cookieContainer);
        public SessionGateway FindSessionGatewayById(Guid sessionId);
        public void DeleteSessionGatewayById(string sessionId);
    }
}
