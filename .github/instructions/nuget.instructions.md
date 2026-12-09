---
applyTo: "**/*.csproj,**/*.slnx,**/*.sln"
---

# NuGet Package Instructions

Follow these guidelines when adding or updating NuGet packages.

## Package Version Guidelines

- Use the latest stable release that is compatible with the repository's .NET 10 target and the
  packages that consume it. Accept compatible security updates promptly.
- Pin the selected version exactly in `PackageReference`; never use floating versions such as `*`.
  Exact pins keep restores reproducible and make the reviewed dependency set explicit.
- Before completing an add or upgrade:
  1. Review the package's release notes and target-framework or dependency compatibility.
  2. Check direct and transitive packages for known vulnerabilities.
  3. Restore, build, and run the applicable tests.
- Never use a preview, prerelease, or release-candidate package unless a required capability has
  explicit maintainer approval and no stable compatible release provides it.
- If the latest stable release is incompatible or causes a confirmed regression, pin the newest
  verified safe compatible version. Document the incompatible release, evidence, security risk,
  and temporary exception in the pull request; link a follow-up issue and revisit the exception
  promptly.
