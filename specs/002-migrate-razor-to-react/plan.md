# Implementation Plan: Migrate Contoso University to React SPA

**Specification Reference**: `specs/002-migrate-razor-to-react/spec.md`

## Overview

This plan breaks down the React SPA migration into four phases, each with specific objectives, tasks, and validation criteria. The plan assumes you have completed Lab 1 and have the Contoso University Razor Pages application running.

## Phase 1: Backend REST API Development (30-45 minutes)

### Objectives
- Convert Razor Pages controllers to RESTful API controllers
- Design and implement DTOs for data transfer
- Configure Swagger/OpenAPI documentation
- Setup CORS for React frontend
- Implement comprehensive error handling

### Architecture Decisions
- **API Pattern**: Standard REST with conventional HTTP methods (GET, POST, PUT, DELETE)
- **Data Transfer**: DTOs to avoid exposing internal models
- **Serialization**: JSON with camelCase property naming (via JsonPropertyName attributes)
- **Error Handling**: ProblemDetails format per RFC 7807
- **API Versioning**: Start with unversioned, future-proof with /api/v1 prefix

### Key Components to Create

#### 1. Create DTOs Directory and Classes
```
ContosoUniversity/
├── DTOs/
│   ├── StudentDto.cs
│   ├── CourseDto.cs
│   ├── InstructorDto.cs
│   ├── DepartmentDto.cs
│   ├── EnrollmentDto.cs
│   └── PaginationDto.cs
```

**StudentDto Example**:
```csharp
public class StudentDto
{
    public int ID { get; set; }
    public string LastName { get; set; }
    public string FirstMidName { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public List<EnrollmentDto> Enrollments { get; set; }
}
```

#### 2. Create API Controllers
```
ContosoUniversity/
├── Controllers/
│   ├── StudentsController.cs       (GET, POST, PUT, DELETE)
│   ├── CoursesController.cs
│   ├── InstructorsController.cs
│   ├── DepartmentsController.cs
│   └── EnrollmentsController.cs
```

**StudentsController Pattern**:
```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly SchoolContext _context;
    private readonly IMapper _mapper;

    public StudentsController(SchoolContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents(
        [FromQuery] int pageNumber = 1, 
        [FromQuery] int pageSize = 10)
    {
        var students = await _context.Students
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        return Ok(_mapper.Map<IEnumerable<StudentDto>>(students));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudent(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ID == id);
        
        if (student == null)
            return NotFound(new { message = "Student not found" });
        
        return Ok(_mapper.Map<StudentDto>(student));
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> PostStudent(StudentDto studentDto)
    {
        var student = _mapper.Map<Student>(studentDto);
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetStudent), new { id = student.ID }, 
            _mapper.Map<StudentDto>(student));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutStudent(int id, StudentDto studentDto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return NotFound();
        
        _mapper.Map(studentDto, student);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return NotFound();
        
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
```

#### 3. Configure AutoMapper
In `Program.cs`:
```csharp
builder.Services.AddAutoMapper(typeof(Program));
```

Create `MappingProfile.cs`:
```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>().ReverseMap();
        CreateMap<Course, CourseDto>().ReverseMap();
        CreateMap<Instructor, InstructorDto>().ReverseMap();
        CreateMap<Department, DepartmentDto>().ReverseMap();
        CreateMap<Enrollment, EnrollmentDto>().ReverseMap();
    }
}
```

#### 4. Configure Swagger/OpenAPI
In `Program.cs`:
```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Contoso University API", 
        Version = "v1" 
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Contoso University API v1")
    );
}
```

#### 5. Configure CORS
In `Program.cs`:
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

