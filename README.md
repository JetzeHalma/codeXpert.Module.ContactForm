# codeXpert ContactForm Module

This project is a Contact Form module for the Oqtane platform. The module enables users to submit contact forms, which are processed and stored with notification and visitor tracking.

## Features

- Contact Form
- Server-side API for form submission (`ContactFormController`)
- Oqtane internal notification system for new submissions
- Visitor tracking and details
- Integration with Oqtane framework repositories

## Project Structure

- `Server\Controllers\ContactFormController.cs`: Handles POST requests for contact form submissions, creates notifications, and logs activity.
- `Client\Modules\codeXpert.Module.ContactForm\Index.razor`: Blazor component for the contact form UI.
- `Client\Modules\codeXpert.Module.ContactForm\Settings.razor`: Module settings UI.
- `Client\Resources\codeXpert.Module.ContactForm\`: Resource files for localization.

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio 2022 or later
- Oqtane framework dependencies

### Installation

1. **Clone the repository**  
2. **Restore dependencies** 
Open the solution in Visual Studio 2022 and restore NuGet packages.
3. **Build and run**  
Build the solution and run the project. The contact form will be available as Oqtane module.

## Usage

- The Contact Form module can be added to your Oqtane site.
- Submissions are sent to the server via the `ContactFormController`.
- Notifications are generated and can be managed via the Oqtane framework.

## Technologies

- Blazor
- ASP.NET Core (.NET 9)
- Oqtane Framework
- C# 13.0

- ## Contributing

Contributions are welcome! Please submit issues and pull requests via GitHub.

## License

This project is licensed under the MIT License.
