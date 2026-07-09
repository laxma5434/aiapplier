# Design Document: AI Job Copilot

## Overview

AI Job Copilot is a full-stack SaaS application built with Angular 20 (frontend) and ASP.NET Core 9 (backend) following Clean Architecture principles. The system orchestrates 10 modular AI agents powered by OpenAI's API to automate job search workflows including resume parsing, optimization, job matching, cover letter generation, interview preparation, and application tracking.

The architecture employs CQRS with MediatR for command/query separation, Entity Framework Core with PostgreSQL for persistence, Redis for caching, Azure Blob Storage for file management, and Hangfire for background job processing. The frontend uses Angular Signals for reactive state management with Angular Material and Tailwind CSS for the UI layer.

### Key Design Decisions

1. **Clean Architecture with CQRS**: Separates read/write paths for scalability and testability. Business logic lives in Application layer handlers, never in controllers.
2. **Modular AI Agent Pattern**: Each AI capability is an isolated agent with a defined interface, allowing independent scaling, testing, and prompt iteration.
3. **Event-Driven Processing**: Long-running AI operations use Hangfire background jobs with SignalR notifications on completion.
4. **Vector Search for Semantic Matching**: OpenAI embeddings stored in PostgreSQL with pgvector extension enable semantic job-resume matching.
5. **Redis Cache-Aside Pattern**: Reduces database load for frequent reads with automatic invalidation on writes.

## Architecture

### High-Level System Architecture

```mermaid
graph TB
    subgraph Client["Frontend (Angular 20)"]
        UI[Angular Material + Tailwind UI]
        Signals[Angular Signals State]
        HTTP[HttpClient + Interceptors]
    end

    subgraph Gateway["API Gateway Layer"]
        API[ASP.NET Core 9 Web API]
        MW[Middleware Pipeline]
        Auth[JWT Auth Middleware]
        RL[Rate Limiter]
    end

    subgraph Application["Application Layer (CQRS)"]
        CMD[Command Handlers]
        QRY[Query Handlers]
        VAL[FluentValidation]
        MED[MediatR Pipeline]
    end

    subgraph AI["AI Agent Layer"]
        RP[Resume Parser]
        RA[Resume Optimizer]
        JA[Job Ranker]
        SE[Skill Extractor]
        AC[ATS Checker]
        CL[Cover Letter Generator]
        IG[Interview Generator]
        LR[Learning Recommender]
    end

    subgraph Infrastructure["Infrastructure Layer"]
        EF[Entity Framework Core]
        Redis[(Redis Cache)]
        PG[(PostgreSQL + pgvector)]
        Blob[Azure Blob Storage]
        HF[Hangfire Jobs]
        Email[Email Service]
    end

    Client --> Gateway
    Gateway --> Application
    Application --> AI
    Application --> Infrastructure
    AI --> Infrastructure
```

### Clean Architecture Layers

```mermaid
graph LR
    subgraph Presentation["Presentation Layer"]
        Controllers[API Controllers]
        Filters[Action Filters]
        Middleware[Middleware]
    end

    subgraph App["Application Layer"]
        Commands[Commands + Handlers]
        Queries[Queries + Handlers]
        Validators[Validators]
        Mappings[AutoMapper Profiles]
        Interfaces[Service Interfaces]
    end

    subgraph Domain["Domain Layer"]
        Entities[Entities]
        ValueObjects[Value Objects]
        Enums[Enumerations]
        Events[Domain Events]
    end

    subgraph Infra["Infrastructure Layer"]
        DbContext[AppDbContext]
        Repos[Repositories]
        AIServices[AI Agent Implementations]
        BlobService[Blob Storage Service]
        CacheService[Redis Cache Service]
        EmailSvc[Email Service]
        HangfireSvc[Job Scheduler]
    end

    Presentation --> App
    App --> Domain
    Infra --> App
    Infra --> Domain
```

**Dependency Rule**: Dependencies point inward. Presentation depends on Application, Application depends on Domain. Infrastructure implements Application interfaces but depends on both Application and Domain.

### Request Flow

```mermaid
sequenceDiagram
    participant C as Angular Client
    participant A as API Controller
    participant M as MediatR
    participant V as FluentValidation
    participant H as Handler
    participant Cache as Redis
    participant DB as PostgreSQL
    participant AI as AI Agent
    participant BG as Hangfire

    C->>A: HTTP Request
    A->>M: Send Command/Query
    M->>V: Validate Request
    V-->>M: Validation Result
    alt Validation Failed
        M-->>A: ValidationException
        A-->>C: 400 Bad Request
    else Sync Operation
        M->>H: Execute Handler
        H->>Cache: Check Cache
        alt Cache Hit
            Cache-->>H: Cached Data
        else Cache Miss
            H->>DB: Query Database
            DB-->>H: Data
            H->>Cache: Store in Cache
        end
        H-->>M: Result
        M-->>A: Result
        A-->>C: 200 OK
    else Async AI Operation
        M->>H: Execute Handler
        H->>BG: Enqueue Job
        BG-->>H: Job ID
        H-->>M: Accepted + Job ID
        M-->>A: Result
        A-->>C: 202 Accepted
        BG->>AI: Process (background)
        AI-->>BG: Result
        BG->>DB: Store Result
        BG->>C: SignalR Notification
    end
```

## Components and Interfaces

### Frontend Components (Angular 20)

