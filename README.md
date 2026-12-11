# Business Esbjerg Holiday Planner

## Project overview

The Business Esbjerg Holiday Planner is an application for managing holiday balances and requests. Employees can view balances, plan holidays, and submit requests. Accountants can review and decide on requests. The system owner can manage users and rules.

## Deployed System

### System Links

|Component|Local development|Deployed System|
|-|-|-|
|Client|http://localhost:3000/login|https://businessesbjergexam.fly.dev|
|API|http://localhost:5265/swagger|https://businessesbjergexam.fly.dev/swagger|
|PostgreSQL|Local Docker Compose database|Render PostgreSQL|

The app may sleep when unused to save resources. The first visit can take up to 2 minutes to load. If it fails, reload the page.

## Running locally

Requirements: Docker, .NET 10 SDK, Bun and Node.js (for Playwright).

1. Start the database: `docker compose up -d` (PostgreSQL on port 5433, initialised with `db/init.sql`)
2. Start the API: `dotnet run --project server/API` → http://localhost:5265/swagger
3. Start the client: `cd client`, `bun install`, `bun dev` → http://localhost:3000
4. Run the server tests: `dotnet test` (requires Docker for Testcontainers)
5. Run the E2E tests: `cd e2e`, `npm ci`, `npx playwright install`, `npx playwright test` (only the database needs to be running; Playwright starts the API and client)

In development, the admin account comes from `Seed:AdminEmail` and `Seed:AdminPassword` in `server/API/appsettings.Development.json`. These values are only used locally.

## System requirements

The project follows the rules and clarifications from Business Esbjerg:

It tracks holiday time, not salary or other monetary amounts.

Holiday entitlement is fundamentally a right to days off. The ledger stores both days and hours; hours represent the value of the days off and are shown to two decimal places.

Week 1–5 and week 6 balances are tracked separately.

The system supports full-time and part-time employees. Hourly-paid employees are outside this system’s scope.

Every person has an employee account. Accountant and system-owner responsibilities may also belong to people who have employee accounts.

An employee’s weekly work schedule determines how many holiday hours a day off uses. Schedules must retain their effective periods and history; employees cannot edit their own schedules.

Employees can see their own balances and requests, and the planned holidays of colleagues.

Employees can request cancellation of approved holiday that has not yet been used.

Holiday debt is allowed up to one week, and the balance must not be negative on 31 August.

Changes to global rules must not alter past or current calculations that used earlier rules.

Holiday transfers are limited to one week and require written agreement and accountant approval.

Notifications to external systems, such as email, are out of scope.

Third-party authentication may be considered later; it is not required for this exam project.

## Roles and authorization

|Role|Permissions|
|-|-|
|Employee|View balances and requests, submit holiday requests, and request cancellation where permitted|
|Accountant|Employee access plus approval or rejection of holiday requests|
|Admin / Owner|User management and global rule management, in addition to the permissions defined by the application|

Authorization is enforced by the API on every protected endpoint, not only in the client:

Endpoints require a signed-in user. Data endpoints that take an employee id check that the id is the caller's own, unless the caller is an accountant or admin.

Approvals, transfer approvals and the employee overview require accounting rights (Accountant or Admin).

User management, parameters, days off and schedule changes require admin rights.

Nobody can approve or reject their own request, and a holiday that has already started cannot be cancelled.

Passwords are hashed with Argon2id. Login sets a JWT in an HTTP-only cookie. Production secrets (JWT key, database connection string) are supplied as environment variables on the host and are not stored in git.

## Technology and architecture

**Client:** React, React Router, TypeScript, Bun, Tailwind CSS

**API:** .NET 10 Web API, C#

**Database:** PostgreSQL (cloud with Render)

**Data access:** LinqToDB

**API documentation:** NSwag/OpenAPI

**Generated client:** swagger-typescript-api

**Authentication:** JWT in an HTTP-only cookie

**Password hashing:** Argon2id

**Unit and integration tests:** xUnit

**End-to-end tests:** Playwright

