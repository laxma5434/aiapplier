# Implementation Plan: AI Job Copilot

## Overview

This implementation plan follows a phased approach to build the AI Job Copilot SaaS application. The architecture uses Clean Architecture with CQRS (ASP.NET Core 9 backend) and Angular 20 with Signals (frontend). Each phase builds incrementally on prior work, with property-based tests validating correctness properties from the design document.

## Tasks

- [x] 1. Phase 1: Architecture, Folder Structure, Dependencies, and Database
  - [x] 1.1 Create backend solution structure with Clean Architecture layers
    - Create ASP.NET Core 9 solution with projects: Domain, Application, Infrastructure, WebAPI
    - Add NuGet packages: MediatR, FluentValidation, AutoMapper, EF Core, Npgsql, StackExchange.Redis, Hangfire, Polly, FsCheck.Xunit, FluentAssertions, NSubstitute
    - Configure project references following Clean Architecture dependency rule
    - _Requirements: 13.1, 14.1_

  - [x] 1.2 Create Angular 20 frontend project structure
    - Initialize Angular 20 workspace with standalone components
    - Install Angular Material, Tailwind CSS, RxJS, ng2-charts, SignalR client
    - Configure routing modules for all feature areas
    - Set up environment files for dev/staging/production
    - _Requirements: 12.1, 12.2, 14.3_

  - [x] 1.3 Configure Docker and Docker Compose for local development
    - Create Dockerfile for backend (ASP.NET Core 9)
    - Create Dockerfile for frontend (Angular with nginx)
    - Create docker-compose.yml with PostgreSQL (pgvector), Redis, backend, and frontend services
    - Add health check configurations for all services
    - _Requirements: 14.1, 14.2, 14.6_

  - [x] 1.4 Create database schema with EF Core migrations
    - Define all entity classes in Domain layer matching the database schema design
    - Create AppDbContext with entity configurations and indexes
    - Generate initial EF Core migration for all tables
    - Enable pgvector extension for embedding columns
    - _Requirements: 15.1, 15.2_

  - [x] 1.5 Implement shared infrastructure: error handling, logging, and middleware
    - Create exception hierarchy (ValidationException, BusinessRuleException, NotFoundException, etc.)
    - Implement global exception handling middleware mapping exceptions to standard error responses
    - Configure structured JSON logging with correlation IDs
    - Implement rate limiting middleware (100/min authenticated, 20/min anonymous)
    - _Requirements: 13.3, 13.5, 14.7_

  - [x] 1.6 Configure Redis caching infrastructure
    - Implement ICacheService interface with get/set/remove operations
    - Configure Redis connection with fallback to database on cache unavailability
    - Implement cache key naming convention: {service}:{userId}:{resource}:{identifier}
    - _Requirements: 15.3, 15.4, 15.7_

  - [x] 1.7 Configure MediatR pipeline with validation behavior
    - Register MediatR with assembly scanning
    - Implement ValidationBehavior pipeline using FluentValidation
    - Configure AutoMapper profiles assembly scanning
    - _Requirements: 13.6_

- [ ] 2. Phase 2: Authentication
  - [~] 2.1 Implement user registration with email verification
    - Create RegisterCommand with FluentValidation (email, password complexity, name)
    - Implement RegisterCommandHandler: create user, hash password with bcrypt, send verification email
    - Create VerifyEmailCommand and handler with 24-hour token expiry
    - Implement email verification token generation and storage
    - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.13_

  - [ ]* 2.2 Write property test for password complexity validation
    - **Property 1: Password Complexity Validation**
    - Use FsCheck to generate arbitrary strings and verify the validator accepts if and only if all complexity rules are met
    - **Validates: Requirements 1.13**

  - [~] 2.3 Implement JWT login and token management
    - Create LoginCommand with credential validation
    - Implement JWT access token generation (RS256, 15-min expiry)
    - Implement refresh token generation (7-day expiry, stored hashed)
    - Create RefreshTokenCommand and handler
    - Implement token revocation on logout
    - _Requirements: 1.5, 1.11, 1.12_

  - [ ]* 2.4 Write property test for invalid token rejection
    - **Property 2: Invalid Token Rejection**
    - Generate malformed, expired, and revoked refresh tokens; verify all return 401
    - **Validates: Requirements 1.12**

  - [~] 2.5 Implement account lockout mechanism
    - Track failed login attempts per account with 10-minute sliding window
    - Lock account for 15 minutes after 5+ failed attempts
    - Send lockout notification email
    - _Requirements: 1.14_

  - [ ]* 2.6 Write property test for account lockout after failed attempts
    - **Property 3: Account Lockout After Failed Attempts**
    - Generate sequences of N failed login attempts; verify lockout triggers when N > 5 within 10 minutes
    - **Validates: Requirements 1.14**

  - [ ]* 2.7 Write property test for verification token expiry
    - **Property 4: Verification Token Expiry**
    - Generate tokens with various ages; verify tokens older than 24 hours are always rejected
    - **Validates: Requirements 1.4**

  - [~] 2.8 Implement OAuth providers (Google and GitHub)
    - Create GoogleOAuthCommand and handler for token exchange and account linking
    - Create GitHubOAuthCommand and handler for token exchange and account linking
    - Handle new user creation and existing account linking for both providers
    - _Requirements: 1.6, 1.7_

  - [~] 2.9 Implement password reset flow
    - Create ForgotPasswordCommand: generate reset token (1-hour expiry), send email
    - Return generic success message regardless of email existence
    - Create ResetPasswordCommand: validate token, update password hash, revoke all refresh tokens
    - _Requirements: 1.8, 1.9, 1.10_

  - [~] 2.10 Implement Angular auth module (login, register, OAuth, guards)
    - Create auth service with token storage and refresh logic
    - Implement login, register, forgot-password, and reset-password pages
    - Add OAuth buttons for Google and GitHub
    - Create AuthGuard and HTTP interceptor for JWT injection and token refresh
    - _Requirements: 1.1, 1.5, 1.6, 1.7, 1.8_

