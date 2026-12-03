-- Migration: 003_RefineUserProfileSchema
-- Purpose: Align the cloud user profile schema with
-- application-level fitness preference requirements.

begin;

-- Add support for the user's preferred training location.

alter table public.user_profiles
add column training_location text not null default 'Gym';

-- Align required profile fields with the domain model.

alter table public.user_profiles
    alter column fitness_goal set not null,
    alter column experience_level set not null,
    alter column training_days_per_week set not null,
    alter column session_duration_minutes set not null;

-- Restrict fitness goals to supported application values.

alter table public.user_profiles
add constraint user_profiles_fitness_goal_check
check (
    fitness_goal in (
        'General Fitness',
        'Strength',
        'Muscle Gain',
        'Endurance',
        'Weight Management'
    )
);

-- Restrict experience levels to supported application values.

alter table public.user_profiles
add constraint user_profiles_experience_level_check
check (
    experience_level in (
        'Beginner',
        'Intermediate',
        'Advanced'
    )
);

-- Align workout duration with application-level validation.

alter table public.user_profiles
add constraint user_profiles_session_duration_range_check
check (
    session_duration_minutes between 10 and 240
);

-- Restrict training locations to supported application values.

alter table public.user_profiles
add constraint user_profiles_training_location_check
check (
    training_location in (
        'Gym',
        'Home',
        'Both'
    )
);

-- Automatically update the profile modification timestamp.

create function public.update_user_profile_timestamp()
returns trigger
language plpgsql
set search_path = ''
as $$
begin
    new.updated_at = now();
    return new;
end;
$$;

create trigger set_user_profile_updated_at
before update on public.user_profiles
for each row
execute function public.update_user_profile_timestamp();

commit;