-- Migration: 002_ConfigureUserProfilePolicies
-- Purpose: Restrict access to user-owned profile records.

revoke all on public.user_profiles from anon;
revoke all on public.user_profiles from authenticated;

grant select, insert, update
on public.user_profiles
to authenticated;

-- Allow users to retrieve their own profile.

create policy "Users can read their own profile"
on public.user_profiles
for select
to authenticated
using (
    (select auth.uid()) = id
);

-- Allow users to create their own profile.

create policy "Users can create their own profile"
on public.user_profiles
for insert
to authenticated
with check (
    (select auth.uid()) = id
);

-- Allow users to update their own profile.

create policy "Users can update their own profile"
on public.user_profiles
for update
to authenticated
using (
    (select auth.uid()) = id
)
with check (
    (select auth.uid()) = id
);