# Implementation Tasks: React SPA Migration

**Specification**: `specs/002-migrate-razor-to-react/spec.md`
**Plan Reference**: `specs/002-migrate-razor-to-react/plan.md`

## Task Overview

This document breaks down the React SPA migration into specific, actionable tasks. Each task should be completed and tested before moving to the next.

**Estimated Total Time**: 95-140 minutes

---

## Phase 1: Backend REST API Development

### Phase 1 Overview
**Objective**: Convert Razor Pages application to expose REST API endpoints
**Duration**: 30-45 minutes
**Success Criteria**: All endpoints working in Swagger UI, CORS configured

### Task 1.1: Create DTOs
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `DTOs/StudentDto.cs` created with all properties from Student entity
- [ ] `DTOs/CourseDto.cs` created with all properties from Course entity
- [ ] `DTOs/InstructorDto.cs` created with all properties from Instructor entity
- [ ] `DTOs/DepartmentDto.cs` created with all properties from Department entity
- [ ] `DTOs/EnrollmentDto.cs` created with all properties from Enrollment entity
- [ ] All DTOs use `System.Text.Json.Serialization` for JSON naming (camelCase)
- [ ] DTOs include validation attributes (Required, StringLength, etc.)

**Implementation Notes**:
```csharp
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class StudentDto
{
    [JsonPropertyName("id")]
    public int ID { get; set; }

    [Required]
    [JsonPropertyName("lastName")]
    public string LastName { get; set; }

    [Required]
    [JsonPropertyName("firstMidName")]
    public string FirstMidName { get; set; }

    [JsonPropertyName("enrollmentDate")]
    public DateTime EnrollmentDate { get; set; }
}
```

**Validation**: Build project - `dotnet build` should succeed

---

### Task 1.2: Configure AutoMapper
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `MappingProfile.cs` created in root of ContosoUniversity project
- [ ] CreateMap calls for Student ↔ StudentDto
- [ ] CreateMap calls for Course ↔ CourseDto
- [ ] CreateMap calls for Instructor ↔ InstructorDto
- [ ] CreateMap calls for Department ↔ DepartmentDto
- [ ] CreateMap calls for Enrollment ↔ EnrollmentDto
- [ ] AutoMapper registered in `Program.cs` with `builder.Services.AddAutoMapper(typeof(Program))`

**Implementation Notes**:
```csharp
using AutoMapper;
using ContosoUniversity.Models;
using ContosoUniversity.DTOs;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Course, CourseDto>().ReverseMap();
        // ... etc
    }
}
```

**Validation**: `dotnet build` succeeds, can inject IMapper in controllers

---

### Task 1.3: Create StudentsController
**Duration**: 15 minutes
**Acceptance Criteria**:
- [ ] `Controllers/StudentsController.cs` created
- [ ] Decorated with `[ApiController]` and `[Route("api/[controller]")]`
- [ ] Injected with `SchoolContext` and `IMapper`
- [ ] `[HttpGet]` method returns paginated list of students
- [ ] `[HttpGet("{id}")]` method returns single student
- [ ] `[HttpPost]` method creates new student
- [ ] `[HttpPut("{id}")]` method updates student
- [ ] `[HttpDelete("{id}")]` method deletes student
- [ ] All methods return appropriate HTTP status codes (200, 201, 204, 404, etc.)
- [ ] All methods use `StudentDto` for request/response

**API Endpoints**:
```
GET    /api/students
GET    /api/students/{id}
POST   /api/students
PUT    /api/students/{id}
DELETE /api/students/{id}
```

**Validation**: `dotnet build` succeeds, controller shows in generated Swagger

---

### Task 1.4: Create CoursesController
**Duration**: 12 minutes
**Acceptance Criteria**:
- [ ] `Controllers/CoursesController.cs` created with same pattern as StudentsController
- [ ] All CRUD endpoints implemented
- [ ] Returns `CourseDto` objects
- [ ] Includes department information with courses

**Validation**: `dotnet build` succeeds

---

### Task 1.5: Create InstructorsController
**Duration**: 12 minutes
**Acceptance Criteria**:
- [ ] `Controllers/InstructorsController.cs` created
- [ ] All CRUD endpoints implemented
- [ ] Returns `InstructorDto` objects

**Validation**: `dotnet build` succeeds

---