| Component | Responsibility | Key Dependencies |
|-----------|---------------|-----------------|
| `AuthModule` | Login, registration, OAuth flows, token management | Angular HttpClient, Router Guards |
| `DashboardComponent` | Overview metrics, health indicator, activity feed | Signals, Angular Material Cards |
| `ResumeModule` | Upload, version management, diff viewer | File upload, Monaco diff editor |
| `JobSearchModule` | Search interface, filters, results grid | Paginator, reactive forms |
| `ApplicationTrackerModule` | Kanban board, timeline, stage management | Angular CDK DragDrop |
| `CoverLetterModule` | Generation form, rich text editor, export | Quill/TipTap editor |
| `InterviewPrepModule` | Question generation, rubric display | Angular Material Expansion Panels |
| `AnalyticsModule` | Charts, metrics, skill gap visualization | Chart.js or ng2-charts |
| `NotificationModule` | In-app notification center, preferences | SignalR client, badges |
| `SettingsModule` | Profile, preferences, theme toggle | Reactive forms |

### Backend Services (ASP.NET Core 9)

#### API Controllers (Presentation Layer)

| Controller | Endpoints | Responsibility |
|-----------|-----------|---------------|
| `AuthController` | `/api/v1/auth/*` | Registration, login, OAuth, token refresh, password reset |
| `ResumesController` | `/api/v1/resumes/*` | Upload, versions, parsed data, comparison |
| `JobsController` | `/api/v1/jobs/*` | Search, bookmark, manual entry |
| `ApplicationsController` | `/api/v1/applications/*` | CRUD, stage transitions, notes |
| `CoverLettersController` | `/api/v1/cover-letters/*` | Generate, edit, export |
| `InterviewsController` | `/api/v1/interviews/*` | Generate questions, get rubrics |
| `AnalyticsController` | `/api/v1/analytics/*` | Metrics, skill gaps, learning paths |
| `NotificationsController` | `/api/v1/notifications/*` | List, mark read, preferences |
| `DashboardController` | `/api/v1/dashboard` | Aggregated dashboard data |
| `HealthController` | `/health`, `/health/ready` | Liveness and readiness probes |

#### AI Agent Interfaces (Application Layer)

```csharp
// Each AI agent implements a focused interface
public interface IResumeParserAgent
{
    Task<ParsedResume> ParseAsync(Stream fileStream, string fileName, CancellationToken ct);
}

public interface IResumeOptimizerAgent
{
    Task<OptimizationResult> OptimizeAsync(string resumeText, string jobDescription, CancellationToken ct);
}

public interface IATSCheckerAgent
{
    Task<ATSCheckResult> CheckAsync(string resumeText, string jobDescription, CancellationToken ct);
}

public interface IJobRankerAgent
{
    Task<JobRankingResult> RankAsync(UserProfile profile, JobListing job, CancellationToken ct);
    Task<IReadOnlyList<JobRankingResult>> RankBatchAsync(UserProfile profile, IEnumerable<JobListing> jobs, CancellationToken ct);
}

public interface ICoverLetterGeneratorAgent
{
    Task<CoverLetterResult> GenerateAsync(CoverLetterRequest request, CancellationToken ct);
}

public interface IInterviewGeneratorAgent
{
    Task<InterviewQuestionsResult> GenerateAsync(InterviewRequest request, CancellationToken ct);
}

public interface ISkillExtractorAgent
{
    Task<IReadOnlyList<string>> ExtractAsync(string text, CancellationToken ct);
}

public interface ILearningRecommenderAgent
{
    Task<LearningPathResult> RecommendAsync(IReadOnlyList<string> missingSkills, CancellationToken ct);
}
```

#### AI Agent Architecture

```mermaid
graph TB
    subgraph AgentBase["Base Agent Infrastructure"]
        Config[Agent Configuration]
        Retry[Retry Policy - Polly]
        TokenMgr[Token Budget Manager]
        PromptTpl[Prompt Templates]
    end

    subgraph Agents["AI Agents"]
        RP[Resume Parser Agent]
        RO[Resume Optimizer Agent]
        ATS[ATS Checker Agent]
        JR[Job Ranker Agent]
        CL[Cover Letter Generator]
        IG[Interview Generator]
        SE[Skill Extractor]
        LR[Learning Recommender]
    end

    subgraph OpenAI["OpenAI Services"]
        Chat[Chat Completions API]
        Embed[Embeddings API]
    end

    AgentBase --> Agents
    Agents --> OpenAI
    JR --> Embed
    RP --> Chat
    RO --> Chat
    ATS --> Chat
    CL --> Chat
    IG --> Chat
    SE --> Chat
    LR --> Chat
```

Each AI agent follows a common pattern:

1. **Prompt Construction**: Builds a structured prompt from templates with variable interpolation
2. **Token Budget Management**: Estimates input tokens and ensures the request fits within model limits
3. **API Call with Retry**: Calls OpenAI API with exponential backoff retry (3 attempts, using Polly)
4. **Response Parsing**: Extracts structured data from the LLM response (JSON mode where possible)
5. **Validation**: Validates the parsed response against expected schema before returning

#### Caching Strategy