- [~] 3. Checkpoint - Ensure authentication tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 4. Phase 3: Resume Module
  - [~] 4.1 Implement resume upload with Azure Blob Storage
    - Create UploadResumeCommand with file validation (PDF/DOCX only, max 10 MB)
    - Implement Azure Blob Storage service for file upload and retrieval
    - Create resume entity and version tracking in database
    - Auto-assign incrementing version numbers per user
    - _Requirements: 2.1, 2.7, 2.8, 2.9_

  - [ ]* 4.2 Write property test for file upload validation
    - **Property 5: File Upload Validation**
    - Generate files with various content types and sizes; verify acceptance/rejection rules
    - **Validates: Requirements 2.7, 2.8**

  - [ ]* 4.3 Write property test for resume version sequence integrity
    - **Property 7: Resume Version Sequence Integrity**
    - Simulate N sequential uploads for a user; verify version numbers form 1..N with no gaps
    - **Validates: Requirements 2.9**

  - [~] 4.4 Implement Resume Parser AI agent
    - Create IResumeParserAgent implementation with OpenAI API integration
    - Implement prompt templates for structured data extraction (contact, skills, experience, education, projects, certifications)
    - Add Polly retry policy (3 attempts, exponential backoff)
    - Implement Hangfire background job for async parsing with SignalR notification on completion
    - Handle partial parsing failures: store successful sections, mark failed ones
    - _Requirements: 2.2, 2.3, 2.4, 2.5, 2.6, 2.11, 2.12_

  - [ ]* 4.5 Write property test for skill normalization and deduplication
    - **Property 6: Skill Normalization and Deduplication**
    - Generate lists of raw skill strings; verify output is lowercase, deduplicated, and ≤200 entries
    - **Validates: Requirements 2.3**

  - [~] 4.6 Implement resume version management API
    - Create endpoints: list versions, get specific version, compare two versions, restore version
    - Implement version comparison logic (diff of parsed sections)
    - Enforce 50-version limit per resume
    - _Requirements: 2.10_

  - [~] 4.7 Implement Angular resume module
    - Create resume upload component with drag-and-drop and file picker
    - Implement resume list view with version history
    - Create version comparison (diff) viewer component
    - Display parsed resume data in structured sections
    - Show parsing status with progress indicator and error notifications
    - _Requirements: 2.1, 2.9, 2.10, 2.11_

- [~] 5. Checkpoint - Ensure resume module tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 6. Phase 4: AI Integration (Resume Optimization and ATS Checking)
  - [~] 6.1 Implement Resume Optimizer AI agent
    - Create IResumeOptimizerAgent implementation with OpenAI Chat Completions API
    - Implement prompt templates for: Match_Score computation, missing keyword identification (up to 20), improvement suggestions (1-5 per section), and rewritten resume generation
    - Add truth verification: ensure rewritten resume only contains original content
    - Implement 30-second timeout with retry policy
    - _Requirements: 3.1, 3.3, 3.4, 3.5, 3.6, 3.10, 3.11_

  - [~] 6.2 Implement ATS Checker AI agent
    - Create IATSCheckerAgent implementation evaluating keyword density, formatting compatibility, and section structure
    - Compute ATS_Score (0-100) based on multiple factors
    - _Requirements: 3.2_

  - [ ]* 6.3 Write property test for AI input minimum length validation
    - **Property 8: AI Input Minimum Length Validation**
    - Generate job descriptions and resume texts of varying lengths; verify rejection when JD < 50 chars or resume < 100 chars
    - **Validates: Requirements 3.8, 3.9**

  - [ ]* 6.4 Write property test for computed scores range
    - **Property 9: Computed Scores Range**
    - For any computed score (Match_Score, ATS_Score), verify value is always in [0, 100] inclusive
    - **Validates: Requirements 3.1, 3.2, 5.1**

  - [~] 6.5 Implement optimization and ATS check API endpoints
    - Create OptimizeResumeCommand with input validation (JD ≥ 50 chars, resume ≥ 100 chars)
    - Create ATSCheckQuery with same input validation
    - Implement Hangfire background jobs for async processing
    - Store optimization results in database and notify via SignalR
    - _Requirements: 3.1, 3.2, 3.8, 3.9, 3.10_

  - [~] 6.6 Implement Angular resume optimization UI
    - Create optimization request form (paste JD, select resume)
    - Display Match_Score and ATS_Score with visual gauges
    - Show missing keywords list and improvement suggestions
    - Implement diff viewer for original vs. rewritten resume comparison
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.7_