### Task 1.6: Create DepartmentsController
**Duration**: 12 minutes
**Acceptance Criteria**:
- [ ] `Controllers/DepartmentsController.cs` created
- [ ] All CRUD endpoints implemented
- [ ] Returns `DepartmentDto` objects

**Validation**: `dotnet build` succeeds

---

### Task 1.7: Configure Swagger/OpenAPI
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `builder.Services.AddSwaggerGen()` configured in `Program.cs`
- [ ] OpenAPI metadata includes title and version
- [ ] `app.UseSwagger()` and `app.UseSwaggerUI()` configured
- [ ] Swagger UI accessible at `https://localhost:7054/swagger`
- [ ] All API endpoints documented and visible in Swagger
- [ ] Request/response schemas show DTOs

**Implementation Notes**:
In `Program.cs`, add before building app:
```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Contoso University API", 
        Version = "v1" 
    });
});
```

And after building app:
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Contoso University API v1")
    );
}
```

**Validation**: Start `dotnet run` and navigate to https://localhost:7054/swagger

---

### Task 1.8: Configure CORS
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] CORS policy "AllowReactApp" configured in `Program.cs`
- [ ] Policy allows origin `http://localhost:3000`
- [ ] Policy allows methods: GET, POST, PUT, DELETE, OPTIONS
- [ ] Policy allows all headers
- [ ] `app.UseCors("AllowReactApp")` called after routing but before endpoints
- [ ] CORS headers present in API responses (verified in browser DevTools)

**Implementation Notes**:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", builder =>
    {
        builder.WithOrigins("http://localhost:3000")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

// ... later in middleware pipeline
app.UseCors("AllowReactApp");
```

**Validation**: CORS headers visible in browser network tab

---

### Task 1.9: Test API Endpoints
**Duration**: 15 minutes
**Acceptance Criteria**:
- [ ] `dotnet build` succeeds
- [ ] `dotnet run` starts without errors on https://localhost:7054
- [ ] Swagger UI loads at https://localhost:7054/swagger
- [ ] GET /api/students returns list of students
- [ ] GET /api/students/{id} returns single student (use ID from list)
- [ ] POST /api/students creates new student (with valid data)
- [ ] PUT /api/students/{id} updates student
- [ ] DELETE /api/students/{id} removes student
- [ ] Same tests pass for Courses, Instructors, Departments
- [ ] 404 returned for non-existent IDs
- [ ] Bad requests return appropriate error responses

**Test Steps in Swagger UI**:
1. Click "Try it out" on GET /api/students
2. Click "Execute"
3. Verify response code is 200
4. Verify response body contains student data

**Validation**: All endpoints return expected responses in Swagger UI

---

## Phase 2: React App Setup

### Phase 2 Overview
**Objective**: Initialize React app with TypeScript, Tailwind, shadcn/ui, and API integration
**Duration**: 20-30 minutes
**Success Criteria**: React app builds and runs, communicates with API

### Task 2.1: Initialize React Project
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] React project created with Vite: `npm create vite@latest contoso-university-ui -- --template react-ts`
- [ ] Dependencies installed: `npm install`
- [ ] Project structure has `src/`, `public/`, `package.json`
- [ ] `npm run dev` starts development server
- [ ] React app loads in browser at `http://localhost:5173`

**Validation**: `npm run dev` works, app loads in browser

---

### Task 2.2: Install and Configure Tailwind CSS
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Tailwind dependencies installed: `npm install -D tailwindcss postcss autoprefixer`
- [ ] `tailwind.config.ts` created with content paths configured
- [ ] `postcss.config.js` created
- [ ] `src/index.css` has Tailwind directives (@tailwind, @layer, @apply)
- [ ] Tailwind classes work in components (test with className="text-red-500")

**Validation**: Tailwind utility classes apply styling in browser

---

### Task 2.3: Install and Configure shadcn/ui
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] shadcn/ui CLI installed: `npm install -D @types/node`
- [ ] shadcn/ui initialized: `npx shadcn-ui@latest init -d`
- [ ] Style selected: Default
- [ ] Base color: Slate
- [ ] CSS variables option: Yes
- [ ] `components.json` created in project root
- [ ] `@/components/ui` import path works
- [ ] Can import Button: `import { Button } from "@/components/ui/button"`

**Validation**: shadcn/ui components importable and render correctly

---

