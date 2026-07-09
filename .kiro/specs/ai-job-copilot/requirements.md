# Requirements Document

## Introduction

AI Job Copilot is a production-ready SaaS application that automates the complete job application workflow for job seekers. The system provides AI-powered job search, resume optimization, cover letter generation, interview preparation, and application tracking. The platform integrates with multiple job sources, uses AI for semantic matching and content generation, and provides analytics to help users improve their job search strategy. The application targets thousands of concurrent users and follows modern SaaS design principles similar to Linear, Notion, and Vercel.

## Glossary

- **System**: The AI Job Copilot SaaS application as a whole
- **Auth_Service**: The authentication and authorization subsystem handling user identity, tokens, and access control
- **Resume_Parser**: The AI agent responsible for extracting structured data from uploaded resume files (PDF, DOCX)
- **Resume_Optimizer**: The AI agent that analyzes a resume against a job description and suggests improvements
- **Job_Search_Engine**: The subsystem that aggregates job listings from multiple external sources
- **Job_Ranker**: The AI agent that scores and ranks jobs based on semantic similarity to a user's profile
- **Cover_Letter_Generator**: The AI agent that produces tailored cover letters in various tones and lengths
- **Interview_Generator**: The AI agent that generates interview questions based on resume, job description, company, and difficulty level
- **Application_Tracker**: The subsystem managing job application lifecycle stages and associated metadata
- **Analytics_Engine**: The subsystem that computes statistics, trends, and insights from user application data
- **Notification_Service**: The subsystem responsible for scheduling and delivering reminders and summaries to users
- **ATS_Checker**: The AI agent that evaluates resume compatibility with Applicant Tracking Systems
- **Learning_Recommender**: The AI agent that suggests skills and learning paths based on skill gap analysis
- **Storage_Service**: The subsystem managing file uploads, storage, and retrieval via Azure Blob Storage
- **User**: A registered individual using the platform to manage their job search
- **ATS**: Applicant Tracking System, automated software used by employers to filter resumes
- **JD**: Job Description, the text describing a job role's requirements and responsibilities
- **Match_Score**: A percentage value (0-100) indicating how well a resume aligns with a job description
- **ATS_Score**: A percentage value (0-100) indicating how well a resume will perform in automated screening systems

## Requirements

### Requirement 1: User Registration and Authentication

**User Story:** As a job seeker, I want to create an account and securely log in, so that I can access my personalized job search data across sessions.

#### Acceptance Criteria

1. WHEN a user submits a registration form with email, password, and name, THE Auth_Service SHALL create a new user account and send a verification email within 5 seconds
2. IF the submitted email is already associated with an existing account, THEN THE Auth_Service SHALL reject the registration and return an error indicating the email is already in use
3. WHEN a user clicks the email verification link, THE Auth_Service SHALL activate the user account and redirect to the login page
4. IF the email verification link is older than 24 hours, THEN THE Auth_Service SHALL reject the verification and prompt the user to request a new verification email
5. WHEN a user submits valid credentials, THE Auth_Service SHALL issue a JWT access token (expiry: 15 minutes) and a refresh token (expiry: 7 days)
6. WHEN a user authenticates via Google OAuth, THE Auth_Service SHALL create or link the account and issue tokens identical to email-based login
7. WHEN a user authenticates via GitHub OAuth, THE Auth_Service SHALL create or link the account and issue tokens identical to email-based login
8. WHEN a user submits a forgot-password request with a registered email, THE Auth_Service SHALL send a password reset link valid for 1 hour
9. IF a user submits a forgot-password request with an email not associated with any account, THEN THE Auth_Service SHALL return a generic success message without revealing whether the email exists in the system
10. WHEN a user submits a new password via the reset link, THE Auth_Service SHALL update the password hash and invalidate all existing refresh tokens
11. WHEN an access token expires, THE Auth_Service SHALL accept a valid refresh token and issue a new access token without requiring re-authentication
12. IF an invalid or expired refresh token is presented, THEN THE Auth_Service SHALL reject the request with a 401 status and require re-authentication
13. THE Auth_Service SHALL enforce password complexity: minimum 8 characters, at least one uppercase letter, one lowercase letter, one digit, and one special character
14. IF more than 5 failed login attempts occur within 10 minutes for the same account, THEN THE Auth_Service SHALL lock the account for 15 minutes and notify the user via email

