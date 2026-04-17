using System;
using System.Configuration;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using Microsoft.IdentityModel.Tokens;


namespace SunExpert.Api.Sunshine.Security
{
    internal class TokenValidationFilter : IAuthenticationFilter
    {
        public bool AllowMultiple { get; set; }

        public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {

            string token;
            TokenGenerator.TryRetrieveToken(context.Request, out token);

            try
            {
                var secretKey = ConfigurationManager.AppSettings["JWT_SECRET_KEY"];
                var audienceToken = ConfigurationManager.AppSettings["JWT_AUDIENCE_TOKEN"];
                var issuerToken = ConfigurationManager.AppSettings["JWT_ISSUER_TOKEN"];
                var securityKey = new SymmetricSecurityKey(System.Text.Encoding.Default.GetBytes(secretKey));

                SecurityToken securityToken;
                var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                TokenValidationParameters validationParameters = new TokenValidationParameters()
                {
                    ValidAudience = audienceToken,
                    ValidIssuer = issuerToken,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    LifetimeValidator = this.LifetimeValidator,
                    IssuerSigningKey = securityKey
                };

                // Extract and assign Current Principal and user
                var principal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);
                //Thread.CurrentPrincipal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);
                //Thread.CurrentPrincipal = principal;
                //HttpContext.Current.User = principal;


                context.Principal = Thread.CurrentPrincipal;


            }
            catch (SecurityTokenValidationException)
            {
                //statusCode = HttpStatusCode.Unauthorized;
            }
            catch (Exception)
            {
                //statusCode = HttpStatusCode.InternalServerError;
            }

            //if (TokenIsValid(token))
            //    {
            //        var principal = CreatePrincipal(token);
            //        // Use context.Principal instead of Thread.CurrentPrincipal
            //        // and HttpContext.Current.User whenever.
            //        context.Principal = principal;
            //    }
            return Task.CompletedTask;
        }

        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        // TODO: Implement remaining IAuthencitaionFilter members.

        public bool LifetimeValidator(DateTime? notBefore, DateTime? expires, SecurityToken securityToken, TokenValidationParameters validationParameters)
        {
            if (expires != null)
            {
                if (DateTime.UtcNow < expires) return true;
            }
            return false;
        }
    }
}