- [ ] 7. Phase 5: Job Search and Ranking
  - [~] 7.1 Implement Job Search Engine backend
    - Create job source adapter interfaces and implementations for multiple sources
    - Implement deduplication logic (case-insensitive title + company + location matching)
    - Create SearchJobsQuery with pagination, filtering, and sorting
    - Implement full-text search with PostgreSQL GIN indexes
    - Handle source unavailability gracefully (return partial results with warnings)
    - _Requirements: 4.1, 4.2, 4.3, 4.6, 4.7, 4.8, 4.9_

  - [ ]* 7.2 Write property test for job deduplication correctness
    - **Property 10: Job Deduplication Correctness**
    - Generate lists of job listings with duplicates; verify no duplicates remain after deduplication and retained listing has most data fields
    - **Validates: Requirements 4.3**

  - [ ]* 7.3 Write property test for pagination bounds
    - **Property 11: Pagination Bounds**
    - Generate page size and result set size; verify effective page size is min(P, 100) and ≥1, total pages equals ceil(N/S)
    - **Validates: Requirements 4.6**

  - [ ]* 7.4 Write property test for job filter correctness
    - **Property 12: Job Filter Correctness**
    - Generate filter parameters and job lists; verify all returned jobs satisfy all active filters and no valid jobs are excluded
    - **Validates: Requirements 4.7**

  - [~] 7.5 Implement manual job entry and bookmarking
    - Create AddManualJobCommand: parse pasted JD (50-10,000 chars) into job entry
    - Implement bookmark endpoints (add, remove, list)
    - _Requirements: 4.4, 4.5_

  - [~] 7.6 Implement Job Ranker AI agent with embeddings
    - Create IJobRankerAgent implementation using OpenAI Embeddings API
    - Generate and store resume embeddings (vector(1536)) in pgvector
    - Compute relevance scores via cosine similarity between resume and job embeddings
    - Generate ranking details: matching skills (≤10), missing skills (≤10), pros (≤3), cons (≤3)
    - Implement salary estimation logic based on job title, location, and experience level
    - Support batch ranking for multiple jobs
    - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.7_

  - [ ]* 7.7 Write property test for job ranking sort order
    - **Property 13: Job Ranking Sort Order**
    - Generate ranked job lists; verify relevance scores are in non-increasing order
    - **Validates: Requirements 5.7**

  - [ ]* 7.8 Write property test for ranking output structure constraints
    - **Property 14: Ranking Output Structure Constraints**
    - For any ranking result, verify matching_skills ≤ 10, missing_skills ≤ 10, pros ≤ 3, cons ≤ 3
    - **Validates: Requirements 5.3**

  - [~] 7.9 Implement Learning Recommender AI agent
    - Create ILearningRecommenderAgent implementation
    - Generate learning resources (courses, tutorials, certifications) for missing skills
    - Suggest up to 3 resources per missing skill
    - _Requirements: 5.6_

  - [~] 7.10 Implement Angular job search module
    - Create job search page with filters (type, experience, salary, work mode, date posted)
    - Implement paginated results grid with relevance score badges
    - Create job detail view with ranking breakdown (matching/missing skills, pros/cons)
    - Implement bookmark toggle and saved jobs list
    - Display learning resources for missing skills
    - _Requirements: 4.1, 4.6, 4.7, 5.1, 5.3, 5.6_

