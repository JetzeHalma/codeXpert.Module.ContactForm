using Oqtane.Models;
using Oqtane.Modules;

namespace codeXpert.Module.ContactForm
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Contact Form",
            Description = "Contact Form with translation support",
            Version = "1.0.0",
            ServerManagerType = "codeXpert.Module.ContactForm.Manager.ContactFormManager, codeXpert.Module.ContactForm.Server.Oqtane",
            ReleaseVersions = "1.0.0",
            Dependencies = "codeXpert.Module.ContactForm.Shared.Oqtane",
            PackageName = "codeXpert.Module.ContactForm" 
        };
    }
}