### Requirement 2: Resume Upload and Parsing

**User Story:** As a job seeker, I want to upload my resume and have it automatically parsed into structured data, so that I can use it across all platform features without manual data entry.

#### Acceptance Criteria

1. WHEN a user uploads a PDF or DOCX file via file picker or drag-and-drop, THE Storage_Service SHALL store the file in Azure Blob Storage and return a reference within 10 seconds
2. WHEN a resume file is stored, THE Resume_Parser SHALL extract the following sections within 60 seconds: contact information, skills, work experience, education, projects, and certifications
3. WHEN a resume is parsed, THE Resume_Parser SHALL extract individual skills as a case-normalized, deduplicated list of up to 200 distinct skill terms
4. WHEN a resume is parsed, THE Resume_Parser SHALL extract up to 50 work experience entries, each with: company name, role title, start date, end date (or "present" if ongoing), and description of up to 5000 characters
5. WHEN a resume is parsed, THE Resume_Parser SHALL extract up to 20 education entries, each with: institution name, degree, field of study, start date, and end date
6. WHEN a resume is parsed, THE Resume_Parser SHALL extract up to 50 project entries, each with: project name, description, technologies used, and up to 5 associated URLs
7. IF the uploaded file is not a valid PDF or DOCX format, THEN THE Storage_Service SHALL reject the upload and return an error message specifying the accepted formats
8. IF the uploaded file exceeds 10 MB, THEN THE Storage_Service SHALL reject the upload and return an error message specifying the size limit
9. WHEN a resume is parsed, THE System SHALL create a new resume version entry linked to the user profile with a timestamp and an auto-incrementing version number
10. THE System SHALL retain up to 50 previous resume versions and allow the user to view any version, compare the parsed sections of any two selected versions side by side, or restore a previous version as the current active version
11. IF the Resume_Parser fails to extract one or more sections from the resume, THEN THE System SHALL store the successfully extracted sections, mark the failed sections as incomplete, and display a notification to the user indicating which sections could not be parsed
12. IF a resume does not contain content for an optional section (projects, certifications), THEN THE Resume_Parser SHALL store that section as empty without treating it as a parsing error

### Requirement 3: AI Resume Optimization

**User Story:** As a job seeker, I want to optimize my resume for a specific job description, so that I can maximize my chances of passing ATS screening and impressing recruiters.

#### Acceptance Criteria

1. WHEN a user provides a resume and a job description, THE Resume_Optimizer SHALL compute a Match_Score (0-100) within 30 seconds
2. WHEN a user provides a resume and a job description, THE ATS_Checker SHALL compute an ATS_Score (0-100) evaluating keyword density, formatting compatibility, and section structure
3. WHEN optimization is requested, THE Resume_Optimizer SHALL identify missing keywords from the job description that are absent from the resume, displaying up to 20 keywords ranked by relevance to the job description
4. WHEN optimization is requested, THE Resume_Optimizer SHALL generate between 1 and 5 improvement suggestions per resume section, where each suggestion references a specific phrase or gap in that section
5. WHEN optimization is requested, THE Resume_Optimizer SHALL generate a rewritten version of the resume tailored to the job description
6. WHEN a rewritten resume is generated, THE Resume_Optimizer SHALL verify that the rewritten resume contains only skills and experiences present in the original resume, and flag any content that cannot be traced back to the original
7. WHEN a rewritten resume is generated, THE System SHALL display a difference view highlighting all changes between the original and rewritten versions
8. IF the provided job description contains fewer than 50 characters, THEN THE Resume_Optimizer SHALL reject the request and prompt the user to provide a more detailed job description
9. IF the provided resume contains fewer than 100 characters, THEN THE Resume_Optimizer SHALL reject the request and prompt the user to provide a more complete resume
10. IF the Resume_Optimizer fails to complete processing within 30 seconds, THEN THE System SHALL display an error message indicating the optimization timed out and allow the user to retry the request
11. IF the truth verification in criterion 6 detects content that cannot be traced back to the original resume, THEN THE Resume_Optimizer SHALL remove the fabricated content from the rewritten version and notify the user which sections were corrected

### Requirement 4: Job Search and Aggregation

**User Story:** As a job seeker, I want to search for jobs across multiple platforms from a single interface, so that I can find relevant opportunities without visiting each job board individually.

#### Acceptance Criteria