app.UseCors("AllowReactApp");
```

### Phase 1 Validation Checklist
- [ ] All entity DTOs created
- [ ] API controllers for Students, Courses, Instructors, Departments working
- [ ] AutoMapper configured and generating DTO conversions
- [ ] Swagger accessible at https://localhost:7054/swagger
- [ ] CORS headers present in API responses
- [ ] `dotnet build` succeeds
- [ ] `dotnet run` starts successfully
- [ ] All GET, POST, PUT, DELETE endpoints respond correctly in Swagger UI

---

## Phase 2: React App Setup (20-30 minutes)

### Objectives
- Initialize React + TypeScript project with modern tooling
- Install and configure Tailwind CSS v3+
- Install and configure shadcn/ui
- Setup React Router v6 for navigation
- Configure React Query for server state management
- Create API service layer

### Step-by-Step Setup

#### 1. Initialize React Project
```bash
npm create vite@latest contoso-university-ui -- --template react-ts
cd contoso-university-ui
npm install
```

#### 2. Install Tailwind CSS
```bash
npm install -D tailwindcss postcss autoprefixer
npx tailwindcss init -p
```

Configure `tailwind.config.ts`:
```typescript
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}
```

Add to `src/index.css`:
```css
@tailwind base;
@tailwind components;
@tailwind utilities;
```

#### 3. Install shadcn/ui
```bash
npm install -D @types/node
npx shadcn-ui@latest init -d
```

Select when prompted:
- Style: Default
- Base color: Slate
- CSS variables: Yes

#### 4. Install Core Dependencies
```bash
npm install react-router-dom @tanstack/react-query axios react-hook-form zod @hookform/resolvers
npm install -D @types/react-router-dom
```

#### 5. Create Project Structure
```
contoso-university-ui/
├── src/
│   ├── components/
│   │   ├── common/
│   │   │   ├── Header.tsx
│   │   │   ├── Navigation.tsx
│   │   │   ├── LoadingSpinner.tsx
│   │   │   └── ErrorAlert.tsx
│   │   └── layout/
│   │       └── MainLayout.tsx
│   ├── pages/
│   │   ├── StudentsPage.tsx
│   │   ├── CoursesPage.tsx
│   │   ├── InstructorsPage.tsx
│   │   ├── EnrollmentsPage.tsx
│   │   └── NotFoundPage.tsx
│   ├── services/
│   │   ├── api.ts
│   │   └── studentService.ts
│   ├── hooks/
│   │   └── useStudents.ts
│   ├── types/
│   │   └── index.ts
│   ├── App.tsx
│   ├── main.tsx
│   ├── index.css
│   └── vite-env.d.ts
├── .env.local
├── package.json
├── tsconfig.json
├── vite.config.ts
└── tailwind.config.ts
```

#### 6. Setup Environment Variables
Create `.env.local`:
```
VITE_API_BASE_URL=https://localhost:7054/api
```

#### 7. Create API Service Layer
`src/services/api.ts`:
```typescript
import axios from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:7054/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export default api;
```

`src/services/studentService.ts`:
```typescript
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

#### 8. Setup React Query
`src/main.tsx`:
```typescript
import React from 'react'
import ReactDOM from 'react-dom/client'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import App from './App.tsx'
import './index.css'

const queryClient = new QueryClient()

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <QueryClientProvider client={queryClient}>
      <App />
    </QueryClientProvider>
  </React.StrictMode>,
)
```

#### 9. Setup React Router
`src/App.tsx`:
```typescript
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import MainLayout from './components/layout/MainLayout'
import StudentsPage from './pages/StudentsPage'
import CoursesPage from './pages/CoursesPage'
import NotFoundPage from './pages/NotFoundPage'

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

export default App
```

### Phase 2 Validation Checklist
- [ ] React project created with `npm create vite`
- [ ] Tailwind CSS configured and compiling
- [ ] shadcn/ui components importable
- [ ] React Router configured with basic routes
- [ ] React Query QueryClient created
- [ ] API service layer implemented
- [ ] `.env.local` configured with API URL
- [ ] `npm run build` succeeds
- [ ] `npm start` launches dev server on http://localhost:3000

---

## Phase 3: UI Component Implementation (30-45 minutes)

### Objectives
- Build professional UI components using shadcn/ui
- Implement CRUD functionality for all entities
- Add loading and error state management
- Create responsive layouts with Tailwind CSS

### Implementation Pattern

#### Component Structure
Each entity (Student, Course, Instructor, Department) follows this pattern:

```
StudentsList.tsx
├── Fetches data via React Query
├── Renders shadcn/ui Table component
├── Shows pagination controls
└── Has Edit/Delete action buttons

StudentForm.tsx
├── Uses React Hook Form
├── Validates with Zod
├── Uses shadcn/ui Form components
└── Submits via API service

StudentDetail.tsx
├── Loads single record
├── Displays in shadcn/ui Card
└── Has Edit/Delete buttons
```

#### Example: Students List Component
`src/pages/StudentsPage.tsx`:
```typescript
import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { studentService } from '../services/studentService'
import { Button } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import LoadingSpinner from '../components/common/LoadingSpinner'
import ErrorAlert from '../components/common/ErrorAlert'

export default function StudentsPage() {
  const [pageNumber, setPageNumber] = useState(1)
  const pageSize = 10

  const { data: students, isLoading, error } = useQuery({
    queryKey: ['students', pageNumber],
    queryFn: () => studentService.getAll(pageNumber, pageSize),
  })

  if (isLoading) return <LoadingSpinner />
  if (error) return <ErrorAlert error={error} />

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h1 className="text-3xl font-bold">Students</h1>
        <Button>Add Student</Button>
      </div>

      <Card>
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>ID</TableHead>
              <TableHead>First Name</TableHead>
              <TableHead>Last Name</TableHead>
              <TableHead>Enrollment Date</TableHead>
              <TableHead>Actions</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {students?.data?.map((student) => (
              <TableRow key={student.id}>
                <TableCell>{student.id}</TableCell>
                <TableCell>{student.firstMidName}</TableCell>
                <TableCell>{student.lastName}</TableCell>
                <TableCell>{new Date(student.enrollmentDate).toLocaleDateString()}</TableCell>
                <TableCell className="space-x-2">
                  <Button variant="outline" size="sm">Edit</Button>
                  <Button variant="destructive" size="sm">Delete</Button>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </Card>

      <div className="flex gap-2 justify-center">
        <Button 
          onClick={() => setPageNumber(p => Math.max(1, p - 1))}
          disabled={pageNumber === 1}
        >
          Previous
        </Button>
        <span className="py-2">Page {pageNumber}</span>
        <Button onClick={() => setPageNumber(p => p + 1)}>
          Next
        </Button>
      </div>
    </div>
  )
}
```