| Data Type | Cache Location | TTL | Invalidation Trigger |
|-----------|---------------|-----|---------------------|
| User sessions | Redis | 30 min sliding | Logout, password change |
| Job search results | Redis | 15 min absolute | New search with different params |
| Computed analytics | Redis | 5 min absolute | Application stage change, new application |
| User profile data | Redis | 10 min sliding | Profile update |
| AI optimization results | PostgreSQL | Permanent | Manual deletion |
| Parsed resume data | PostgreSQL | Permanent | New version upload |
| Job rankings | Redis | 30 min absolute | Resume update, new job results |

**Cache Key Naming Convention**: `{service}:{userId}:{resource}:{identifier}`
- Example: `analytics:user123:metrics:monthly`
- Example: `jobs:user123:search:{queryHash}`

**Invalidation Pattern**: Write-through invalidation. On any write operation that affects cached data, the handler explicitly removes related cache entries before returning.

#### Security Architecture

```mermaid
graph TB
    subgraph Client["Client Security"]
        HTTPS[HTTPS Only]
        CSP[Content Security Policy]
        XSS[Output Sanitization]
    end

    subgraph Auth["Authentication Layer"]
        JWT[JWT Access Tokens - 15min]
        RT[Refresh Tokens - 7 days]
        OAuth[Google/GitHub OAuth]
        MFA[Account Lockout - 5 attempts]
    end

    subgraph API["API Security"]
        CORS[CORS Whitelist]
        RateLimit[Rate Limiting - 100/min user, 20/min anon]
        InputVal[Input Validation - FluentValidation]
        Param[Parameterized Queries - EF Core]
    end

    subgraph Data["Data Security"]
        HashPwd[bcrypt Password Hashing]
        Encrypt[Sensitive Data Encryption at Rest]
        Audit[Audit Logging]
        RBAC[Role-Based Access Control]
    end

    Client --> Auth
    Auth --> API
    API --> Data
```

**Security Measures**:
- JWT tokens signed with RS256 (asymmetric keys)
- Refresh tokens stored as hashed values in database
- All user input sanitized with HtmlSanitizer before storage
- Parameterized queries via EF Core prevent SQL injection
- CORS configured with explicit allowed origins
- Rate limiting with sliding window algorithm (100 req/min per user)
- Audit log captures auth events, data modifications, and authorization failures
- Password complexity enforced: 8+ chars, upper, lower, digit, special character

## Data Models

### Entity Relationship Diagram

```mermaid
erDiagram
    Users ||--o{ Resumes : owns
    Users ||--o{ Applications : creates
    Users ||--o{ CoverLetters : generates
    Users ||--o{ Notifications : receives
    Users ||--o{ ActivityLogs : generates
    Users ||--|| Settings : configures
    Users ||--o{ UserSkills : has

    Resumes ||--o{ ResumeVersions : versions
    ResumeVersions ||--o{ ParsedSkills : contains
    ResumeVersions ||--o{ WorkExperiences : contains
    ResumeVersions ||--o{ Educations : contains
    ResumeVersions ||--o{ Projects : contains
    ResumeVersions ||--o{ Certifications : contains

    Jobs ||--o{ Applications : references
    Jobs ||--o{ JobSkills : requires
    Jobs }o--|| Companies : postedBy

    Applications ||--o{ ApplicationStageHistory : tracks
    Applications ||--o{ ApplicationNotes : has
    Applications ||--o{ CoverLetters : linked

    InterviewSessions ||--o{ InterviewQuestions : contains
    InterviewSessions }o--|| Applications : prepares
```

### Database Schema

#### Core Tables

```sql
-- Users table
CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    email VARCHAR(255) NOT NULL UNIQUE,
    email_verified BOOLEAN NOT NULL DEFAULT FALSE,
    password_hash VARCHAR(512),
    full_name VARCHAR(200) NOT NULL,
    avatar_url VARCHAR(500),
    oauth_provider VARCHAR(50),
    oauth_provider_id VARCHAR(255),
    failed_login_attempts INT NOT NULL DEFAULT 0,
    lockout_end TIMESTAMPTZ,
    last_login_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_users_email ON users(email);
CREATE INDEX idx_users_oauth ON users(oauth_provider, oauth_provider_id);
```

```sql
-- Refresh tokens
CREATE TABLE refresh_tokens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_hash VARCHAR(512) NOT NULL,
    expires_at TIMESTAMPTZ NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    revoked_at TIMESTAMPTZ
);
CREATE INDEX idx_refresh_tokens_user ON refresh_tokens(user_id);
CREATE INDEX idx_refresh_tokens_hash ON refresh_tokens(token_hash);

-- Email verification tokens
CREATE TABLE email_verification_tokens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_hash VARCHAR(512) NOT NULL,
    expires_at TIMESTAMPTZ NOT NULL,
    used_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- Password reset tokens
CREATE TABLE password_reset_tokens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    token_hash VARCHAR(512) NOT NULL,
    expires_at TIMESTAMPTZ NOT NULL,
    used_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
```

```sql
-- Resumes and versions
CREATE TABLE resumes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    file_name VARCHAR(255) NOT NULL,
    blob_url VARCHAR(500) NOT NULL,
    file_size_bytes BIGINT NOT NULL,
    content_type VARCHAR(100) NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_resumes_user ON resumes(user_id);
CREATE INDEX idx_resumes_active ON resumes(user_id, is_active);
```