1. WHEN a user initiates a job search with at least one of keywords, location, or filters, THE Job_Search_Engine SHALL query all reachable job sources and return aggregated results within 15 seconds
2. THE Job_Search_Engine SHALL support the following sources: LinkedIn, Indeed, Naukri, Wellfound, Greenhouse, Lever, RemoteOK, and Company Career Pages
3. WHEN job results are returned, THE Job_Search_Engine SHALL deduplicate listings that appear on multiple sources by matching on job title, company name, and location using exact case-insensitive comparison, retaining the listing from the source with the most complete data fields
4. WHEN a user pastes a job description manually (between 50 and 10,000 characters), THE System SHALL create a job entry from the pasted text and make it available for resume tailoring, cover letter generation, and interview preparation features
5. WHEN a user bookmarks a job listing, THE System SHALL persist the bookmark and make the listing accessible from the user's saved jobs collection
6. THE Job_Search_Engine SHALL support pagination with a configurable page size (default: 20, maximum: 100)
7. THE Job_Search_Engine SHALL support filtering by: job type (full-time, part-time, contract, internship), experience level (entry, mid, senior, lead, executive), salary range (user-specified minimum and maximum values), work mode (remote, hybrid, onsite), and date posted (last 24 hours, last 7 days, last 30 days, any time)
8. IF one or more job sources are unreachable or return an error during a search, THEN THE Job_Search_Engine SHALL return results from the remaining available sources and indicate to the user which sources were unavailable
9. IF a user initiates a search without providing any keywords, location, or filters, THEN THE Job_Search_Engine SHALL display an error message indicating that at least one search parameter is required

### Requirement 5: AI Job Ranking

**User Story:** As a job seeker, I want jobs ranked by relevance to my profile, so that I can focus my time on the most promising opportunities.

#### Acceptance Criteria

1. WHEN job search results are available and a user profile with at least a resume is present, THE Job_Ranker SHALL compute a relevance score (0-100) for each job based on semantic similarity between the user's resume and the job description
2. IF a user profile lacks a resume, THEN THE Job_Ranker SHALL display an indication that ranking is unavailable and prompt the user to upload a resume
3. WHEN a job is ranked, THE Job_Ranker SHALL provide: match percentage, up to 10 matching skills, up to 10 missing skills, up to 3 pros, and up to 3 cons relative to the user's profile
4. WHEN a job is ranked and sufficient industry data is available, THE Job_Ranker SHALL estimate a salary range based on the job title, location, experience level, and industry data
5. IF salary estimation data is insufficient for a given job, THEN THE Job_Ranker SHALL omit the salary estimate and display an indication that salary data is unavailable
6. WHEN missing skills are identified, THE Learning_Recommender SHALL suggest up to 3 learning resources (courses, tutorials, or certifications) for each missing skill
7. WHEN job ranking is complete, THE Job_Ranker SHALL sort results by relevance score in descending order by default, with options to re-sort by date, salary estimate, or match percentage

### Requirement 6: Cover Letter Generation

**User Story:** As a job seeker, I want to generate tailored cover letters in various tones and lengths, so that I can quickly produce professional application materials for different company cultures.

#### Acceptance Criteria

1. WHEN a user submits a cover letter generation request providing a resume and a job description, THE Cover_Letter_Generator SHALL produce a cover letter within 20 seconds
2. THE Cover_Letter_Generator SHALL support the following tones: Professional, Friendly, Startup, and Enterprise
3. THE Cover_Letter_Generator SHALL support the following lengths: Short (150-250 words) and Long (400-600 words)
4. WHEN a cover letter is generated, THE System SHALL display it in a rich text editor supporting at minimum bold, italic, underline formatting and paragraph structure, allowing the user to edit the content directly
5. THE Cover_Letter_Generator SHALL reference at least 2 skills or experiences from the user's resume that are also mentioned or implied by the job description requirements
6. THE Cover_Letter_Generator SHALL address the cover letter to the company name and role title extracted from the job description
7. WHEN the user explicitly confirms the cover letter by selecting a save or export action, THE System SHALL persist it linked to the associated job application and allow export as PDF or DOCX
8. IF the user submits a generation request without providing a resume or without providing a job description, THEN THE Cover_Letter_Generator SHALL display an error message indicating which required input is missing and SHALL NOT generate a cover letter
9. IF the user does not select a tone or length before generation, THEN THE Cover_Letter_Generator SHALL default to Professional tone and Short length
10. IF the job description does not contain an identifiable company name or role title, THEN THE Cover_Letter_Generator SHALL generate the cover letter using a generic placeholder for the missing field and SHALL indicate to the user which field could not be identified