### Key Components to Implement
1. **StudentsList** - Table with pagination
2. **StudentForm** - Create/Edit form
3. **CoursesList** - Similar pattern
4. **InstructorsList** - Similar pattern
5. **DepartmentsList** - Similar pattern
6. **EnrollmentsList** - Join table visualization

### Phase 3 Validation Checklist
- [ ] Student list displays with pagination
- [ ] Create Student button opens form dialog
- [ ] Form validation works with error messages
- [ ] Edit student updates via API
- [ ] Delete student removes from list
- [ ] Same functionality for Courses, Instructors, Departments
- [ ] Loading spinners show during API calls
- [ ] Error messages display on API failures
- [ ] All shadcn/ui components styled consistently
- [ ] Responsive design works on smaller screens
- [ ] Professional appearance with proper spacing

---

## Phase 4: Integration & Testing (15-20 minutes)

### Objectives
- Run API and React app simultaneously
- Test all CRUD workflows end-to-end
- Validate against spec success criteria
- Fix integration issues

### Integration Testing Checklist

#### Backend API
- [ ] `dotnet build` succeeds
- [ ] `dotnet run` starts on https://localhost:7054
- [ ] Swagger UI accessible at https://localhost:7054/swagger
- [ ] Test each endpoint in Swagger:
  - [ ] GET /api/students (list)
  - [ ] GET /api/students/{id} (single)
  - [ ] POST /api/students (create)
  - [ ] PUT /api/students/{id} (update)
  - [ ] DELETE /api/students/{id} (delete)
  - [ ] Repeat for courses, instructors, departments

#### Frontend App
- [ ] `npm run build` succeeds
- [ ] `npm start` launches on http://localhost:3000
- [ ] Pages load without errors
- [ ] API calls display data correctly

#### End-to-End Workflows
Test each entity (Students, Courses, Instructors):

1. **List View**
   - [ ] All records display
   - [ ] Pagination works
   - [ ] Sorting works (if implemented)
   - [ ] Filtering works (if implemented)

2. **Create Flow**
   - [ ] Click "Add" button
   - [ ] Form opens with empty fields
   - [ ] Validation prevents empty required fields
   - [ ] Submit creates record
   - [ ] New record appears in list
   - [ ] API shows new record at /swagger

3. **Edit Flow**
   - [ ] Click Edit on a record
   - [ ] Form pre-populates with current data
   - [ ] Change a field
   - [ ] Submit updates record
   - [ ] List reflects changes
   - [ ] API shows updated record at /swagger

4. **Delete Flow**
   - [ ] Click Delete on a record
   - [ ] Confirmation dialog appears
   - [ ] Confirm delete
   - [ ] Record removed from list
   - [ ] API no longer returns record

5. **Related Data**
   - [ ] Loading courses with department information works
   - [ ] Enrollments display with student/course details
   - [ ] Foreign key relationships preserved

6. **Error Handling**
   - [ ] Stop API server
   - [ ] Try API call from React
   - [ ] Error message displays in UI
   - [ ] User can retry
   - [ ] Start API server again
   - [ ] Retry works and loads data

### Troubleshooting Guide

**CORS Error**: "Access to XMLHttpRequest blocked by CORS policy"
- Verify CORS configured in Program.cs
- Check origin URL matches http://localhost:3000
- Restart API server after changes

**API Not Found**: 404 errors when calling endpoints
- Verify API server running on https://localhost:7054
- Check endpoint URLs in service layer match controller routes
- Verify Swagger shows the endpoint

**React Build Error**: "Cannot find module @/components/ui/button"
- Run `npx shadcn-ui@latest init` again
- Verify `tsconfig.json` has path alias `"@/*": ["./src/*"]`

---

## Timeline Summary

| Phase | Duration | Key Deliverable |
|-------|----------|-----------------|
| 1. Backend API | 30-45 min | Working REST API with Swagger |
| 2. React Setup | 20-30 min | React app with routing and API layer |
| 3. Components | 30-45 min | Professional UI with full CRUD |
| 4. Testing | 15-20 min | All workflows validated |
| **Total** | **95-140 min** | **Production-ready migration** |

---

## Next Steps After Completion

1. **Commit changes** with spec reference
2. **Document deployment** instructions
3. **Consider Lab 3**: Git Worktrees for testing UI variations
4. **Consider Phase 2 enhancements**:
   - Authentication with JWT
   - Advanced state management (Zustand/Redux)
   - Unit and integration tests
   - Performance optimization
   - WCAG accessibility audit

---

**Status**: Plan complete, ready for task breakdown
**Next**: Generate `/speckit.tasks` with detailed checklists
