# Initial Migration Design

## Overview

This document describes the initial EF Core migration that would be generated from the AppDbContext configuration. To generate the actual migration, run:

```bash
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/WebAPI
```

## Prerequisites

- PostgreSQL 15+ with pgvector extension installed
- Connection string configured in appsettings

## Migration Steps

### 1. Enable Extensions

```sql
CREATE EXTENSION IF NOT EXISTS "vector";
```

### 2. Tables Created

The migration creates the following 25 tables:

| Table | Primary Key | Notable Features |
|-------|-------------|-----------------|
| users | id (UUID) | Unique email, OAuth composite index |
| refresh_tokens | id (UUID) | FK to users, token hash index |
| email_verification_tokens | id (UUID) | FK to users |
| password_reset_tokens | id (UUID) | FK to users |
| resumes | id (UUID) | FK to users, active filter index |
| resume_versions | id (UUID) | FK to resumes, vector(1536) embedding with IVFFlat index |
| parsed_skills | id (UUID) | FK to resume_versions |
| work_experiences | id (UUID) | FK to resume_versions |
| educations | id (UUID) | FK to resume_versions |
| projects | id (UUID) | FK to resume_versions, TEXT[] arrays |
| certifications | id (UUID) | FK to resume_versions |
| companies | id (UUID) | Name index |
| jobs | id (UUID) | FK to companies, vector(1536) with IVFFlat, GIN full-text search |
| job_skills | id (UUID) | FK to jobs |
| bookmarked_jobs | (user_id, job_id) | Composite PK, FK to users and jobs |
| applications | id (UUID) | FK to users and jobs |
| application_stage_history | id (UUID) | FK to applications |
| application_notes | id (UUID) | FK to applications |
| cover_letters | id (UUID) | FK to users and applications |
| interview_sessions | id (UUID) | FK to users and applications |
| interview_questions | id (UUID) | FK to interview_sessions |
| notifications | id (UUID) | FK to users, partial index on scheduled_at |
| activity_logs | id (UUID) | FK to users, INET column for IP |
| settings | id (UUID) | FK to users (unique), one-to-one |
| skills | id (UUID) | Unique name |
| user_skills | (user_id, skill_id) | Composite PK |

### 3. Indexes Created

#### Standard B-tree Indexes
- `idx_users_oauth` - (oauth_provider, oauth_provider_id)
- `idx_refresh_tokens_user` - (user_id)
- `idx_refresh_tokens_hash` - (token_hash)
- `idx_resumes_user` - (user_id)
- `idx_resumes_active` - (user_id, is_active)
- `idx_resume_versions_resume` - (resume_id, version_number DESC)
- `idx_parsed_skills_version` - (resume_version_id)
- `idx_work_exp_version` - (resume_version_id)
- `idx_companies_name` - (name)
- `idx_jobs_source` - (source, external_id)
- `idx_jobs_company` - (company_id)
- `idx_jobs_posted` - (posted_at DESC)
- `idx_job_skills_job` - (job_id)
- `idx_job_skills_name` - (skill_name)
- `idx_applications_user` - (user_id)
- `idx_applications_stage` - (user_id, current_stage)
- `idx_applications_company` - (user_id, company_name)
- `idx_applications_created` - (user_id, created_at DESC)
- `idx_stage_history_app` - (application_id, transitioned_at)
- `idx_app_notes_app` - (application_id)
- `idx_cover_letters_user` - (user_id)
- `idx_cover_letters_app` - (application_id)
- `idx_interview_sessions_user` - (user_id)
- `idx_interview_questions_session` - (session_id)
- `idx_notifications_user` - (user_id, is_read, created_at DESC)
- `idx_activity_logs_user` - (user_id, created_at DESC)
- `idx_activity_logs_audit` - (action, created_at DESC)
- `idx_skills_name` - (name) UNIQUE
- `idx_skills_category` - (category)

#### Vector Indexes (IVFFlat)
- `idx_resume_versions_embedding` - USING ivfflat (embedding vector_cosine_ops)
- `idx_jobs_embedding` - USING ivfflat (embedding vector_cosine_ops)

#### GIN Indexes
- `idx_jobs_search` - USING gin(to_tsvector('english', title || ' ' || description))

#### Partial Indexes
- `idx_notifications_scheduled` - (scheduled_at) WHERE delivery_status = 'pending'

### 4. Cascade Delete Rules

All child records cascade on parent delete:
- users → refresh_tokens, email_verification_tokens, password_reset_tokens, resumes, applications, cover_letters, interview_sessions, notifications, activity_logs, settings, user_skills, bookmarked_jobs
- resumes → resume_versions
- resume_versions → parsed_skills, work_experiences, educations, projects, certifications
- jobs → job_skills, bookmarked_jobs
- applications → application_stage_history, application_notes

Optional FK relationships use SET NULL:
- jobs.company_id → companies
- applications.job_id → jobs
- cover_letters.application_id → applications
- interview_sessions.application_id → applications

### 5. JSONB Columns
- resume_versions.contact_info
- notifications.data
- activity_logs.metadata
- interview_questions.ideal_answer_outline
- interview_questions.scoring_rubric

### 6. PostgreSQL Array Columns (TEXT[])
- resume_versions.failed_sections
- projects.technologies
- projects.urls
