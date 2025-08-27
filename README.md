# CvManager

This project is a CV generator that uses .NET 9. It allows you to create and manage CVs using different templating engines.

## Features

*   Generate CVs from a JSON data source.
*   Supports multiple templating engines:
    *   Scriban
    *   RazorLight
*   Clean Architecture design for maintainability and scalability.
*   Uses MediatR for implementing the CQRS pattern.

## Technology Stack

*   .NET 9
*   Scriban
*   RazorLight
*   MediatR
*   ErrorOr

## Project Structure

The project is structured following the principles of Clean Architecture:

*   **CvManager.Domain:** Contains the core business logic and models of the application.
*   **CvManager.Application:** Implements the application logic, including commands, queries, and services.
*   **CvManager.Infrastructure:** Provides implementations for external concerns like data access and templating engines.
*   **CvManager.App:** The entry point of the application (presumably a console application).

## Getting Started

1.  Clone the repository.
2.  Create a `cv.json` file in `src/CvManager.Infrastructure/DataSource/` with your CV data. You can use the following structure as a starting point:

```json
{
  "person": {
    "name": "Your Name",
    "title": "Your Title",
    "contact": {
      "email": "your.email@example.com",
      "phone": "+1234567890",
      "website": "https://example.com"
    }
  },
  "experiences": [],
  "educations": [],
  "skills": [],
  "projects": [],
  "awards": [],
  "publications": [],
  "certifications": [],
  "languages": [],
  "links": []
}
```

3.  Build the solution using your favorite IDE or the `dotnet build` command.
4.  Run the `CvManager.App` project.

## Usage

The application will generate the CVs based on the data in `cv.json` and the templates located in the `src/CvManager.Infrastructure/Services/` directory. You can customize the templates to change the appearance of your CVs.
