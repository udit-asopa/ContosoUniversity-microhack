# Project Constitution for Contoso University

This document outlines the governing principles and development guidelines for the Contoso University project.

## 1. Core Principles

- **Modernization:** The primary goal is to modernize the application using modern technologies and practices.
- **Maintainability:** Code should be written in a way that is easy to understand, maintain, and extend.
- **Security:** Security is a primary concern. All code should be written with security best practices in mind.
- **Testing:** All new features should be accompanied by automated tests.

## 2. Development Guidelines

- **Framework:** The application is built on ASP.NET Core with .NET 6.0. All new backend code should adhere to this framework.
- **Database:** The project uses Entity Framework Core with a SQL Server database. Migrations are used to manage the database schema.
- **UI:** The project is moving towards a modernized UI using React. New UI development should be done in React.
- **Containerization:** The application should be containerized using Docker for portability and ease of deployment.
- **CI/CD:** A CI/CD pipeline is used for automated builds, testing, and deployments. All changes must pass the CI/CD pipeline before being merged.
- **Branching:** The `main` branch is protected. All changes should be introduced through pull requests from feature branches.
- **Code Style:** Code should be formatted according to the default .NET coding standards.
- **Specifications:** The `spec-kit` is used for spec-driven development. New features should be specified using `spec-kit` before implementation.

## 3. Environments

- **Development:** Local development is done using Docker to run a local SQL Server instance.
- **Pre-Production:** A `PRE-PROD` environment is used for staging and testing before deploying to production.
- **Production:** The `PROD` environment is the live application. Deployments to production are done by swapping the `staging` slot.