- [~] 8. Checkpoint - Ensure job search and ranking tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 9. Phase 6: Cover Letter and Interview Preparation
  - [~] 9.1 Implement Cover Letter Generator AI agent
    - Create ICoverLetterGeneratorAgent implementation with OpenAI Chat Completions API
    - Support tones: Professional, Friendly, Startup, Enterprise
    - Support lengths: Short (150-250 words), Long (400-600 words)
    - Reference at least 2 resume skills/experiences relevant to the JD
    - Address to company name and role title (use placeholders if unidentifiable)
    - Default to Professional tone and Short length if not specified
    - _Requirements: 6.1, 6.2, 6.3, 6.5, 6.6, 6.8, 6.9, 6.10_

  - [ ]* 9.2 Write property test for cover letter content requirements
    - **Property 15: Cover Letter Content Requirements**
    - For generated cover letters with identifiable company and role, verify text contains company name, role title, and references ≥2 skills from resume
    - **Validates: Requirements 6.5, 6.6**

  - [~] 9.3 Implement cover letter API endpoints
    - Create GenerateCoverLetterCommand with validation (resume and JD required)
    - Create CRUD endpoints: list, get, update edited content, export (PDF/DOCX), delete
    - Link generated cover letters to applications
    - _Requirements: 6.1, 6.4, 6.7, 6.8_

  - [~] 9.4 Implement Angular cover letter module
    - Create generation form with tone and length selectors
    - Implement rich text editor (bold, italic, underline, paragraphs) for editing generated content
    - Add export functionality (PDF/DOCX download)
    - Display cover letter history list
    - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.7_

  - [~] 9.5 Implement Interview Generator AI agent
    - Create IInterviewGeneratorAgent implementation with OpenAI Chat Completions API
    - Support question types: Behavioral, Technical, Coding, System Design
    - Support difficulty levels: Easy, Medium, Hard (default: Medium)
    - Generate 5-20 questions per request (reject out-of-range requests)
    - Provide ideal answer outline (3-6 key points) per question
    - Provide scoring rubric (2-5 criteria, rated 1-5) per question
    - Include company-specific questions when company name is provided
    - _Requirements: 7.1, 7.2, 7.3, 7.4, 7.5, 7.6, 7.7, 7.8, 7.9_

  - [ ]* 9.6 Write property test for interview question count and type validity
    - **Property 16: Interview Question Count and Type Validity**
    - Generate question_count values; verify exactly N questions returned for 5 ≤ N ≤ 20, rejection for N outside range, and each type is valid
    - **Validates: Requirements 7.2, 7.6, 7.7**

  - [ ]* 9.7 Write property test for interview question structure
    - **Property 17: Interview Question Structure**
    - For any generated question, verify ideal_answer_outline has 3-6 points and scoring_rubric has 2-5 criteria
    - **Validates: Requirements 7.4, 7.5**

  - [ ]* 9.8 Write property test for company context in interview questions
    - **Property 18: Company Context in Interview Questions**
    - When company name is provided, verify at least one company-specific question per type; when absent, verify no company-specific questions
    - **Validates: Requirements 7.8, 7.9**

  - [~] 9.9 Implement interview preparation API endpoints
    - Create GenerateInterviewQuestionsCommand with validation (question count 5-20)
    - Create CRUD endpoints: list sessions, get session details, delete session
    - _Requirements: 7.1, 7.6, 7.7_

  - [~] 9.10 Implement Angular interview preparation module
    - Create interview generation form with difficulty and question count controls
    - Display generated questions grouped by type
    - Show ideal answer outlines and scoring rubrics in expandable panels
    - Indicate company-specific questions with visual badge
    - _Requirements: 7.1, 7.2, 7.4, 7.5, 7.8_

- [~] 10. Checkpoint - Ensure cover letter and interview tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [~] 11. Phase 7: Application Tracker and Analytics
  - [~] 11.1 Implement Application Tracker backend
    - Create application CRUD commands/queries with FluentValidation
    - Implement stage transition logic (any stage to any other, reject same-stage)
    - Record stage history with timestamps on every transition
    - Implement application notes (create, list, max 2000 chars per note)
    - Implement filtering by stage, company, date range, and job title
    - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7_

  - [ ]* 11.2 Write property test for application stage transition rules
    - **Property 19: Application Stage Transition Rules**
    - For any application in stage A, verify transition to any B ≠ A succeeds and transition to A is rejected
    - **Validates: Requirements 8.2, 8.4**

  - [ ]* 11.3 Write property test for application stage history integrity
    - **Property 20: Application Stage History Integrity**
    - For any sequence of transitions, verify history has one entry per transition with correct from/to/timestamp in chronological order
    - **Validates: Requirements 8.3, 8.5**

  - [ ]* 11.4 Write property test for application note length validation
    - **Property 21: Application Note Length Validation**
    - Generate note texts of various lengths; verify rejection for >2000 chars and acceptance for 1-2000 chars
    - **Validates: Requirements 8.6**

  - [ ]* 11.5 Write property test for Kanban board partitioning
    - **Property 22: Kanban Board Partitioning**
    - For any set of applications, verify each appears in exactly one Kanban column matching its current_stage
    - **Validates: Requirements 8.8**

  - [~] 11.6 Implement Angular application tracker module
    - Create Kanban board view with Angular CDK DragDrop for stage transitions
    - Implement application detail view with timeline of stage history
    - Create notes component (add, view notes per application)
    - Implement filter controls (stage, company, date range, job title)
    - _Requirements: 8.2, 8.5, 8.6, 8.7, 8.8_

  - [~] 11.7 Implement Analytics Engine backend
    - Compute application metrics: applications per month, interview rate, offer rate, resume success rate
    - Implement company-level statistics: applications count, response rate, avg time-to-response
    - Implement rejection pattern analysis (triggers at 3+ rejections, 30% threshold)
    - Implement skill gap analysis comparing user skills vs. applied job requirements
    - Cache analytics results in Redis (5-minute TTL)
    - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5, 9.6, 9.9_

  - [ ]* 11.8 Write property test for analytics computation correctness
    - **Property 23: Analytics Computation Correctness**
    - For any set of applications with known stage distributions, verify interview_rate and offer_rate calculations; verify "N/A" when denominator is zero
    - **Validates: Requirements 9.1, 9.3**

  - [ ]* 11.9 Write property test for skill gap analysis
    - **Property 24: Skill Gap Analysis**
    - For any user skill set and set of job requirement skill sets, verify skill gaps are exactly skills in job requirements but not in user skills, ranked by frequency
    - **Validates: Requirements 9.6**

  - [~] 11.10 Implement learning path generation for skill gaps
    - Integrate ILearningRecommenderAgent for skill gap recommendations
    - Generate prioritized learning path (≥1 resource per skill for top 5 missing skills)
    - _Requirements: 9.7_

  - [~] 11.11 Implement Angular analytics module
    - Create analytics overview page with key metrics cards
    - Implement trend charts (line charts for 6-month period) using ng2-charts
    - Display company statistics table with response rates
    - Create skill gap visualization with learning path recommendations
    - Implement rejection pattern analysis display
    - _Requirements: 9.1, 9.4, 9.5, 9.6, 9.7, 9.8_

