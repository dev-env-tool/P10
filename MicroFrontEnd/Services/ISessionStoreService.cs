using SharedLibrary;
using System.Net;

namespace MicroFrontEnd.Services
{
    public interface ISessionStoreService
    {
        public void CreateSessionGateway(Guid id, CookieContainer cookieContainer);
        public void FindSessionGatewayById(string sessionId);
        public void DeleteSessionGatewayById(string sessionId);
    }
}
