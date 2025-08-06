# Black Hat Wing (BHW)

Black Hat Wing is a comprehensive security awareness training platform built with Blazor WebAssembly and ASP.NET Core. It enables organizations to educate their employees about security threats through phishing simulations, quizzes, and video-based training modules.

## About The Project

This platform is designed to help organizations improve their security posture by providing a hands-on learning experience for their employees. It allows administrators to create and manage campaigns, track employee progress, and identify areas of high risk.

### Key Features

*   **Phishing Simulations:** Create and manage phishing campaigns with customizable email templates and landing pages. Track metrics like email opens, link clicks, and reported phishing attempts.
*   **Quiz Management:** Build custom quizzes with various question types to test employees' security knowledge.
*   **Video-based Training:** Upload and manage training videos, assign them to employees, and track their completion status.
*   **User and Role Management:** A flexible user management system with support for roles, departments, and groups.
*   **Campaign Management:** Schedule and manage training and phishing campaigns.
*   **Real-time Notifications:** Keep users informed with real-time notifications.
*   **Dashboard and Reporting:** A comprehensive dashboard provides insights into the organization's security posture, with detailed reports on campaign performance and employee progress.

### Built With

This project is built with a modern tech stack, including:

*   **[.NET 7](https://dotnet.microsoft.com/en/download/dotnet/7.0)**: The core framework for building the application.
*   **[ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)**: For building the web API and backend services.
*   **[Blazor WebAssembly](https://docs.microsoft.com/en-us/aspnet/core/blazor/)**: For building the interactive client-side web UI with C#.
*   **[Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)**: For data access and object-relational mapping.
*   **[Hangfire](https://www.hangfire.io/)**: For background job processing.
*   **[SignalR](https://docs.microsoft.com/en-us/aspnet/core/signalr/)**: For real-time web functionality.
*   **[AutoMapper](https://automapper.org/)**: For object-to-object mapping.
*   **[Swagger](https://swagger.io/)**: For API documentation and testing.
*   **[Postmark](https://postmarkapp.com/)**: For email delivery.
*   **[VimeoDotNet](https://github.com/Vimeo/VimeoDotNet)**: For interacting with the Vimeo API.
*   **[EPPlus](https://www.epplus.software/)**: For creating and reading Excel files.

## Getting Started

Follow these instructions to set up the project locally for development and testing.

### Prerequisites

*   [.NET 7.0 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)
*   [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or any other edition)
*   A code editor like [Visual Studio](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation

1.  **Clone the repository:**
    ```sh
    git clone <repository-url>
    ```

2.  **Create `appsettings.json`:**
    The project requires an `appsettings.json` file in the `BHW/Server` directory for configuration. This file is not included in the repository for security reasons. Create a new file named `appsettings.json` in `BHW/Server/` and add the following content:

    ```json
    {
      "ConnectionStrings": {
        "BHWAHServerLive": "Server=your_server_name;Database=BHW;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
      },
      "JWT": {
        "ValidAudience": "your_audience",
        "ValidIssuer": "your_issuer",
        "Secret": "your_super_secret_key_that_is_long_enough"
      },
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Microsoft.AspNetCore": "Warning"
        }
      },
      "AllowedHosts": "*"
    }
    ```

    **Note:**
    *   Replace `your_server_name` with your SQL Server instance name.
    *   Update `your_audience`, `your_issuer`, and `your_super_secret_key_that_is_long_enough` with your own values for JWT authentication.

3.  **Database Migrations:**
    The application uses Entity Framework Core for database management. To create the database and apply the migrations, open a terminal in the root of the repository and run the following commands:

    ```sh
    cd BHW.Data
    dotnet ef database update
    ```
    This will create a database named `BHW` (or the name you specified in the connection string) and set up the required tables.

4.  **Run the application:**
    You can run the application from Visual Studio by opening the `BHW.sln` file and pressing `F5`, or by using the following command from the root of the repository:

    ```sh
    dotnet run --project BHW/Server/BHW.Server.csproj
    ```

    The application will be available at `https://localhost:7061` (or the port specified in `BHW/Server/Properties/launchSettings.json`).

## Usage

Once the application is running, you can:
*   Register a new user (the first registered user will typically be an administrator).
*   Log in as an administrator to access the admin dashboard.
*   Create and manage users, groups, and departments.
*   Create phishing and training campaigns.
*   Monitor campaign progress and view reports.

## Project Structure

The solution is divided into several projects, each with a specific responsibility:

*   `BHW.Client`: The Blazor WebAssembly project that constitutes the user interface of the application.
*   `BHW.Server`: The ASP.NET Core backend that provides the API, serves the Blazor application, and handles business logic.
*   `BHW.Shared`: Contains shared code, mainly data models, that is used by both the client and the server.
*   `BHW.Common`: Contains DTOs (Data Transfer Objects), enums, and other common utility code.
*   `BHW.Data`: The data access layer, built with Entity Framework Core. It includes the `DbContext`, entities, repositories, and database migrations.
*   `BHW.QueryResource`: Contains resource files, such as API URLs and email templates.