```sql
CREATE TABLE resume_versions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_id UUID NOT NULL REFERENCES resumes(id) ON DELETE CASCADE,
    version_number INT NOT NULL,
    raw_text TEXT,
    contact_info JSONB,
    ats_score INT,
    parsing_status VARCHAR(50) NOT NULL DEFAULT 'pending',
    failed_sections TEXT[],
    embedding vector(1536),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_resume_versions_resume ON resume_versions(resume_id, version_number DESC);
CREATE INDEX idx_resume_versions_embedding ON resume_versions USING ivfflat (embedding vector_cosine_ops);

CREATE TABLE parsed_skills (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_version_id UUID NOT NULL REFERENCES resume_versions(id) ON DELETE CASCADE,
    skill_name VARCHAR(200) NOT NULL,
    category VARCHAR(100),
    proficiency_level VARCHAR(50)
);
CREATE INDEX idx_parsed_skills_version ON parsed_skills(resume_version_id);

CREATE TABLE work_experiences (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_version_id UUID NOT NULL REFERENCES resume_versions(id) ON DELETE CASCADE,
    company_name VARCHAR(300) NOT NULL,
    role_title VARCHAR(300) NOT NULL,
    start_date DATE,
    end_date DATE,
    is_current BOOLEAN NOT NULL DEFAULT FALSE,
    description TEXT,
    sort_order INT NOT NULL DEFAULT 0
);
CREATE INDEX idx_work_exp_version ON work_experiences(resume_version_id);

CREATE TABLE educations (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_version_id UUID NOT NULL REFERENCES resume_versions(id) ON DELETE CASCADE,
    institution_name VARCHAR(300) NOT NULL,
    degree VARCHAR(200),
    field_of_study VARCHAR(200),
    start_date DATE,
    end_date DATE,
    sort_order INT NOT NULL DEFAULT 0
);

CREATE TABLE projects (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_version_id UUID NOT NULL REFERENCES resume_versions(id) ON DELETE CASCADE,
    project_name VARCHAR(300) NOT NULL,
    description TEXT,
    technologies TEXT[],
    urls TEXT[],
    sort_order INT NOT NULL DEFAULT 0
);

CREATE TABLE certifications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    resume_version_id UUID NOT NULL REFERENCES resume_versions(id) ON DELETE CASCADE,
    name VARCHAR(300) NOT NULL,
    issuer VARCHAR(300),
    issue_date DATE,
    expiry_date DATE,
    credential_url VARCHAR(500)
);
```

```sql
-- Jobs and companies
CREATE TABLE companies (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(300) NOT NULL,
    website VARCHAR(500),
    industry VARCHAR(200),
    logo_url VARCHAR(500),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_companies_name ON companies(name);

CREATE TABLE jobs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    external_id VARCHAR(500),
    source VARCHAR(100) NOT NULL,
    source_url VARCHAR(1000),
    title VARCHAR(500) NOT NULL,
    company_id UUID REFERENCES companies(id),
    company_name VARCHAR(300) NOT NULL,
    location VARCHAR(300),
    work_mode VARCHAR(50),
    job_type VARCHAR(50),
    experience_level VARCHAR(50),
    salary_min DECIMAL(12,2),
    salary_max DECIMAL(12,2),
    salary_currency VARCHAR(10),
    description TEXT NOT NULL,
    posted_at TIMESTAMPTZ,
    embedding vector(1536),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_jobs_source ON jobs(source, external_id);
CREATE INDEX idx_jobs_company ON jobs(company_id);
CREATE INDEX idx_jobs_posted ON jobs(posted_at DESC);
CREATE INDEX idx_jobs_embedding ON jobs USING ivfflat (embedding vector_cosine_ops);
CREATE INDEX idx_jobs_search ON jobs USING gin(to_tsvector('english', title || ' ' || description));

CREATE TABLE job_skills (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    job_id UUID NOT NULL REFERENCES jobs(id) ON DELETE CASCADE,
    skill_name VARCHAR(200) NOT NULL
);
CREATE INDEX idx_job_skills_job ON job_skills(job_id);
CREATE INDEX idx_job_skills_name ON job_skills(skill_name);

CREATE TABLE bookmarked_jobs (
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    job_id UUID NOT NULL REFERENCES jobs(id) ON DELETE CASCADE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (user_id, job_id)
);
```

```sql
-- Applications
CREATE TABLE applications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    job_id UUID REFERENCES jobs(id),
    company_name VARCHAR(300) NOT NULL,
    job_title VARCHAR(500) NOT NULL,
    current_stage VARCHAR(50) NOT NULL DEFAULT 'Wishlist',
    applied_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_applications_user ON applications(user_id);
CREATE INDEX idx_applications_stage ON applications(user_id, current_stage);
CREATE INDEX idx_applications_company ON applications(user_id, company_name);
CREATE INDEX idx_applications_created ON applications(user_id, created_at DESC);

CREATE TABLE application_stage_history (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    application_id UUID NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
    from_stage VARCHAR(50),
    to_stage VARCHAR(50) NOT NULL,
    transitioned_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_stage_history_app ON application_stage_history(application_id, transitioned_at);

CREATE TABLE application_notes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    application_id UUID NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
    content VARCHAR(2000) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_app_notes_app ON application_notes(application_id);
```

