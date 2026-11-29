using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ClinicaVitali.Auth
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IConfiguration _configuration;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            _configuration = configuration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            try
            {
                if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var authHeader) ||
                    !authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(authHeader.Parameter))
                {
                    return Task.FromResult(AuthenticateResult.Fail("Encabezado de autorización inválido."));
                }

                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                if (credentials.Length != 2)
                {
                    return Task.FromResult(AuthenticateResult.Fail("Formato de credenciales inválido."));
                }

                var usuarioIngresado = credentials[0];
                var contrasenaIngresada = credentials[1];

                var usuarioValido = _configuration["BasicAuth:Usuario"];
                var contrasenaValida = _configuration["BasicAuth:Contrasena"];

                if (usuarioIngresado != usuarioValido || contrasenaIngresada != contrasenaValida)
                {
                    return Task.FromResult(AuthenticateResult.Fail("Usuario o contraseña incorrectos."));
                }

                var claims = new[] { new Claim(ClaimTypes.Name, usuarioIngresado) };
                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return Task.FromResult(AuthenticateResult.Success(ticket));
            }
            catch
            {
                return Task.FromResult(AuthenticateResult.Fail("No se pudieron procesar las credenciales."));
            }
        }

        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.Headers.WWWAuthenticate = "Basic realm=\"ClinicaVitaliAPI\"";
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            await Response.WriteAsJsonAsync(new
            {
                mensaje = "No autorizado. Debe enviar usuario y contraseña válidos mediante Autenticación Básica."
            });
        }
    }
}