- [~] 12. Checkpoint - Ensure application tracker and analytics tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [~] 13. Phase 8: Notifications, Dashboard, and Deployment
  - [~] 13.1 Implement Notification Service backend
    - Create Hangfire scheduled jobs for: interview reminders (24h and 1h before), follow-up reminders (7 days in Applied stage), resume update reminders (30-day inactive)
    - Implement weekly summary generation and email delivery
    - Support in-app notifications via database + SignalR real-time push
    - Implement notification preferences (per-category enable/disable)
    - Implement retry logic: 3 attempts with 5-minute intervals, fallback to alternate channel
    - _Requirements: 10.1, 10.2, 10.3, 10.4, 10.5, 10.6, 10.7, 10.8_

  - [~] 13.2 Implement notification API endpoints
    - Create endpoints: list notifications, mark as read, mark all read, get/update preferences
    - Implement unread count query for badge display
    - _Requirements: 10.5, 10.6_

  - [~] 13.3 Implement Dashboard backend
    - Create aggregated dashboard query returning: total applications, interview rate, offer rate, ATS score
    - Implement resume health indicator logic (Good/Needs Attention/Critical)
    - Return recent activity (last 10 actions) and upcoming events (next 5 interviews + 5 follow-ups)
    - Enforce 3-second response time target with Redis caching
    - _Requirements: 11.1, 11.2, 11.3, 11.4, 11.5, 11.6_

  - [~] 13.4 Implement Angular dashboard component
    - Create dashboard page with metrics cards (applications, interview rate, offer rate, ATS score)
    - Implement resume health indicator with color-coded states
    - Display recent activity feed (last 10 actions in reverse chronological order)
    - Display upcoming events section (interviews and follow-ups)
    - Add notification badge with unread count
    - _Requirements: 11.1, 11.2, 11.3, 11.4, 11.5_

  - [~] 13.5 Implement Angular notification module
    - Create notification center with list view (mark read, mark all read)
    - Implement real-time notification updates via SignalR
    - Create notification preferences settings page
    - _Requirements: 10.5, 10.6_

  - [~] 13.6 Implement shared UI components and theming
    - Implement dark/light mode toggle with OS preference detection and persistence
    - Create skeleton loading states for all data-loading views
    - Implement toast notification system (auto-dismiss 8s, manual dismiss)
    - Create empty state components with illustrations and guidance
    - Ensure responsive layout (320px to 2560px) for all views
    - Add reduced-motion media query support (disable animations when preferred)
    - _Requirements: 12.1, 12.2, 12.3, 12.4, 12.5, 12.6_

  - [~] 13.7 Implement health check endpoints and OpenAPI documentation
    - Create /health (liveness) and /health/ready (readiness) endpoints checking PostgreSQL and Redis connectivity
    - Configure Swagger/OpenAPI with request/response schemas, status codes, and examples
    - Add CORS configuration with explicit allowed origins
    - _Requirements: 13.2, 13.7, 14.6_

  - [~] 13.8 Configure CI/CD pipeline with GitHub Actions
    - Create GitHub Actions workflow: lint → unit tests + property tests → integration tests → build Docker images → E2E tests → deploy
    - Configure pipeline to halt on any stage failure
    - Set up Azure App Service deployment targets for staging and production
    - _Requirements: 14.4, 14.5_

  - [ ]* 13.9 Write integration tests for critical API flows
    - Test full request pipeline with WebApplicationFactory and Testcontainers
    - Cover: registration → login → resume upload → optimization → job search → application tracking
    - Mock OpenAI API responses using WireMock
    - _Requirements: 13.1, 13.3, 13.4, 13.6_

  - [ ]* 13.10 Write E2E tests with Playwright
    - Cover critical user flows: registration → login, resume upload → parsing, job search → bookmark → application, cover letter generation → export, interview question generation
    - Test across Chromium, Firefox, and WebKit
    - _Requirements: 12.1, 12.7_