**Local database:** Docker Compose

**Hosting:** Fly.io

## Testing Strategy

We mainly followed a test-last approach: we implemented features and then added tests to verify them. The tests are structured with AAA (Arrange, Act, Assert).

We test the project at three levels to check individual rules, interactions with the database and API, and complete user workflows in the browser.

Unit tests (xUnit): Test individual calculations and rules, including holiday balances, request validation, schedule changes, approvals, and transfers.

Integration tests: Exercise API endpoints, authentication, and authorization against PostgreSQL using Testcontainers.

End-to-end tests: Use Playwright to check browser workflows such as logging in, submitting a holiday request, and approving or cancelling it.

## Current state

Login and logout with three roles, and role-based pages in the client

Dashboard with balances for both accounts, request holiday with the hour cost per day, and my requests including cancellation requests for approved holiday

Accounting: pending approvals (approve, reject, cancel) with an audit trail, transfer approvals, and the employee overview

Admin: user management, global parameters with effective dates, days off, and work schedules with history

Team calendar of colleagues' planned holidays

The system is deployed to Fly.io

## GitHub Actions

GitHub Actions runs the server tests, builds the client, and runs the Playwright end-to-end tests on pushes and pull requests targeting master. The ci.yml workflow deploys to Fly.io after these checks pass.

## GitHub workflow and project board

We planned the work as GitHub issues on a GitHub Project with a Kanban board. The board has five columns: Backlog, Ready, In progress, In review and Done. Each issue title starts with its area; BE, FE, OPS or DOC. We worked the same way on every issue:

Pick an issue and move it to Ready or In progress.

Create a branch from master named after the feature, for example feature/request-approvals.

Open a pull request that links the issue, and move the card to In review. A teammate reviews the pull request.

GitHub Actions runs the server tests, builds the client and runs the end-to-end tests on the pull request. We merge into master when the checks pass and the review is approved.

The issue moves to Done.


Project board halfway (28-11-26): 36 issues were done, 1 was in review and 3 were in progress. The remaining issues were in the backlog.

![img.png](img.png)

Project board at the end (16-12-26):

![img_3.png](img_3.png)

## Sustainability

### Lighthouse

We used Lighthouse to review the deployed client before and after making improvements. We used its results to identify areas to improve, including accessibility, best practices, and SEO. Lighthouse scores are estimates and can vary between runs. The screenshots below show the results from our runs.


|Category|Before|After|
|-|-|-|
|Performance|96|100|
|Accessibility|93|100|
|Best practices|96|100|
|SEO|91|100|

Before:

![img_1.png](img_1.png)

After:

![img_2.png](img_2.png)

The Lighthouse scores are estimates and can vary between runs. We fixed the accessibility, best practices and SEO issues that Lighthouse reported.

### Carbon release

We used a website carbon calculator to estimate the carbon impact of the deployed client. The screenshots below show the calculator results. These figures are estimates based on the calculator’s methodology and assumptions, rather than direct measurements of the system’s emissions.

![img_4.png](img_4.png)

![img_5.png](img_5.png)

## Further work

With more time, we would extend the system by:

Recording written agreements for holiday transfers. The current transfer workflow explains that an agreement is required, but does not collect or store the agreement. We would add a way to attach or record it so the approver can verify it and it remains part of the transfer record.

Allowing employees to edit pending requests. Currently, an employee who needs to change a pending request must withdraw it and submit another one. An edit flow could revalidate the dates and balance, then record the change in the audit trail.

## AI disclosure

We used Claude during development. It helped draft parts of the application, and gave feedback on code, bugs, and errors. They also helped us brainstorm the backlog, plan sprints, and divide work between team members. Claude suggested improvements to the frontend styling, which we reviewed and adapted to the project’s design.

AI assistance was also used for parts of the Docker setup and deployment. We designed the database structure and configuration ourselves, and created the project screenshots ourselves. Claude helped with the first draft of this README, which we reviewed and edited.

We reviewed and tested AI-assisted changes before using them, and we take responsibility for the final project