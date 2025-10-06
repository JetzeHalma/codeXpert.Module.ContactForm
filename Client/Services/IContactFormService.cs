using System.Threading.Tasks;

namespace codeXpert.Module.ContactForm.Services
{
    public interface IContactFormService
    {
        Task AddContactFormAsync(Models.ContactForm ContactForm);
    }
}