- [~] 14. Final Checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks marked with `*` are optional and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation between phases
- Property tests use FsCheck.Xunit with minimum 100 iterations per property
- All 24 correctness properties from the design document are covered
- Backend uses C# with ASP.NET Core 9; Frontend uses TypeScript with Angular 20
- AI agents are mocked in integration tests using WireMock for deterministic testing
- Unit tests and property tests run in parallel in CI; integration tests run sequentially with Testcontainers

## Task Dependency Graph

```json
{
  "waves": [
    { "id": 0, "tasks": ["1.1", "1.2"] },
    { "id": 1, "tasks": ["1.3", "1.4", "1.7"] },
    { "id": 2, "tasks": ["1.5", "1.6"] },
    { "id": 3, "tasks": ["2.1", "2.3"] },
    { "id": 4, "tasks": ["2.2", "2.4", "2.5", "2.8", "2.9"] },
    { "id": 5, "tasks": ["2.6", "2.7", "2.10"] },
    { "id": 6, "tasks": ["4.1"] },
    { "id": 7, "tasks": ["4.2", "4.3", "4.4"] },
    { "id": 8, "tasks": ["4.5", "4.6"] },
    { "id": 9, "tasks": ["4.7"] },
    { "id": 10, "tasks": ["6.1", "6.2"] },
    { "id": 11, "tasks": ["6.3", "6.4", "6.5"] },
    { "id": 12, "tasks": ["6.6"] },
    { "id": 13, "tasks": ["7.1", "7.5"] },
    { "id": 14, "tasks": ["7.2", "7.3", "7.4", "7.6"] },
    { "id": 15, "tasks": ["7.7", "7.8", "7.9"] },
    { "id": 16, "tasks": ["7.10"] },
    { "id": 17, "tasks": ["9.1", "9.5"] },
    { "id": 18, "tasks": ["9.2", "9.3", "9.6", "9.7", "9.8", "9.9"] },
    { "id": 19, "tasks": ["9.4", "9.10"] },
    { "id": 20, "tasks": ["11.1"] },
    { "id": 21, "tasks": ["11.2", "11.3", "11.4", "11.5", "11.7"] },
    { "id": 22, "tasks": ["11.6", "11.8", "11.9", "11.10"] },
    { "id": 23, "tasks": ["11.11"] },
    { "id": 24, "tasks": ["13.1", "13.3"] },
    { "id": 25, "tasks": ["13.2", "13.4", "13.5", "13.6"] },
    { "id": 26, "tasks": ["13.7", "13.8"] },
    { "id": 27, "tasks": ["13.9", "13.10"] }
  ]
}
```

  - [ ]* 9.7 Write property test for interview question structure
    - **Property 17: Interview Question Structure**
    - For any generated question, verify ideal_answer_outline has 3-6 points and scoring_rubric has 2-5 criteria
    - **Validates: Requirements 7.4, 7.5**

  - [ ]* 9.8 Write property test for company context in interview questions
    - **Property 18: Company Context in Interview Questions**
    - When company name is provided, verify at least one company-specific question per type; when absent, verify no company-specific questions
    - **Validates: Requirements 7.8, 7.9**

  - [ ] 9.9 Implement interview preparation API endpoints
    - Create GenerateInterviewQuestionsCommand with validation (question count 5-20)
    - Create CRUD endpoints: list sessions, get session details, delete session
    - _Requirements: 7.1, 7.6, 7.7_

  - [ ] 9.10 Implement Angular interview preparation module
    - Create interview generation form with difficulty and question count controls
    - Display generated questions grouped by type
    - Show ideal answer outlines and scoring rubrics in expandable panels
    - Indicate company-specific questions with visual badge
    - _Requirements: 7.1, 7.2, 7.4, 7.5, 7.8_

