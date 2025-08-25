using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin;
using Owin;
using Microsoft.Owin.Security.OAuth;
using System.Web.Http;
using AsteriskSnorreFood.NavisionAPI.Providers;
using System.Net.Http;
using System.Threading.Tasks;

[assembly: OwinStartup(typeof(AsteriskSnorreFood.NavisionAPI.Startup))]

namespace AsteriskSnorreFood.NavisionAPI
{
    //public partial class Startup
    //{
    //    public void Configuration(IAppBuilder app)
    //    {
    //        ConfigureAuth(app);
    //    }
    //}
    public class Startup
    {
        public static OAuthAuthorizationServerOptions OAuthOptions { get; private set; }

        public void Configuration(IAppBuilder app)
        {
            var config = new HttpConfiguration();
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(  name: "ItemReceiveApi",  routeTemplate: "api/{controller}/{doctype}/{docno}");
            config.Routes.MapHttpRoute(name: "ItemReceiveApi2", routeTemplate: "api/{controller}/{action}/{doctype}/{pono}");
            config.Routes.MapHttpRoute(name: "ItemReceiveApi3", routeTemplate: "api/{controller}/{action}/{doctype}/{pono}/{itemno}/{product_pallet}/{nav_pallet}");
            config.Routes.MapHttpRoute(name: "ItemReceiveApi4", routeTemplate: "api/{controller}/{action}/{pallet_no}/{carton_no}/{item_no}"); 
            config.Routes.MapHttpRoute("ItemReceiveApiWithAction", "api/{controller}/{action}/{po_no}/{item_no}");
            config.MessageHandlers.Add(new CloseConnectionHandler());

            OAuthOptions = new OAuthAuthorizationServerOptions
            {
                TokenEndpointPath = new PathString("/Token"),
                Provider = new ApplicationOAuthProvider(),
                AuthorizeEndpointPath = new PathString("/api/Account/ExternalLogin"),
                AccessTokenExpireTimeSpan = TimeSpan.FromDays(14),
                // Note: Remove the following line before you deploy to production:
                AllowInsecureHttp = true
            };

            // Enable the application to use bearer tokens to authenticate users
            app.UseOAuthBearerTokens(OAuthOptions); 
            app.UseWebApi(config);
        }
    }

    public class CloseConnectionHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
        {
            return base.SendAsync(request, cancellationToken).ContinueWith(t =>
            {
                var response = t.Result;
                response.Headers.ConnectionClose = true;
                return response;
            });
        }
    }

}