```sql
-- Cover letters
CREATE TABLE cover_letters (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    application_id UUID REFERENCES applications(id),
    job_description TEXT NOT NULL,
    tone VARCHAR(50) NOT NULL DEFAULT 'Professional',
    length_type VARCHAR(50) NOT NULL DEFAULT 'Short',
    generated_content TEXT NOT NULL,
    edited_content TEXT,
    company_name VARCHAR(300),
    role_title VARCHAR(500),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_cover_letters_user ON cover_letters(user_id);
CREATE INDEX idx_cover_letters_app ON cover_letters(application_id);
```

```sql
-- Interview preparation
CREATE TABLE interview_sessions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    application_id UUID REFERENCES applications(id),
    job_description TEXT NOT NULL,
    company_name VARCHAR(300),
    difficulty VARCHAR(50) NOT NULL DEFAULT 'Medium',
    question_count INT NOT NULL DEFAULT 10,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_interview_sessions_user ON interview_sessions(user_id);

CREATE TABLE interview_questions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    session_id UUID NOT NULL REFERENCES interview_sessions(id) ON DELETE CASCADE,
    question_type VARCHAR(50) NOT NULL,
    question_text TEXT NOT NULL,
    ideal_answer_outline JSONB NOT NULL,
    scoring_rubric JSONB NOT NULL,
    is_company_specific BOOLEAN NOT NULL DEFAULT FALSE,
    sort_order INT NOT NULL DEFAULT 0
);
CREATE INDEX idx_interview_questions_session ON interview_questions(session_id);

-- Notifications
CREATE TABLE notifications (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    type VARCHAR(100) NOT NULL,
    title VARCHAR(300) NOT NULL,
    message TEXT NOT NULL,
    data JSONB,
    is_read BOOLEAN NOT NULL DEFAULT FALSE,
    channel VARCHAR(50) NOT NULL DEFAULT 'in_app',
    delivery_status VARCHAR(50) NOT NULL DEFAULT 'pending',
    retry_count INT NOT NULL DEFAULT 0,
    scheduled_at TIMESTAMPTZ,
    delivered_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_notifications_user ON notifications(user_id, is_read, created_at DESC);
CREATE INDEX idx_notifications_scheduled ON notifications(scheduled_at) WHERE delivery_status = 'pending';
```

```sql
-- Activity logs and settings
CREATE TABLE activity_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    action VARCHAR(100) NOT NULL,
    resource_type VARCHAR(100) NOT NULL,
    resource_id UUID,
    resource_name VARCHAR(500),
    metadata JSONB,
    ip_address INET,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_activity_logs_user ON activity_logs(user_id, created_at DESC);
CREATE INDEX idx_activity_logs_audit ON activity_logs(action, created_at DESC);

CREATE TABLE settings (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE,
    theme VARCHAR(20) NOT NULL DEFAULT 'system',
    notification_interview_reminders BOOLEAN NOT NULL DEFAULT TRUE,
    notification_followup_reminders BOOLEAN NOT NULL DEFAULT TRUE,
    notification_resume_reminders BOOLEAN NOT NULL DEFAULT TRUE,
    notification_weekly_summary BOOLEAN NOT NULL DEFAULT TRUE,
    weekly_summary_day INT NOT NULL DEFAULT 1,
    weekly_summary_hour INT NOT NULL DEFAULT 9,
    timezone VARCHAR(100) NOT NULL DEFAULT 'UTC',
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
```

```sql
-- Skills master table for normalization
CREATE TABLE skills (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(200) NOT NULL UNIQUE,
    category VARCHAR(100),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
CREATE INDEX idx_skills_name ON skills(name);
CREATE INDEX idx_skills_category ON skills(category);

CREATE TABLE user_skills (
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    skill_id UUID NOT NULL REFERENCES skills(id),
    source VARCHAR(50) NOT NULL DEFAULT 'resume',
    PRIMARY KEY (user_id, skill_id)
);
```

### API Endpoint Design

#### Authentication Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/auth/register` | Register new user | No |
| POST | `/api/v1/auth/login` | Email/password login | No |
| POST | `/api/v1/auth/oauth/google` | Google OAuth callback | No |
| POST | `/api/v1/auth/oauth/github` | GitHub OAuth callback | No |
| POST | `/api/v1/auth/refresh` | Refresh access token | No |
| POST | `/api/v1/auth/forgot-password` | Request password reset | No |
| POST | `/api/v1/auth/reset-password` | Submit new password | No |
| GET | `/api/v1/auth/verify-email/{token}` | Verify email address | No |
| POST | `/api/v1/auth/logout` | Revoke refresh token | Yes |

#### Resume Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/resumes/upload` | Upload resume file | Yes |
| GET | `/api/v1/resumes` | List user's resumes | Yes |
| GET | `/api/v1/resumes/{id}` | Get resume details | Yes |
| GET | `/api/v1/resumes/{id}/versions` | List versions | Yes |
| GET | `/api/v1/resumes/{id}/versions/{version}` | Get specific version | Yes |
| GET | `/api/v1/resumes/{id}/compare?v1={n}&v2={m}` | Compare two versions | Yes |
| POST | `/api/v1/resumes/{id}/versions/{version}/restore` | Restore version | Yes |
| POST | `/api/v1/resumes/{id}/optimize` | Optimize against JD | Yes |
| GET | `/api/v1/resumes/{id}/ats-check` | ATS compatibility check | Yes |
| DELETE | `/api/v1/resumes/{id}` | Delete resume | Yes |