- [ ] 10. Checkpoint - Ensure cover letter and interview tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 11. Phase 7: Application Tracker and Analytics
  - [ ] 11.1 Implement Application Tracker backend
    - Create application CRUD commands/queries with FluentValidation
    - Implement stage transition logic (any stage to any other, reject same-stage)
    - Record stage history with timestamps on every transition
    - Implement application notes (create, list, max 2000 chars per note)
    - Implement filtering by stage, company, date range, and job title
    - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7_

  - [ ]* 11.2 Write property test for application stage transition rules
    - **Property 19: Application Stage Transition Rules**
    - For any application in stage A, verify transition to any B ≠ A succeeds and transition to A is rejected
    - **Validates: Requirements 8.2, 8.4**

  - [ ]* 11.3 Write property test for application stage history integrity
    - **Property 20: Application Stage History Integrity**
    - For any sequence of transitions, verify history has one entry per transition with correct from/to/timestamp in chronological order
    - **Validates: Requirements 8.3, 8.5**

  - [ ]* 11.4 Write property test for application note length validation
    - **Property 21: Application Note Length Validation**
    - Generate note texts of various lengths; verify rejection for >2000 chars and acceptance for 1-2000 chars
    - **Validates: Requirements 8.6**

  - [ ]* 11.5 Write property test for Kanban board partitioning
    - **Property 22: Kanban Board Partitioning**
    - For any set of applications, verify each appears in exactly one Kanban column matching its current_stage
    - **Validates: Requirements 8.8**

  - [ ] 11.6 Implement Angular application tracker module
    - Create Kanban board view with Angular CDK DragDrop for stage transitions
    - Implement application detail view with timeline of stage history
    - Create notes component (add, view notes per application)
    - Implement filter controls (stage, company, date range, job title)
    - _Requirements: 8.2, 8.5, 8.6, 8.7, 8.8_

  - [ ] 11.7 Implement Analytics Engine backend
    - Compute application metrics: applications per month, interview rate, offer rate, resume success rate
    - Implement company-level statistics: applications count, response rate, avg time-to-response
    - Implement rejection pattern analysis (triggers at 3+ rejections, 30% threshold)
    - Implement skill gap analysis comparing user skills vs. applied job requirements
    - Cache analytics results in Redis (5-minute TTL)
    - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5, 9.6, 9.9_

  - [ ]* 11.8 Write property test for analytics computation correctness
    - **Property 23: Analytics Computation Correctness**
    - For any set of applications with known stage distributions, verify interview_rate and offer_rate calculations; verify "N/A" when denominator is zero
    - **Validates: Requirements 9.1, 9.3**

  - [ ]* 11.9 Write property test for skill gap analysis
    - **Property 24: Skill Gap Analysis**
    - For any user skill set and set of job requirement skill sets, verify skill gaps are exactly skills in job requirements but not in user skills, ranked by frequency
    - **Validates: Requirements 9.6**

  - [ ] 11.10 Implement learning path generation for skill gaps
    - Integrate ILearningRecommenderAgent for skill gap recommendations
    - Generate prioritized learning path (≥1 resource per skill for top 5 missing skills)
    - _Requirements: 9.7_

  - [ ] 11.11 Implement Angular analytics module
    - Create analytics overview page with key metrics cards
    - Implement trend charts (line charts for 6-month period) using ng2-charts
    - Display company statistics table with response rates
    - Create skill gap visualization with learning path recommendations
    - Implement rejection pattern analysis display
    - _Requirements: 9.1, 9.4, 9.5, 9.6, 9.7, 9.8_

- [ ] 12. Checkpoint - Ensure application tracker and analytics tests pass
  - Ensure all tests pass, ask the user if questions arise.

