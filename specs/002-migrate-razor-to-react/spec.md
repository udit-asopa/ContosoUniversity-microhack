# Specification: Migrate Contoso University UI to React SPA with REST API Backend

## Problem Statement

Contoso University currently uses a monolithic ASP.NET Core Razor Pages application with server-side rendering. This architecture limits scalability, makes code reuse across platforms difficult, and doesn't align with modern development practices. We need to modernize the UI layer to:

- Enable future mobile app development (iOS/Android) through a dedicated REST API
- Improve developer experience with React component-based architecture
- Separate frontend and backend concerns for independent scaling and deployment
- Create a modern, professional user interface with current design standards
- Maintain all existing CRUD functionality during the migration

## Solution Overview

Migrate the Contoso University UI from Razor Pages to a modern React Single-Page Application (SPA) while refactoring the backend to expose a REST API. The new frontend will be built with:

- **React 18+** with TypeScript for type safety
- **Tailwind CSS** for utility-first styling
- **shadcn/ui** for professional, accessible UI components
- **React Query (TanStack Query)** for efficient server state management
- **React Router v6** for client-side routing
- **React Hook Form** for robust form handling

The backend will expose RESTful API endpoints with:

- ASP.NET Core Web API controllers
- Data Transfer Objects (DTOs) for API contracts
- AutoMapper for model-to-DTO conversion
- Swagger/OpenAPI documentation
- CORS configuration for SPA requests
- Comprehensive error handling and validation

## Scope

### In Scope

1. **Backend REST API Development**
   - Convert existing Razor Pages controllers to API controllers
   - Design DTOs for Students, Courses, Instructors, Departments, and Enrollments
   - Implement CRUD operations for all entities
   - Setup Swagger/OpenAPI documentation
   - Configure CORS for React frontend
   - Add comprehensive error handling

2. **Frontend React SPA Development**
   - Initialize React + TypeScript project with modern tooling
   - Install and configure Tailwind CSS v3+
   - Install and configure shadcn/ui components
   - Setup React Router v6 for navigation
   - Implement API service layer with axios or fetch
   - Create page components for all entities
   - Build professional UI using shadcn/ui components
   - Implement pagination, filtering, and sorting
   - Add loading and error state management

3. **Feature Parity**
   - All existing CRUD operations available through REST API
   - React UI provides equivalent functionality to Razor Pages
   - Data relationships properly handled (e.g., courses by department)
   - Pagination and filtering work correctly

4. **Testing & Validation**
   - Backend API endpoints tested via Swagger UI
   - Frontend components tested in browser
   - Full integration testing with both API and React running
   - Success criteria validation

### Out of Scope

1. Authentication/Authorization (Phase 2 enhancement)
2. Advanced state management (Redux/Zustand) - use React Query for now
3. Mobile native apps (Phase 2+, but architecture will support them)
4. Unit/integration test suite (Phase 2)
5. Performance optimization (lazy loading, code splitting) - Phase 2
6. Accessibility audit (WCAG compliance) - Phase 2
7. Database schema changes
8. Data migration strategy

## Architecture

### High-Level System Design

```
┌─────────────────────────────────────────────────────────────┐
│                    User Browser                              │
│         ┌───────────────────────────────┐                   │
│         │  React SPA (Port 3000)        │                   │
│         │ ┌─────────────────────────┐   │                   │
│         │ │ Components (shadcn/ui)  │   │                   │
│         │ │ - StudentList           │   │                   │
│         │ │ - CourseList            │   │                   │
│         │ │ - EnrollmentForm        │   │                   │
│         │ └─────────────────────────┘   │                   │
│         │ React Query │ React Router    │                   │
│         └─────────────┬─────────────────┘                   │
│                       │ HTTP/REST                            │
│         ┌─────────────▼─────────────┐                       │
│         │  ASP.NET Core API        │                       │
│         │  (Port 7054)              │                       │
│         │ ┌───────────────────────┐ │                       │
│         │ │ API Controllers       │ │                       │
│         │ │ - StudentController   │ │                       │
│         │ │ - CourseController    │ │                       │
│         │ │ - EnrollmentController│ │                       │
│         │ └───────────────────────┘ │                       │
│         │ DTOs │ AutoMapper │ EF    │                       │
│         └─────────────┬─────────────┘                       │
│                       │                                     │
│         ┌─────────────▼─────────────┐                       │
│         │   SQL Server Database     │                       │
│         └───────────────────────────┘                       │
└─────────────────────────────────────────────────────────────┘
```

