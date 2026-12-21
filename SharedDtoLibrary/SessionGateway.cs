using System.Net;

namespace SharedLibrary
{
   public class SessionGateway
   {
        public Guid Id { get; set; }
        public CookieContainer CookieContainer = new();
        public DateTimeOffset ExpirationSessionDateTime { get; set; }
   
       public SessionGateway(Guid id, CookieContainer cookieContainer, DateTimeOffset expirationSessionDateTime)
       {
            Id = id;
            CookieContainer = cookieContainer;
            ExpirationSessionDateTime = expirationSessionDateTime;
       }
   }
}