- [ ] 13. Phase 8: Notifications, Dashboard, and Deployment
  - [ ] 13.1 Implement Notification Service backend
    - Create Hangfire scheduled jobs for: interview reminders (24h and 1h before), follow-up reminders (7 days in Applied stage), resume update reminders (30-day inactive)
    - Implement weekly summary generation and email delivery
    - Support in-app notifications via database + SignalR real-time push
    - Implement notification preferences (per-category enable/disable)
    - Implement retry logic: 3 attempts with 5-minute intervals, fallback to alternate channel
    - _Requirements: 10.1, 10.2, 10.3, 10.4, 10.5, 10.6, 10.7, 10.8_

  - [ ] 13.2 Implement notification API endpoints
    - Create endpoints: list notifications, mark as read, mark all read, get/update preferences
    - Implement unread count query for badge display
    - _Requirements: 10.5, 10.6_

  - [ ] 13.3 Implement Dashboard backend
    - Create aggregated dashboard query returning: total applications, interview rate, offer rate, ATS score
    - Implement resume health indicator logic (Good/Needs Attention/Critical)
    - Return recent activity (last 10 actions) and upcoming events (next 5 interviews + 5 follow-ups)
    - Enforce 3-second response time target with Redis caching
    - _Requirements: 11.1, 11.2, 11.3, 11.4, 11.5, 11.6_

  - [ ] 13.4 Implement Angular dashboard component
    - Create dashboard page with metrics cards (applications, interview rate, offer rate, ATS score)
    - Implement resume health indicator with color-coded states
    - Display recent activity feed (last 10 actions in reverse chronological order)
    - Display upcoming events section (interviews and follow-ups)
    - Add notification badge with unread count
    - _Requirements: 11.1, 11.2, 11.3, 11.4, 11.5_

  - [ ] 13.5 Implement Angular notification module
    - Create notification center with list view (mark read, mark all read)
    - Implement real-time notification updates via SignalR
    - Create notification preferences settings page
    - _Requirements: 10.5, 10.6_

  - [ ] 13.6 Implement shared UI components and theming
    - Implement dark/light mode toggle with OS preference detection and persistence
    - Create skeleton loading states for all data-loading views
    - Implement toast notification system (auto-dismiss 8s, manual dismiss)
    - Create empty state components with illustrations and guidance
    - Ensure responsive layout (320px to 2560px) for all views
    - Add reduced-motion media query support (disable animations when preferred)
    - _Requirements: 12.1, 12.2, 12.3, 12.4, 12.5, 12.6_

  - [ ] 13.7 Implement health check endpoints and OpenAPI documentation
    - Create /health (liveness) and /health/ready (readiness) endpoints checking PostgreSQL and Redis connectivity
    - Configure Swagger/OpenAPI with request/response schemas, status codes, and examples
    - Add CORS configuration with explicit allowed origins
    - _Requirements: 13.2, 13.7, 14.6_

  - [ ] 13.8 Configure CI/CD pipeline with GitHub Actions
    - Create GitHub Actions workflow: lint → unit tests + property tests → integration tests → build Docker images → E2E tests → deploy
    - Configure pipeline to halt on any stage failure
    - Set up Azure App Service deployment targets for staging and production
    - _Requirements: 14.4, 14.5_

  - [ ]* 13.9 Write integration tests for critical API flows
    - Test full request pipeline with WebApplicationFactory and Testcontainers
    - Cover: registration → login → resume upload → optimization → job search → application tracking
    - Mock OpenAI API responses using WireMock
    - _Requirements: 13.1, 13.3, 13.4, 13.6_

  - [ ]* 13.10 Write E2E tests with Playwright
    - Cover critical user flows: registration → login, resume upload → parsing, job search → bookmark → application, cover letter generation → export, interview question generation
    - Test across Chromium, Firefox, and WebKit
    - _Requirements: 12.1, 12.7_

- [ ] 14. Final Checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.

## Notes

- Tasks marked with `*` are optional and can be skipped for faster MVP
- Each task references specific requirements for traceability
- Checkpoints ensure incremental validation between phases
- Property tests use FsCheck.Xunit with minimum 100 iterations per property
- All 24 correctness properties from the design document are covered
- Backend uses C# with ASP.NET Core 9; Frontend uses TypeScript with Angular 20
- AI agents are mocked in integration tests using WireMock for deterministic testing
- Unit tests and property tests run in parallel in CI; integration tests run sequentially with Testcontainers

## Task Dependency Graph

```json
{
  "waves": [
    { "id": 0, "tasks": ["1.1", "1.2"] },
    { "id": 1, "tasks": ["1.3", "1.4", "1.7"] },
    { "id": 2, "tasks": ["1.5", "1.6"] },
    { "id": 3, "tasks": ["2.1", "2.3"] },
    { "id": 4, "tasks": ["2.2", "2.4", "2.5", "2.8", "2.9"] },
    { "id": 5, "tasks": ["2.6", "2.7", "2.10"] },
    { "id": 6, "tasks": ["4.1"] },
    { "id": 7, "tasks": ["4.2", "4.3", "4.4"] },
    { "id": 8, "tasks": ["4.5", "4.6"] },
    { "id": 9, "tasks": ["4.7"] },
    { "id": 10, "tasks": ["6.1", "6.2"] },
    { "id": 11, "tasks": ["6.3", "6.4", "6.5"] },
    { "id": 12, "tasks": ["6.6"] },
    { "id": 13, "tasks": ["7.1", "7.5"] },
    { "id": 14, "tasks": ["7.2", "7.3", "7.4", "7.6"] },
    { "id": 15, "tasks": ["7.7", "7.8", "7.9"] },
    { "id": 16, "tasks": ["7.10"] },
    { "id": 17, "tasks": ["9.1", "9.5"] },
    { "id": 18, "tasks": ["9.2", "9.3", "9.6", "9.7", "9.8", "9.9"] },
    { "id": 19, "tasks": ["9.4", "9.10"] },
    { "id": 20, "tasks": ["11.1"] },
    { "id": 21, "tasks": ["11.2", "11.3", "11.4", "11.5", "11.7"] },
    { "id": 22, "tasks": ["11.6", "11.8", "11.9", "11.10"] },
    { "id": 23, "tasks": ["11.11"] },
    { "id": 24, "tasks": ["13.1", "13.3"] },
    { "id": 25, "tasks": ["13.2", "13.4", "13.5", "13.6"] },
    { "id": 26, "tasks": ["13.7", "13.8"] },
    { "id": 27, "tasks": ["13.9", "13.10"] }
  ]
}
```