### Task 2.4: Install Core Dependencies
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] React Router: `npm install react-router-dom`
- [ ] React Query: `npm install @tanstack/react-query`
- [ ] Axios: `npm install axios`
- [ ] React Hook Form: `npm install react-hook-form`
- [ ] Zod: `npm install zod @hookform/resolvers`
- [ ] Type definitions: `npm install -D @types/react-router-dom`
- [ ] All packages in `package.json`

**Validation**: All packages listed in `package.json` and can be imported

---

### Task 2.5: Create Environment Configuration
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] `.env.local` file created in project root
- [ ] `VITE_API_BASE_URL=https://localhost:7054/api` set
- [ ] `vite.config.ts` configured to load env variables
- [ ] Environment variable accessible via `import.meta.env.VITE_API_BASE_URL`

**Implementation Notes**:
```typescript
// In service file
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:7054/api'
```

**Validation**: API_BASE_URL loads correctly in services

---

### Task 2.6: Create Project Directory Structure
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] `src/components/` directory created
- [ ] `src/components/common/` directory created
- [ ] `src/components/layout/` directory created
- [ ] `src/pages/` directory created
- [ ] `src/services/` directory created
- [ ] `src/hooks/` directory created
- [ ] `src/types/` directory created
- [ ] All directories include `.gitkeep` or initial files

**Validation**: Directory structure matches plan

---

### Task 2.7: Create API Service Layer
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `src/services/api.ts` created with axios client
- [ ] Base URL configured from environment variable
- [ ] Default headers set for JSON
- [ ] `src/services/studentService.ts` created with methods:
  - [ ] `getAll(pageNumber, pageSize)` → GET /students
  - [ ] `getById(id)` → GET /students/{id}
  - [ ] `create(dto)` → POST /students
  - [ ] `update(id, dto)` → PUT /students/{id}
  - [ ] `delete(id)` → DELETE /students/{id}
- [ ] Similar service files for courses, instructors, departments
- [ ] All methods return Promise<AxiosResponse<T>>
- [ ] Proper TypeScript typing for requests/responses

**Implementation Notes**:
```typescript
// src/services/studentService.ts
import api from './api';
import { StudentDto } from '../types';

export const studentService = {
  getAll: (pageNumber = 1, pageSize = 10) =>
    api.get<StudentDto[]>('/students', { params: { pageNumber, pageSize } }),
  
  getById: (id: number) =>
    api.get<StudentDto>(`/students/${id}`),
  
  create: (student: StudentDto) =>
    api.post<StudentDto>('/students', student),
  
  update: (id: number, student: StudentDto) =>
    api.put(`/students/${id}`, student),
  
  delete: (id: number) =>
    api.delete(`/students/${id}`),
};
```

**Validation**: Services can be imported and used without errors

---

### Task 2.8: Setup React Query
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] `QueryClient` created in `src/main.tsx`
- [ ] `QueryClientProvider` wraps App component
- [ ] Query configuration set (staleTime, gcTime, etc.)
- [ ] Can use `useQuery` and `useMutation` hooks

**Implementation Notes**:
```typescript
// src/main.tsx
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'

const queryClient = new QueryClient()

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <QueryClientProvider client={queryClient}>
      <App />
    </QueryClientProvider>
  </React.StrictMode>,
)
```

**Validation**: Query hooks work in components

---

### Task 2.9: Setup React Router
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `BrowserRouter` wraps app in `src/App.tsx`
- [ ] Routes configured:
  - [ ] `/` or `/students` → StudentsPage
  - [ ] `/courses` → CoursesPage
  - [ ] `/instructors` → InstructorsPage
  - [ ] `/departments` → DepartmentsPage
  - [ ] `*` → NotFoundPage
- [ ] Navigation component created with links
- [ ] Layout component wraps pages with navigation
- [ ] All routes render correct components

**Implementation Notes**:
```typescript
// src/App.tsx
import { BrowserRouter, Routes, Route } from 'react-router-dom'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<StudentsPage />} />
          <Route path="/students" element={<StudentsPage />} />
          <Route path="/courses" element={<CoursesPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}
```

**Validation**: Routes work, navigation between pages works

---

### Task 2.10: Build and Verify Phase 2
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] `npm run build` succeeds without errors
- [ ] `npm run dev` starts on http://localhost:5173 (or 3000 if configured)
- [ ] React app loads in browser
- [ ] Navigation works
- [ ] No console errors

**Validation**: App builds and runs without errors

---

