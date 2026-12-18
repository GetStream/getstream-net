# AGENTS.md

This repository is the official .NET server-side SDK for Stream Chat, Video, Activity Feeds and Moderation.

## Public repository

This repository is public. Every commit, and every pull request, even a closed one, can be read by anyone, and removing content once it was pushed needs GitHub Support. Never add details of Stream's private backend or internal tooling, in code, docs, scripts, agent instructions or skills:
- database names, schemas, tables and columns;
- service names, ports, topology and internal hostnames;
- names, paths and layout of private repositories, and their binaries and flags;
- internal environment variables, feature flags, test profiles and credentials;
- logs, configs or command output from those systems.

The public API, as the SDK uses it, is fine. Tooling and agent skills that need backend internals, such as running the backend locally, belong in a private repository. If a change needs such details, stop and ask instead of committing them. The few references that already exist, such as the backend checkout the OpenAPI generator uses, stay as they are: don't add detail to them.

## CI toolchains

Install every .NET SDK a job needs in the job itself, and never rely on one the runner image preinstalls: GitHub-hosted images ship several, the self-hosted image ships none, so a job can pass on one and break on the other. Every project in the solution, samples and tests included, targets the library's framework, and moving to a newer framework moves all of them and every workflow's `dotnet-version` in one change.
