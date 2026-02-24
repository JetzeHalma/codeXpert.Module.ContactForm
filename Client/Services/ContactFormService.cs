using Oqtane.Modules;
using Oqtane.Services;
using Oqtane.Shared;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;

namespace codeXpert.Module.ContactForm.Services
{
    public class ContactFormService : ServiceBase, IContactFormService, IService
    {
        private readonly SiteState _siteState;
        public ContactFormService(HttpClient http, SiteState siteState) : base(http, siteState) 
        {
            _siteState = siteState;
        }

        private string ApiUrl => CreateApiUrl("ContactForm", _siteState.Alias);

        public async Task AddContactFormAsync(Models.ContactForm ContactForm)
        {
            await PostJsonAsync(ApiUrl, ContactForm);
        }
    }
}