### Requirement 7: Interview Preparation

**User Story:** As a job seeker, I want AI-generated interview questions based on my resume and the target job, so that I can prepare effectively for interviews.

#### Acceptance Criteria

1. WHEN a user requests interview preparation with a resume and job description, THE Interview_Generator SHALL produce a set of questions within 30 seconds
2. THE Interview_Generator SHALL support the following question types: Behavioral, Technical, Coding, and System Design, and SHALL label each generated question with its corresponding type
3. THE Interview_Generator SHALL accept an optional difficulty parameter with levels: Easy, Medium, and Hard, defaulting to Medium if not specified
4. WHEN questions are generated, THE Interview_Generator SHALL provide an ideal answer outline containing 3 to 6 key points for each question
5. WHEN questions are generated, THE Interview_Generator SHALL provide a scoring rubric with 2 to 5 evaluation criteria per question, each criterion rated on a scale of 1 to 5
6. THE Interview_Generator SHALL generate a minimum of 5 and a maximum of 20 questions per request, configurable by the user
7. IF a user requests fewer than 5 or more than 20 questions, THEN THE Interview_Generator SHALL reject the request with an error message indicating the allowed range of 5 to 20
8. WHEN a company name is provided, THE Interview_Generator SHALL include at least one question per question type that references company-specific context such as industry, known interview style, or company values
9. IF the user does not provide a company name, THEN THE Interview_Generator SHALL generate questions based solely on the resume and job description without company-specific context

### Requirement 8: Application Tracking

**User Story:** As a job seeker, I want to track the status of all my job applications in one place, so that I can manage my job search pipeline effectively.

#### Acceptance Criteria

1. WHEN a user creates a new application entry with at minimum a company name and job title, THE Application_Tracker SHALL assign it an initial stage of "Wishlist" and record the creation timestamp
2. THE Application_Tracker SHALL support the following stages: Wishlist, Applied, OA (Online Assessment), Interview, HR, Rejection, Offer, Accepted, and Rejected Offer, and SHALL allow a user to move an application from any stage to any other stage without enforcing a fixed sequence
3. WHEN a user moves an application to a new stage, THE Application_Tracker SHALL record the transition with a timestamp and update the current stage
4. IF a user attempts to move an application to the stage it is already in, THEN THE Application_Tracker SHALL reject the transition and display an error message indicating that the application is already in that stage
5. WHEN an application stage changes, THE Application_Tracker SHALL display a timeline view showing all stage transitions with dates in chronological order
6. THE Application_Tracker SHALL allow users to attach notes of up to 2000 characters each to any application at any stage
7. THE Application_Tracker SHALL support filtering applications by: stage, company, application creation date range, and job title
8. THE Application_Tracker SHALL support a Kanban board view where applications are displayed as cards grouped by stage

### Requirement 9: Analytics and Insights

**User Story:** As a job seeker, I want to view analytics about my job search activity, so that I can identify patterns and improve my strategy.

#### Acceptance Criteria

1. THE Analytics_Engine SHALL compute and display the following metrics: applications per month, interview rate (interviews / applications), offer rate (offers / interviews), and resume success rate (callbacks / applications)
2. IF the user has fewer than 1 application recorded, THEN THE Analytics_Engine SHALL display an empty state indicating that metrics will become available once applications are tracked
3. IF a metric calculation involves division by zero, THEN THE Analytics_Engine SHALL display that metric as "N/A" and preserve all other computable metrics
4. THE Analytics_Engine SHALL compute company-level statistics: number of applications, response rate, and average time-to-response in calendar days per company, where time-to-response is measured from application submission date to the date of first status change from the company
5. WHEN a user has received 3 or more rejections, THE Analytics_Engine SHALL analyze rejection patterns and identify factors appearing in at least 30% of rejections, categorized by stage of rejection, company type, and role level
6. THE Analytics_Engine SHALL perform skill gap analysis comparing the user's skills against skills requested in jobs the user applied to, displaying up to 20 skill gaps ranked by frequency of appearance across applications
7. WHEN skill gaps are identified, THE Learning_Recommender SHALL generate a prioritized learning path with at least 1 resource per skill for the top 5 missing skills, where priority is determined by frequency of the skill appearing in target job postings
8. THE Analytics_Engine SHALL display metrics using charts (line charts for trends over a default period of 6 months, bar charts for comparisons, and pie charts for distributions)
9. THE Analytics_Engine SHALL update metrics within 60 seconds of underlying data changes

