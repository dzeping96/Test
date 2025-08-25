using System; 
using System.Security.Claims;
using System.Threading.Tasks; 
using Microsoft.Owin.Security.OAuth; 
using AsteriskSnorrefood.Service;

namespace AsteriskSnorreFood.NavisionAPI.Providers
{

    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
        }

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });
            AuthenticationBiz ObjBiz = new AuthenticationBiz(context.UserName, context.Password); 
            try
            {
                ObjBiz.GetAllCompanies();
            }
            catch (Exception ex) {
                context.SetError("invalid_grant", ex.Message);
                return; 
            }  
            var identity = new ClaimsIdentity(context.Options.AuthenticationType); 
            identity.AddClaim(new Claim("username", context.UserName));
            identity.AddClaim(new Claim("password", context.Password));
            identity.AddClaim(new Claim(ClaimTypes.Role, "user"));
            context.Validated(identity); 
        }
    }

  

}