## Phase 3: UI Component Implementation

### Phase 3 Overview
**Objective**: Build professional UI components with full CRUD functionality
**Duration**: 30-45 minutes
**Success Criteria**: All entities have working list/form/detail views

### Task 3.1: Create Common Components
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `src/components/common/LoadingSpinner.tsx` created
- [ ] `src/components/common/ErrorAlert.tsx` created
- [ ] `src/components/layout/MainLayout.tsx` created with:
  - [ ] Navigation bar with links to entities
  - [ ] Outlet for page content
  - [ ] Consistent styling with Tailwind
- [ ] All components use shadcn/ui components
- [ ] Components are responsive

**Implementation Notes**:
```typescript
// src/components/common/LoadingSpinner.tsx
export default function LoadingSpinner() {
  return (
    <div className="flex justify-center items-center h-screen">
      <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-gray-900"></div>
    </div>
  )
}
```

**Validation**: Components render without errors

---

### Task 3.2: Create Student Components
**Duration**: 15 minutes
**Acceptance Criteria**:
- [ ] `src/pages/StudentsPage.tsx` created with:
  - [ ] Student list table using shadcn/ui Table
  - [ ] Pagination controls
  - [ ] Edit/Delete action buttons per row
  - [ ] Add Student button
  - [ ] Loading and error states
  - [ ] React Query for data fetching
- [ ] `src/components/StudentForm.tsx` created with:
  - [ ] React Hook Form for form handling
  - [ ] shadcn/ui Form components
  - [ ] Zod validation
  - [ ] Submit handler calls studentService.create or .update
- [ ] Data loads and displays correctly
- [ ] Create/Edit/Delete operations work

**Implementation Pattern**:
```typescript
// StudentsPage.tsx
const { data: students, isLoading, error } = useQuery({
  queryKey: ['students', pageNumber],
  queryFn: () => studentService.getAll(pageNumber, pageSize),
})
```

**Validation**: Student list loads, CRUD operations work

---

### Task 3.3: Create Course Components
**Duration**: 12 minutes
**Acceptance Criteria**:
- [ ] `src/pages/CoursesPage.tsx` created (same pattern as Students)
- [ ] `src/components/CourseForm.tsx` created
- [ ] List, Create, Edit, Delete all functional
- [ ] Displays department information with courses

**Validation**: Course CRUD operations work

---

### Task 3.4: Create Instructor Components
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `src/pages/InstructorsPage.tsx` created
- [ ] `src/components/InstructorForm.tsx` created
- [ ] List, Create, Edit, Delete all functional

**Validation**: Instructor CRUD operations work

---

### Task 3.5: Create Department Components
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] `src/pages/DepartmentsPage.tsx` created
- [ ] `src/components/DepartmentForm.tsx` created
- [ ] List, Create, Edit, Delete all functional

**Validation**: Department CRUD operations work

---

### Task 3.6: Polish UI and Styling
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] All components use Tailwind utility classes consistently
- [ ] Spacing, typography, and colors are cohesive
- [ ] Forms have proper validation feedback
- [ ] Tables are sortable and paginated
- [ ] Buttons and interactive elements use shadcn/ui variants
- [ ] Error messages display prominently
- [ ] Loading states provide feedback to users
- [ ] Layout is responsive on mobile/tablet/desktop
- [ ] No unused or conflicting styles

**Validation**: App looks professional with consistent design

---

## Phase 4: Integration & Testing

### Phase 4 Overview
**Objective**: Run both apps together and validate all functionality
**Duration**: 15-20 minutes
**Success Criteria**: All workflows tested, no errors

### Task 4.1: Start Backend API
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Navigate to `ContosoUniversity` directory
- [ ] Run `dotnet build` - succeeds
- [ ] Run `dotnet run` - starts on https://localhost:7054
- [ ] Swagger UI accessible at https://localhost:7054/swagger
- [ ] No errors in console

**Validation**: API running and accessible

---

### Task 4.2: Start Frontend App
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Navigate to `contoso-university-ui` directory
- [ ] Run `npm run build` - succeeds
- [ ] Run `npm run dev` - starts on http://localhost:5173
- [ ] React app loads in browser
- [ ] No console errors

**Validation**: React app running and accessible

---