### Requirement 10: Notifications and Reminders

**User Story:** As a job seeker, I want to receive timely notifications and reminders, so that I never miss an interview or forget to follow up on an application.

#### Acceptance Criteria

1. WHEN a user has an interview scheduled, THE Notification_Service SHALL send a reminder 24 hours before and 1 hour before the interview start time
2. WHEN an application has been in the "Applied" stage for more than 7 days without a status change by the user, THE Notification_Service SHALL send a single follow-up reminder to the user suggesting they check on the application status
3. WHEN a user has not edited their resume in more than 30 days, THE Notification_Service SHALL send a resume update reminder no more than once per 30-day period
4. WHEN the configured weekly summary day and time arrives, THE Notification_Service SHALL generate and send a summary email containing: number of applications submitted that week, interviews scheduled in the upcoming 7 days, offers received that week, and up to 3 action items based on pending applications and upcoming deadlines
5. THE Notification_Service SHALL support delivery via in-app notifications and email, and SHALL deliver notifications within 5 minutes of the triggering event
6. WHEN a user configures notification preferences, THE Notification_Service SHALL respect the preferences and suppress notifications for disabled categories, where categories include: interview reminders, follow-up reminders, resume update reminders, and weekly summaries
7. IF a notification fails to deliver via the user's preferred channel, THEN THE Notification_Service SHALL retry delivery up to 3 times with a 5-minute interval between attempts
8. IF all delivery retry attempts for a notification are exhausted, THEN THE Notification_Service SHALL log the failure and attempt delivery via the alternate channel if available

### Requirement 11: Dashboard

**User Story:** As a job seeker, I want a comprehensive dashboard showing my job search status at a glance, so that I can quickly understand my progress and take action.

#### Acceptance Criteria

1. WHEN a user navigates to the dashboard, THE System SHALL display within 3 seconds: total applications count, interview rate percentage (interviews divided by total applications), offer rate percentage (offers divided by total interviews), and ATS_Score (0-100) of the active resume
2. WHEN a user navigates to the dashboard, THE System SHALL display a resume health indicator with one of three states: Good (all sections filled, updated within 30 days, and ATS_Score at or above 70), Needs Attention (one or two conditions not met), or Critical (all three conditions not met)
3. WHEN a user navigates to the dashboard, THE System SHALL display recent activity listing the last 10 actions in reverse chronological order, including application submissions, stage changes, and resume updates, each showing the action type, associated job or resume name, and timestamp
4. WHEN a user navigates to the dashboard, THE System SHALL display upcoming events showing the next 5 scheduled interviews and up to 5 pending follow-ups, each showing the event type, company name, and scheduled date
5. THE System SHALL display notification badges showing the count of unread notifications on the dashboard, updated within 60 seconds of a new notification arriving
6. IF a user has no applications, no active resume, or no activity data, THEN THE System SHALL display the corresponding dashboard section in an empty state with guidance on how to populate it

### Requirement 12: User Interface Quality

**User Story:** As a job seeker, I want a modern, responsive, and accessible interface, so that I can use the platform comfortably on any device.

#### Acceptance Criteria

1. THE System SHALL render all content without horizontal overflow, without overlapping elements, and with all interactive elements reachable and operable on viewport widths from 320px (mobile) to 2560px (ultrawide desktop)
2. THE System SHALL support a dark mode and a light mode, defaulting to the operating system preference for first-time users, and persisting the user's explicit choice across browser sessions (surviving browser close and reopen)
3. WHEN data is loading, THE System SHALL display skeleton loading states that match the layout of the expected content
4. WHEN an operation fails, THE System SHALL display a toast notification with a human-readable error message and a suggested recovery action, auto-dismissing after 8 seconds or upon user manual dismissal, whichever occurs first
5. WHEN a view contains no data, THE System SHALL display an empty state with an illustration and guidance on how to populate the view
6. IF the user has enabled a reduced-motion preference in their operating system, THEN THE System SHALL disable animations and transitions; otherwise THE System SHALL include transitions and animations with a duration between 150ms and 300ms for state changes and navigation
7. THE System SHALL conform to WCAG 2.1 Level AA accessibility standards including keyboard navigation, screen reader compatibility, and sufficient color contrast (minimum 4.5:1 for normal text and 3:1 for large text)