#### Job Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/jobs/search` | Search jobs with filters | Yes |
| POST | `/api/v1/jobs/manual` | Create from pasted JD | Yes |
| GET | `/api/v1/jobs/{id}` | Get job details | Yes |
| GET | `/api/v1/jobs/{id}/ranking` | Get ranking for user | Yes |
| POST | `/api/v1/jobs/{id}/bookmark` | Bookmark a job | Yes |
| DELETE | `/api/v1/jobs/{id}/bookmark` | Remove bookmark | Yes |
| GET | `/api/v1/jobs/bookmarks` | List bookmarked jobs | Yes |

#### Application Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/applications` | List with filters | Yes |
| POST | `/api/v1/applications` | Create application | Yes |
| GET | `/api/v1/applications/{id}` | Get details | Yes |
| PUT | `/api/v1/applications/{id}` | Update application | Yes |
| POST | `/api/v1/applications/{id}/transition` | Change stage | Yes |
| GET | `/api/v1/applications/{id}/timeline` | Stage history | Yes |
| POST | `/api/v1/applications/{id}/notes` | Add note | Yes |
| GET | `/api/v1/applications/{id}/notes` | List notes | Yes |
| DELETE | `/api/v1/applications/{id}` | Delete application | Yes |

#### Cover Letter Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/cover-letters/generate` | Generate cover letter | Yes |
| GET | `/api/v1/cover-letters` | List cover letters | Yes |
| GET | `/api/v1/cover-letters/{id}` | Get cover letter | Yes |
| PUT | `/api/v1/cover-letters/{id}` | Update edited content | Yes |
| GET | `/api/v1/cover-letters/{id}/export?format={pdf|docx}` | Export | Yes |
| DELETE | `/api/v1/cover-letters/{id}` | Delete cover letter | Yes |

#### Interview Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/v1/interviews/generate` | Generate questions | Yes |
| GET | `/api/v1/interviews` | List sessions | Yes |
| GET | `/api/v1/interviews/{id}` | Get session details | Yes |
| DELETE | `/api/v1/interviews/{id}` | Delete session | Yes |

#### Analytics Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/analytics/overview` | Key metrics | Yes |
| GET | `/api/v1/analytics/trends?period={months}` | Trend data | Yes |
| GET | `/api/v1/analytics/companies` | Per-company stats | Yes |
| GET | `/api/v1/analytics/skill-gaps` | Skill gap analysis | Yes |
| GET | `/api/v1/analytics/learning-path` | Learning recommendations | Yes |
| GET | `/api/v1/analytics/rejections` | Rejection patterns | Yes |

#### Dashboard Endpoint

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/dashboard` | Aggregated dashboard data | Yes |

#### Notification Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/v1/notifications` | List notifications | Yes |
| POST | `/api/v1/notifications/{id}/read` | Mark as read | Yes |
| POST | `/api/v1/notifications/read-all` | Mark all as read | Yes |
| GET | `/api/v1/notifications/preferences` | Get preferences | Yes |
| PUT | `/api/v1/notifications/preferences` | Update preferences | Yes |

#### Standard Response Formats

**Success Response:**
```json
{
  "data": { ... },
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalItems": 150,
    "totalPages": 8
  }
}
```

