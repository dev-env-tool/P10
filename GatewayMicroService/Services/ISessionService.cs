

namespace GatewayMicroService.Services
{
    public interface ISessionService
    {
        public void CreateSessionGateway();
        public void MakeSessionGatewayExpire(string sessionId);
        public void DeleteSessionGateway(string sessionId);
    }
}