### Requirement 13: API and Security Standards

**User Story:** As a platform operator, I want the API to follow best practices for security and usability, so that the system remains secure and easy to integrate with.

#### Acceptance Criteria

1. THE System SHALL expose a RESTful API with versioned endpoints (format: /api/v{version}/{resource})
2. THE System SHALL document all API endpoints using OpenAPI/Swagger specification with request/response schemas, status codes, and example payloads
3. THE System SHALL return consistent error responses in the format: { "status": number, "error": string, "message": string, "details": array }
4. THE System SHALL support pagination (offset-based with a default page size of 20 and a maximum page size of 100), filtering (query parameters), and sorting (field and direction, defaulting to creation date descending) on all collection endpoints
5. THE System SHALL enforce rate limiting of 100 requests per minute per authenticated user and 20 requests per minute per IP address for unauthenticated requests, return HTTP 429 when exceeded, and include a Retry-After header indicating the number of seconds until the limit resets
6. THE System SHALL validate all input using server-side validation rules and return HTTP 400 with specific field-level error details for invalid requests
7. IF a request origin is not in the configured allowed domains list, THEN THE System SHALL reject the request by omitting CORS headers, causing the browser to block the response
8. THE System SHALL sanitize all user-provided text content to prevent XSS attacks before storage and rendering
9. THE System SHALL use parameterized queries exclusively for all database operations to prevent SQL injection
10. THE System SHALL log all authentication events, authorization failures, and data modification operations to an audit log including timestamp, user identifier, action performed, affected resource, and source IP address

### Requirement 14: Infrastructure and Deployment

**User Story:** As a platform operator, I want the application containerized and deployed with CI/CD, so that releases are predictable and environments are consistent.

#### Acceptance Criteria

1. THE System SHALL provide Docker containers for the frontend (Angular) and backend (ASP.NET Core) services
2. THE System SHALL provide a Docker Compose configuration that orchestrates all services (frontend, backend, PostgreSQL, Redis) for local development
3. THE System SHALL support environment-specific configuration for Development, Staging, and Production environments via environment variables
4. WHEN a merge to the main branch occurs, THE System SHALL execute a CI/CD pipeline (GitHub Actions) that runs linting, unit tests, integration tests, builds Docker images, and deploys to Azure App Service
5. IF any pipeline stage (linting, unit tests, integration tests, or Docker image build) fails, THEN THE System SHALL halt the pipeline, skip deployment, and report the failing stage
6. THE System SHALL expose health check endpoints (/health for liveness and /health/ready for readiness) that verify connectivity to PostgreSQL and Redis, returning an HTTP 200 status when all dependencies respond within 5 seconds, or an HTTP 503 status indicating which dependency is unreachable
7. THE System SHALL implement structured logging (JSON format) with correlation IDs for request tracing across services

### Requirement 15: Data Persistence and Caching

**User Story:** As a platform operator, I want the application to use efficient data storage and caching strategies, so that the system performs well under load.

#### Acceptance Criteria

1. THE System SHALL use PostgreSQL as the primary relational database with normalized schema design including foreign keys and indexes on frequently queried columns
2. THE System SHALL manage database schema changes exclusively through Entity Framework Core migrations with version-controlled migration files
3. THE System SHALL use Redis for caching frequently accessed data: user sessions (TTL: 30 minutes of inactivity), job search results (TTL: 15 minutes), and computed analytics (TTL: 5 minutes)
4. WHEN cached data is invalidated by a write operation, THE System SHALL evict the cache entries associated with the modified resource within 1 second of the write completing
5. THE System SHALL store all uploaded files (resumes, exports) in Azure Blob Storage with a maximum file size of 10 MB per upload and a maximum retention period configurable per user tier
6. THE System SHALL implement database connection pooling with a minimum of 10 and a maximum of 100 concurrent connections per application instance
7. IF the Redis cache is unavailable, THEN THE System SHALL continue serving requests by querying the primary database directly and SHALL log the cache unavailability
8. IF all database connections in the pool are in use and a new request requires a connection, THEN THE System SHALL queue the request for up to 30 seconds before returning an error indicating the service is temporarily unavailable