### API Contract Pattern

```
REST Endpoint Pattern:
├── GET    /api/students              → List all (with pagination)
├── GET    /api/students/{id}         → Get single student
├── POST   /api/students              → Create new student
├── PUT    /api/students/{id}         → Update student
├── DELETE /api/students/{id}         → Delete student
└── Similar for courses, instructors, departments, enrollments

Response Format (Success):
{
  "id": 1,
  "name": "John Doe",
  "enrollmentDate": "2023-09-01",
  ...
}

Response Format (Error):
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Student name is required"
}
```

### Frontend Component Structure

```
src/
├── components/
│   ├── students/
│   │   ├── StudentList.tsx         (shadcn/ui Table + Pagination)
│   │   ├── StudentForm.tsx         (shadcn/ui Form)
│   │   ├── StudentDetail.tsx       (shadcn/ui Card)
│   │   └── StudentActions.tsx      (shadcn/ui Button + Dialog)
│   ├── common/
│   │   ├── Header.tsx
│   │   ├── Navigation.tsx
│   │   ├── LoadingSpinner.tsx
│   │   └── ErrorAlert.tsx
│   └── layout/
│       └── MainLayout.tsx
├── pages/
│   ├── StudentsPage.tsx
│   ├── CoursesPage.tsx
│   ├── InstructorsPage.tsx
│   └── EnrollmentsPage.tsx
├── services/
│   ├── api.ts                     (axios client)
│   ├── studentService.ts
│   ├── courseService.ts
│   ├── enrollmentService.ts
│   └── instructorService.ts
├── hooks/
│   ├── useStudents.ts             (React Query hooks)
│   ├── useCourses.ts
│   └── useEnrollments.ts
├── types/
│   └── index.ts                   (TypeScript interfaces)
├── App.tsx                        (Router setup)
├── main.tsx                       (Entry point)
└── index.css                      (Tailwind + global styles)
```

## Success Criteria