**Error Response:**
```json
{
  "status": 400,
  "error": "ValidationError",
  "message": "One or more validation errors occurred.",
  "details": [
    { "field": "email", "message": "Email is already in use." }
  ]
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system—essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Password Complexity Validation

*For any* string input, the password validator SHALL accept the input if and only if it contains at least 8 characters, at least one uppercase letter, at least one lowercase letter, at least one digit, and at least one special character.

**Validates: Requirements 1.13**

### Property 2: Invalid Token Rejection

*For any* refresh token that is malformed, expired, or revoked, the auth service SHALL return HTTP 401 and refuse to issue a new access token.

**Validates: Requirements 1.12**

### Property 3: Account Lockout After Failed Attempts

*For any* user account and any sequence of N consecutive failed login attempts within a 10-minute window where N > 5, the account SHALL be locked and subsequent valid login attempts SHALL be rejected until the lockout period expires.

**Validates: Requirements 1.14**

### Property 4: Verification Token Expiry

*For any* email verification token with an age greater than 24 hours, verification SHALL be rejected regardless of whether the token is otherwise valid.

**Validates: Requirements 1.4**

### Property 5: File Upload Validation

*For any* uploaded file, the storage service SHALL reject it if the content type is not in {application/pdf, application/vnd.openxmlformats-officedocument.wordprocessingml.document} OR if the file size exceeds 10 MB, and SHALL accept it otherwise.

**Validates: Requirements 2.7, 2.8**

### Property 6: Skill Normalization and Deduplication

*For any* list of raw skill strings extracted from a resume, the normalization function SHALL produce a list where: all entries are case-normalized (lowercase), no two entries are identical, and the total count does not exceed 200.

**Validates: Requirements 2.3**

### Property 7: Resume Version Sequence Integrity

*For any* user who uploads N resumes sequentially, the resulting version numbers SHALL form a strictly increasing sequence from 1 to N with no gaps.

**Validates: Requirements 2.9**

### Property 8: AI Input Minimum Length Validation

*For any* optimization or ATS check request, the system SHALL reject the request if the job description contains fewer than 50 characters OR the resume text contains fewer than 100 characters.

**Validates: Requirements 3.8, 3.9**

### Property 9: Computed Scores Range

*For any* score computed by the system (Match_Score, ATS_Score, or Job Relevance Score), the value SHALL be an integer in the range [0, 100] inclusive.

**Validates: Requirements 3.1, 3.2, 5.1**

### Property 10: Job Deduplication Correctness

*For any* list of job listings, after deduplication, no two remaining listings SHALL share the same tuple of (lowercase title, lowercase company name, lowercase location). When duplicates exist, the listing retained SHALL be from the source with the most non-null data fields.

**Validates: Requirements 4.3**

### Property 11: Pagination Bounds

*For any* pagination request with page size P, the actual page size used SHALL be min(P, 100) and at least 1. For any result set of size N with effective page size S, the total pages SHALL equal ceil(N/S).

**Validates: Requirements 4.6**

### Property 12: Job Filter Correctness

*For any* set of filter parameters (job type, experience level, salary range, work mode, date posted) and any list of jobs, all jobs in the filtered result SHALL satisfy every active filter condition, and no job satisfying all conditions SHALL be excluded.

**Validates: Requirements 4.7**

### Property 13: Job Ranking Sort Order

*For any* list of ranked jobs returned by default sorting, the relevance scores SHALL appear in non-increasing order (each score is greater than or equal to the next).

**Validates: Requirements 5.7**

### Property 14: Ranking Output Structure Constraints

*For any* job ranking result, matching_skills count SHALL be at most 10, missing_skills count SHALL be at most 10, pros count SHALL be at most 3, and cons count SHALL be at most 3.

**Validates: Requirements 5.3**

### Property 15: Cover Letter Content Requirements

*For any* generated cover letter given a resume and job description where the company name and role title are identifiable, the cover letter text SHALL contain the company name, the role title, and reference at least 2 skills or experiences present in the resume.

**Validates: Requirements 6.5, 6.6**

### Property 16: Interview Question Count and Type Validity

*For any* interview generation request with question_count N where 5 ≤ N ≤ 20, the result SHALL contain exactly N questions, and each question's type SHALL be one of {Behavioral, Technical, Coding, SystemDesign}. For any N < 5 or N > 20, the request SHALL be rejected.

**Validates: Requirements 7.2, 7.6, 7.7**

### Property 17: Interview Question Structure

*For any* generated interview question, the ideal_answer_outline SHALL contain between 3 and 6 key points, and the scoring_rubric SHALL contain between 2 and 5 evaluation criteria.

**Validates: Requirements 7.4, 7.5**

### Property 18: Company Context in Interview Questions

*For any* interview generation request that includes a company name, the result SHALL contain at least one question marked as company-specific per question type. *For any* request without a company name, no questions SHALL be marked as company-specific.

**Validates: Requirements 7.8, 7.9**

### Property 19: Application Stage Transition Rules

*For any* application in stage A and any target stage B where A ≠ B, the transition SHALL succeed and be recorded. *For any* application in stage A with target stage A, the transition SHALL be rejected with an error.

**Validates: Requirements 8.2, 8.4**

### Property 20: Application Stage History Integrity

*For any* application with stage transitions, the stage history SHALL contain one entry per transition, each with correct from_stage, to_stage, and timestamp, and the entries SHALL be in chronological order.

**Validates: Requirements 8.3, 8.5**

### Property 21: Application Note Length Validation

*For any* note text with character count greater than 2000, note creation SHALL be rejected. *For any* note text with character count in [1, 2000], note creation SHALL succeed.

**Validates: Requirements 8.6**

### Property 22: Kanban Board Partitioning

*For any* set of applications belonging to a user, the Kanban board view SHALL group each application into exactly one column matching its current_stage, with every application appearing exactly once across all columns.

**Validates: Requirements 8.8**

### Property 23: Analytics Computation Correctness

*For any* set of applications with known stage distributions, interview_rate SHALL equal (count of applications that reached Interview stage) / (total applications), and offer_rate SHALL equal (count reaching Offer stage) / (count reaching Interview stage). When a denominator is zero, the metric SHALL be reported as "N/A".

**Validates: Requirements 9.1, 9.3**

### Property 24: Skill Gap Analysis

*For any* user skill set and set of job requirement skill sets from applied jobs, the skill gaps SHALL be exactly the set of skills appearing in job requirements but not in the user's skills, ranked by frequency of appearance across all applied jobs.

**Validates: Requirements 9.6**

## Error Handling

### Error Handling Strategy

The system uses a layered error handling approach:

| Layer | Strategy | Example |
|-------|----------|---------|
| **Domain** | Throw domain exceptions with business context | `DuplicateEmailException`, `InvalidStageTransitionException` |
| **Application** | FluentValidation rejects invalid commands/queries before handler execution | Field-level validation errors |
| **Infrastructure** | Catch and wrap infrastructure failures | Database timeout → ServiceUnavailableException |
| **AI Agents** | Retry with exponential backoff (Polly), fallback to error result | OpenAI rate limit → retry 3x → timeout error |
| **Presentation** | Global exception middleware maps exceptions to HTTP responses | Domain exception → 400, Not found → 404, Unhandled → 500 |

### Exception Hierarchy

```
ApplicationException (base)
├── ValidationException (400)
│   ├── InvalidPasswordException
│   ├── InvalidFileTypeException
│   └── InputTooShortException
├── BusinessRuleException (409/422)
│   ├── DuplicateEmailException
│   ├── AccountLockedException
│   ├── InvalidStageTransitionException
│   └── VersionLimitExceededException
├── NotFoundException (404)
│   ├── UserNotFoundException
│   ├── ResumeNotFoundException
│   └── ApplicationNotFoundException
├── AuthenticationException (401)
│   ├── InvalidCredentialsException
│   ├── TokenExpiredException
│   └── InvalidRefreshTokenException
├── AuthorizationException (403)
│   └── InsufficientPermissionsException
└── ExternalServiceException (502/503)
    ├── AIServiceTimeoutException
    ├── JobSourceUnavailableException
    └── BlobStorageException
