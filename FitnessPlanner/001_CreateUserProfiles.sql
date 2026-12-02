-- Migration: 001_CreateUserProfiles
-- Purpose: Establish the initial cloud-based user profile table.

create table public.user_profiles (

    id uuid primary key
        references auth.users(id)
        on delete cascade,

    display_name text not null
        check (length(trim(display_name)) > 0),

    fitness_goal text,

    experience_level text,

    training_days_per_week integer
        check (training_days_per_week between 1 and 7),

    session_duration_minutes integer
        check (session_duration_minutes > 0),

    is_onboarding_completed boolean
        not null default false,

    created_at timestamptz
        not null default now(),

    updated_at timestamptz
        not null default now()
);

-- Enable database-level security.

alter table public.user_profiles
enable row level security;