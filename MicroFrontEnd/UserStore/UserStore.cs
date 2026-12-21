using Azure;
using MicroFrontEnd.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SharedLibrary;
using System.Net;

namespace MicroFrontEnd.UserStore
{
    public class NewUserStore :

        IUserStore<ApplicationUser>,
        IUserSecurityStampStore<ApplicationUser>
        

    {
        private readonly HttpClient _httpClient;
        public NewUserStore(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            
        }

        public async Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            string internalLink = "gateway/login/loginresponsedto/";
            string link = string.Concat(internalLink, userId);
            var result = await _httpClient.GetAsync(link);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            else
            { 
                result.EnsureSuccessStatusCode();

                var loginResponseDto = await result.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (!loginResponseDto.Id.IsNullOrEmpty() &&
                        !loginResponseDto.Email.IsNullOrEmpty() &&
                            !loginResponseDto.UserName.IsNullOrEmpty() &&
                                !loginResponseDto.SecurityStamp.IsNullOrEmpty())
                {
                    ApplicationUser applicationUser = new();
                    applicationUser.Id = loginResponseDto.Id;
                    applicationUser.Email = loginResponseDto.Email;
                    applicationUser.UserName = loginResponseDto.UserName;
                    applicationUser.SecurityStamp = loginResponseDto.SecurityStamp;

                    return applicationUser;
                }
                return null;
            }
        }

        public Task<ApplicationUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {

            throw new NotImplementedException();
        }

        public Task<string?> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<string?> GetSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.SecurityStamp);
        }

        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Id);
        }

        public Task<string?> GetUserNameAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.UserName);
        }

        public Task SetNormalizedUserNameAsync(ApplicationUser user, string? normalizedName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetSecurityStampAsync(ApplicationUser user, string stamp, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetUserNameAsync(ApplicationUser user, string? userName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }

}
