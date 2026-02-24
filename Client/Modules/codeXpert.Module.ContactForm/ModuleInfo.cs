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
            Version = "6.2.0",
            SettingsType = "codeXpert.Module.ContactForm.Settings, codeXpert.Module.ContactForm.Client.Oqtane",
            ReleaseVersions = "6.2.0",
            Dependencies = "codeXpert.Module.ContactForm.Shared.Oqtane",
            PackageName = "codeXpert.Module.ContactForm" 
        };
    }
}
