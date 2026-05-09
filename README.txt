The Global Logistics Management System (GLMS) is an ASP.NET Core MVC web application developed to manage logistics contracts, clients, and service requests in a secure and structured environment.

The system supports two main user roles:

Client 
Logistics Manager (Admin)

Clients can register, log in, view their contracts, upload signed agreements (PDF only), download agreements, and submit service requests.

The Logistics Manager manages registered clients, creates contracts, updates contract statuses, and monitors service requests.

The system also implements multiple software design patterns including Repository, State, Observer, Event, and Strategy patterns.

Features:

Client Features
Register and log in securely
View personal contracts
Track contract status
Upload signed agreements (PDF only)
Download uploaded agreements
Create and track service requests
Receive notifications when contract status changes

Logistics Manager Features
View all registered clients
Create contracts for clients
Change contract statuses
View and manage service requests
Receive notifications when clients upload signed agreements

Design Patterns Implemented

1. Repository Pattern
Used to separate data access logic from controllers and services.

2. State Pattern
Used to manage contract status transitions.

3. Observer Pattern
Used for automatic notifications when important actions occur.

4. Event Pattern
Used for handling contract expiry events separately from core business logic.

Workflow: 

Client Workflow: 
Register an account
Log in
View assigned contracts
Upload signed agreement (PDF)
Submit service request
Receive status notifications

Logistics Manager Workflow
Log in
View registered clients
Create contracts
Update contract status
Receive upload notifications
Review service requests

AI Assistance Reference:
ChatGPT (OpenAI, 2026) – helped with UnitTest & API currency implementation
Claude AI (Anthropic, 2026) – assisted with UI structure and MVC workflow


Author:
Ndivho Livhadi