### Phase 1: Backend API Development
- [ ] All database entities have corresponding API controllers
- [ ] CRUD endpoints working for Students, Courses, Instructors, Departments
- [ ] DTOs properly defined and validated
- [ ] AutoMapper configured for model conversions
- [ ] Swagger/OpenAPI documentation generated and accessible at `/swagger`
- [ ] CORS configured to allow requests from React frontend (http://localhost:3000)
- [ ] Error responses use ProblemDetails format
- [ ] `dotnet build` succeeds with no warnings
- [ ] `dotnet run` starts successfully on https://localhost:7054

### Phase 2: React App Setup
- [ ] React + TypeScript project initialized with Vite
- [ ] Tailwind CSS v3+ installed and configured
- [ ] shadcn/ui installed with basic components working
- [ ] React Router v6 configured with page routes
- [ ] React Query (TanStack Query) configured
- [ ] API service layer created with proper TypeScript typing
- [ ] Environment variables configured for API base URL
- [ ] `npm run build` succeeds with no errors
- [ ] `npm start` launches dev server on http://localhost:3000

### Phase 3: Component Implementation
- [ ] Student list page displays all students with pagination
- [ ] Student detail page shows complete information
- [ ] Student create/edit forms functional with validation
- [ ] Delete operations work with confirmation dialogs
- [ ] Same CRUD functionality for Courses, Instructors, Departments
- [ ] Related data loads correctly (e.g., courses by department)
- [ ] Loading states display during API calls
- [ ] Error states display with user-friendly messages
- [ ] All interactive elements use shadcn/ui components
- [ ] UI is visually cohesive with Tailwind styling
- [ ] Professional appearance with proper spacing and typography

### Phase 4: Integration & Testing
- [ ] API and React app run simultaneously without conflicts
- [ ] All CRUD operations work end-to-end
- [ ] Pagination, filtering, and sorting function correctly
- [ ] API response times acceptable (<500ms for list operations)
- [ ] No console errors or warnings in browser dev tools
- [ ] Swagger API docs are complete and accurate
- [ ] All success criteria from Phases 1-3 verified
- [ ] Code is maintainable and follows project conventions

## Implementation Phases

### Phase 1: Backend REST API (Est. 30-45 min)
1. Create API controllers for all entities
2. Design and implement DTOs
3. Configure AutoMapper
4. Setup Swagger/OpenAPI
5. Configure CORS
6. Implement error handling
7. Test endpoints via Swagger UI

### Phase 2: React App Setup (Est. 20-30 min)
1. Initialize React + TypeScript project
2. Install and configure Tailwind CSS
3. Install and configure shadcn/ui
4. Setup React Router
5. Configure React Query
6. Create API service layer
7. Verify build succeeds

### Phase 3: UI Components (Est. 30-45 min)
1. Implement Student management components
2. Implement Course management components
3. Implement Instructor components
4. Implement Department components
5. Add navigation and layout
6. Ensure professional appearance

### Phase 4: Integration & Testing (Est. 15-20 min)
1. Run both apps simultaneously
2. Test all CRUD operations
3. Verify success criteria
4. Fix any integration issues
5. Update documentation

## Key Decisions & Rationale

### React over Vue/Svelte
- **Decision**: Use React 18+
- **Rationale**: Largest ecosystem, extensive third-party library support, strong job market, ideal for team scalability

### Tailwind CSS + shadcn/ui over Material UI/Bootstrap
- **Decision**: Use Tailwind CSS v3+ with shadcn/ui components
- **Rationale**: Tailwind provides flexibility and consistency, shadcn/ui offers pre-built accessible components that extend Tailwind, modern design approach, excellent developer experience

### REST API over GraphQL
- **Decision**: REST architecture
- **Rationale**: Simpler to implement initially, excellent documentation via Swagger, easier to understand for distributed teams, sufficient for Contoso University data needs

### React Query over Redux/Zustand
- **Decision**: Use React Query (TanStack Query) for server state
- **Rationale**: Reduces boilerplate, handles caching and synchronization, best practice for API-driven apps, can add Redux/Zustand later if needed

### React Router v6 over Next.js
- **Decision**: React Router v6 for client-side routing
- **Rationale**: Clearer separation of frontend and backend, allows independent API scaling, supports future mobile apps with shared API

## Dependencies

### Backend
- ASP.NET Core 8.0
- AutoMapper
- Swashbuckle (Swagger)
- Entity Framework Core
- SQL Server 2022

### Frontend
- React 18.2+
- TypeScript 5.0+
- Tailwind CSS 3.3+
- shadcn/ui (latest)
- React Query (TanStack Query) v5+
- React Router v6.x
- React Hook Form 7.x
- Axios or Fetch API

## Constraints & Assumptions

### Constraints
- Must complete within 1.5-2 hours for this lab
- Cannot modify database schema
- Must maintain backward compatibility with existing data
- Must use only open-source/free tools and libraries

### Assumptions
- Database is accessible and properly seeded
- Node.js 18+ and npm are installed
- ASP.NET Core development environment is setup
- SQL Server 2022 is running
- GitHub Copilot is available
- MCP servers (microsoft-docs, context7) are configured

## References & Resources

- [Spec-Kit Documentation](https://github.github.io/spec-kit/)
- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/)
- [React Documentation](https://react.dev)
- [Tailwind CSS](https://tailwindcss.com)
- [shadcn/ui](https://ui.shadcn.com)
- [React Query Documentation](https://tanstack.com/query/latest)
- [React Router](https://reactrouter.com)

## Revision History

| Version | Date | Author | Notes |
|---------|------|--------|-------|
| 1.0 | 2025-12-05 | Lab 2 | Initial specification for UI modernization |

---

**Status**: Ready for Planning Phase
**Next Step**: Run `/speckit.plan` to generate detailed implementation plan
