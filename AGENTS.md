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

Install every toolchain a job needs in that job, and never rely on what the runner image preinstalls: the self-hosted runners carry only what the job installs, so a job that passed on a GitHub-hosted image can break once it moves. The newest .NET SDK a job installs must build every project the job touches, samples included, so raise it whenever a project targets a newer framework. A job that runs tests also installs the SDK of each framework the tests target, for its runtime.
