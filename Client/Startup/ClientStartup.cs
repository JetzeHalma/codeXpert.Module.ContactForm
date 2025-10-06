using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Oqtane.Services;
using codeXpert.Module.ContactForm.Services;

namespace codeXpert.Module.ContactForm.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            if (!services.Any(s => s.ServiceType == typeof(IContactFormService)))
            {
                services.AddScoped<IContactFormService, ContactFormService>();
            }
        }
    }
}