### Task 4.3: Test Students Workflow
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] Navigate to Students page
- [ ] Data loads from API
- [ ] List displays all students
- [ ] Pagination works (previous/next)
- [ ] Click Add Student
- [ ] Form opens with empty fields
- [ ] Fill in form and submit
- [ ] New student appears in list
- [ ] Edit button opens student in form
- [ ] Form pre-populates with student data
- [ ] Change data and submit
- [ ] Changes appear in list
- [ ] Delete button removes student
- [ ] Confirmation dialog appears before delete
- [ ] Student removed from list after delete

**Validation**: Complete CRUD workflow for Students works

---

### Task 4.4: Test Courses Workflow
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Same workflow as Task 4.3 for Courses
- [ ] Department information displays with courses
- [ ] All CRUD operations work

**Validation**: Complete CRUD workflow for Courses works

---

### Task 4.5: Test Instructors Workflow
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Same workflow as Task 4.3 for Instructors
- [ ] All CRUD operations work

**Validation**: Complete CRUD workflow for Instructors works

---

### Task 4.6: Test Departments Workflow
**Duration**: 5 minutes
**Acceptance Criteria**:
- [ ] Same workflow as Task 4.3 for Departments
- [ ] All CRUD operations work

**Validation**: Complete CRUD workflow for Departments works

---

### Task 4.7: Test Error Handling
**Duration**: 10 minutes
**Acceptance Criteria**:
- [ ] Stop the API server
- [ ] Try to load data in React
- [ ] Error message displays
- [ ] User can see network error
- [ ] Start API server again
- [ ] Retry works and loads data
- [ ] Submit form with invalid data (missing required fields)
- [ ] Validation error displays
- [ ] Fix and resubmit
- [ ] Success message or update in list

**Validation**: Error handling works correctly

---

### Task 4.8: Verify All Success Criteria
**Duration**: 10 minutes
**Acceptance Criteria**:

**Phase 1 - Backend API**:
- [ ] All CRUD operations accessible via REST API
- [ ] Swagger/OpenAPI documentation complete
- [ ] CORS configured correctly
- [ ] Error responses formatted properly
- [ ] `dotnet build` succeeds
- [ ] `dotnet run` successful

**Phase 2 - React Setup**:
- [ ] React + TypeScript project running
- [ ] Tailwind CSS configured
- [ ] shadcn/ui components working
- [ ] React Router configured
- [ ] React Query configured
- [ ] API service layer implemented
- [ ] `npm run build` succeeds

**Phase 3 - Components**:
- [ ] Student list displays with pagination
- [ ] Student create/edit/delete working
- [ ] Course list displays with pagination
- [ ] Course create/edit/delete working
- [ ] Instructor list displays with pagination
- [ ] Instructor create/edit/delete working
- [ ] Department list displays with pagination
- [ ] Department create/edit/delete working
- [ ] All UI components use shadcn/ui
- [ ] Loading states display
- [ ] Error states display
- [ ] Professional appearance with Tailwind

**Phase 4 - Integration**:
- [ ] API and React app run simultaneously
- [ ] All CRUD workflows work end-to-end
- [ ] No console errors or warnings
- [ ] Error handling works
- [ ] Pagination, sorting, filtering work

**Validation**: All success criteria met

---

## Completion & Next Steps

### Task Final.1: Commit Changes
**Acceptance Criteria**:
- [ ] `git add .` stages all changes
- [ ] `git commit -m "Implement React UI with REST API backend..."` with detailed message
- [ ] Message references spec: `specs/002-migrate-razor-to-react/spec.md`

**Example Commit Message**:
```
Implement React UI with REST API backend

- Created REST API controllers for Students, Courses, Instructors, Departments
- Implemented DTOs and AutoMapper configuration
- Configured Swagger for API documentation
- Added CORS support for React frontend
- Built React SPA with TypeScript, Tailwind CSS, and shadcn/ui
- Implemented professional UI design using shadcn/ui components
- Implemented all CRUD operations in React
- Added React Query for efficient data fetching
- Configured routing with React Router

Closes spec: specs/002-migrate-razor-to-react/spec.md
```

---

## Summary

| Task | Duration | Status |
|------|----------|--------|
| Phase 1: API Development | 30-45 min | |
| Phase 2: React Setup | 20-30 min | |
| Phase 3: Components | 30-45 min | |
| Phase 4: Testing | 15-20 min | |
| **Total** | **95-140 min** | |

---

**Status**: Tasks ready for execution
**Next**: Begin Phase 1 with Task 1.1
