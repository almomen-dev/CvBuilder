# CV Builder

An ASP.NET Core MVC application organized as a small layered solution.

## Solution layout

| Project | Responsibility |
| --- | --- |
| `CvBuilder.Domain` | Core entities, enums, and repository contracts |
| `CvBuilder.Application` | Use cases, service contracts, and DTOs |
| `CvBuilder.Infrastructure` | MySQL, EF Core, Identity, repositories, and PDF generation |
| `CvBuilder.Web` | MVC controllers, views, static assets, and application startup |

The dependency direction is `Web → Application → Domain`; `Web` also uses
`Infrastructure`, which implements the application and domain contracts.

## Run locally

Requirements: .NET 8 SDK and a local MySQL server. This workspace has XAMPP installed.

1. Open XAMPP Control Panel and click **Start** beside MySQL. Confirm it is
   running on port `3306`.
2. Open `CvBuilder.sln` in Visual Studio. Restore NuGet packages if prompted.
3. Run the `CvBuilder.Web` project with the `http` launch profile (press **F5**).
   The browser opens at <http://localhost:5126>.

On first start, the app creates the `cvbuilder` database schema and seeds its
demo accounts. Development uses XAMPP's default local `root` account with no
password; this connection string is in `CvBuilder.Web/appsettings.Development.json`
and must not be used outside a local development machine. A Docker setup is also
available in `docker-compose.yml`; its `cvbuilder` account matches
`CvBuilder.Web/appsettings.json`.
