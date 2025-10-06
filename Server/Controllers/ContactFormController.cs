using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Oqtane.Controllers;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Repository;
using Oqtane.Shared;
using System.Net;
using System.Text;

namespace codeXpert.Module.ContactForm.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class ContactFormController : ModuleControllerBase
    {
        private readonly INotificationRepository _notifications;
        private readonly IVisitorRepository _visitors;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ContactFormController(INotificationRepository notifications, IVisitorRepository visitors, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _notifications = notifications;
            _visitors = visitors;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        // POST api/<controller>
        [HttpPost]
        public void Post([FromBody] Models.ContactForm ContactForm)
        {
            if (ModelState.IsValid)
            {
                var site = _alias.SiteId; //
                var request = _accessor.HttpContext.Request;
                var mySite = $"{request.Scheme}://{request.Host}{request.PathBase}";

                var body = new StringBuilder();
                body.AppendLine($"<p>You have received a new contact form submission:</p>");
                body.AppendLine($"<p><b>Name:</b> {WebUtility.HtmlEncode(ContactForm.Name)}</p>");
                body.AppendLine($"<p><b>Email:</b> {WebUtility.HtmlEncode(ContactForm.Email)}</p>");
                body.AppendLine($"<p><b>Message:</b></p>");
                body.AppendLine($"<p>{WebUtility.HtmlEncode(ContactForm.Message)}</p>");
                body.AppendLine($"<hr />");
                body.AppendLine($"<p><b>Submitted On:</b> {ContactForm.CreatedOn}</p>");
                body.AppendLine($"<p><b>IP Address:</b> https://ip-address-lookup-v4.com/ip/{ContactForm.IP_Address}</p>");
                body.AppendLine($"<p><b>Site:</b> " + mySite.ToString() + "</p>");

                var visitor = _visitors.GetVisitor(ContactForm.VisitorId);
                if (visitor != null)
                {
                    body.AppendLine($"<hr />");
                    body.AppendLine($"<p><b>Visitor Details:</b></p>");
                    body.AppendLine($"<p><b>Visitor Id:</b> {ContactForm.VisitorId}</p>");
                    body.AppendLine($"<p><b>Last Visit:</b> {visitor.VisitedOn}</p>");
                    body.AppendLine($"<p><b>First Visit:</b> {visitor.CreatedOn}</p>");
                    body.AppendLine($"<p><b>Total Visits:</b> {visitor.Visits}</p>");
                }

                var notification = new Notification(ContactForm.SiteId, "", ContactForm.Recipient, ContactForm.Title, body.ToString(), ContactForm.CreatedOn);
                _notifications.AddNotification(notification);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "Notification Added {Notification}", notification);

                if (!string.IsNullOrEmpty(ContactForm.Response))
                {
                    notification = new Notification(ContactForm.SiteId, ContactForm.Name, ContactForm.Email, ContactForm.Title, ContactForm.Response);
                    _notifications.AddNotification(notification);
                    _logger.Log(LogLevel.Information, this, LogFunction.Create, "Notification Added {Notification}", notification);
                }
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized ContactForm Post Attempt {ContactForm}", ContactForm);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                ContactForm = null;
            }
        }

    }
}