```

### Retry and Circuit Breaker Policies

| Service | Retry Count | Backoff | Circuit Breaker |
|---------|-------------|---------|-----------------|
| OpenAI API | 3 | Exponential (1s, 2s, 4s) | Open after 5 failures in 30s, half-open after 60s |
| Job Source APIs | 2 | Linear (2s, 4s) | Open after 3 failures in 60s, half-open after 120s |
| Azure Blob Storage | 3 | Exponential (500ms, 1s, 2s) | Open after 5 failures in 30s |
| Email Service | 3 | Fixed (5min interval) | No circuit breaker |
| Redis | 1 | None | Fallback to database |

### Background Job Error Handling (Hangfire)

- Failed AI processing jobs retry 3 times with increasing delays
- After all retries exhausted: mark resource as "failed", notify user via in-app notification
- Dead letter queue for manual inspection of persistent failures
- Automatic cleanup of completed jobs after 7 days

## Testing Strategy

### Testing Pyramid

```
         ╱╲
        ╱  ╲        E2E Tests (Playwright)
       ╱────╲       - Critical user flows
      ╱      ╲      - Cross-browser/device
     ╱────────╲     Integration Tests
    ╱          ╲    - API endpoint tests
   ╱────────────╲   - Database + cache tests
  ╱              ╲  - AI agent tests (mocked OpenAI)
 ╱────────────────╲ Unit + Property Tests
╱                  ╲ - Business logic
╱                    ╲- Validators, transformations
╱──────────────────────╲- Domain rules
```

### Unit Tests (xUnit)

- **Scope**: Domain entities, value objects, validators, pure business logic
- **Framework**: xUnit with FluentAssertions
- **Mocking**: NSubstitute for interface mocking
- **Coverage Target**: 80% line coverage for Application and Domain layers

### Property-Based Tests (FsCheck with xUnit)

- **Library**: FsCheck.Xunit (property-based testing for .NET)
- **Minimum iterations**: 100 per property test
- **Scope**: All 24 correctness properties defined above
- **Tag format**: `[Property("Feature: ai-job-copilot, Property {N}: {title}")]`

Each property test MUST:
1. Use a single `[Property]` attribute with 100+ max test cases
2. Generate arbitrary valid inputs using FsCheck generators
3. Assert the universal property holds for all generated inputs
4. Reference the design document property number in a comment

Example structure:
```csharp
[Property(MaxTest = 100)]
public Property PasswordValidator_AcceptsOnlyComplexPasswords(NonEmptyString input)
{
    // Feature: ai-job-copilot, Property 1: Password Complexity Validation
    var result = PasswordValidator.Validate(input.Get);
    var meetsRequirements = /* check all complexity rules */;
    return (result.IsValid == meetsRequirements).ToProperty();
}
```

### Integration Tests

- **Framework**: xUnit with WebApplicationFactory (ASP.NET Core test server)
- **Database**: Testcontainers for PostgreSQL (isolated per test class)
- **Cache**: Testcontainers for Redis
- **AI Agents**: Mocked OpenAI responses using WireMock
- **Scope**: Full request pipeline, database operations, cache behavior, API contracts

### E2E Tests (Playwright)

- **Framework**: Playwright for .NET (or Angular Playwright setup)
- **Scope**: Critical user flows:
  - Registration → email verification → login
  - Resume upload → parsing complete → view parsed data
  - Job search → bookmark → create application → transition stages
  - Generate cover letter → edit → export
  - Generate interview questions → view rubrics
- **Environments**: Run against staging before production deployment
- **Browsers**: Chromium, Firefox, WebKit

### Frontend Tests (Angular Testing)

- **Unit Tests**: Jasmine/Karma for services, pipes, and component logic
- **Component Tests**: Angular TestBed with shallow rendering
- **Integration Tests**: HttpClientTestingModule for service-API integration
- **Accessibility Tests**: axe-core integration in component tests

### Test Data Strategy

- **Factories**: Each entity has a test factory producing valid instances with randomized data
- **Seeding**: Integration tests use a shared seed script for reference data (skills, companies)
- **Isolation**: Each test class gets its own database schema via Testcontainers
- **Cleanup**: Automatic cleanup after test suite completion

### CI/CD Test Execution

```
Pipeline Stage Order:
1. Lint (ESLint + dotnet format)
2. Unit Tests + Property Tests (parallel)
3. Integration Tests (sequential, with Testcontainers)
4. Build Docker Images
5. E2E Tests (against Docker Compose stack)
6. Deploy (if all green)
```

Property tests run as part of the unit test stage. If any property fails, the pipeline halts. The failing counterexample from FsCheck is reported in the test output for debugging.
