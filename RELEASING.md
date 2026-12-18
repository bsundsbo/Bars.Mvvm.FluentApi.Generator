# Building and releasing

## Local build

```powershell
./build.ps1                        # Release build, all tests, pack to ./output
./build.ps1 -Configuration Debug -SkipTests
```

The script restores, builds and tests `Source/Bars.Mvvm.FluentApi.sln`, then packs
`Bars.Mvvm.FluentApi.Generator` into `./output`. To try the package from another project, add the
folder as a package source once:

```powershell
dotnet nuget add source C:\Source\Actipro\Bars.Mvvm.FluentApi.Generator\output --name FluentApiLocal
```

### Versions

[Nerdbank.GitVersioning](https://github.com/dotnet/Nerdbank.GitVersioning) sets the version from
`Version.json` (`"version": "0.4.0"`). The package version changes only when you change that value;
new commits don't raise it. Builds from a non-release branch get the commit id as a prerelease suffix.

| Built from                                | Package version      |
|-------------------------------------------|----------------------|
| `main`, `release/vX.Y`, or a `vX.Y.Z` tag | `0.4.0`              |
| any other branch, including local builds  | `0.4.0-g1a2b3c4d5e`  |

Because the version stays the same between builds, `build.ps1` deletes that exact version from your
NuGet global packages folder (`%USERPROFILE%\.nuget\packages`) after packing, so a consuming project
restores the new build. Pass `-KeepNuGetCache` to skip that.

To release a new version, bump `"version"` in `Version.json` (for example to `"0.4.1"`) and commit it.

## CI

- `.github/workflows/build.yml` builds, tests and packs on every push and pull request, and uploads
  the package as a workflow artifact. It never publishes.
- `.github/workflows/release.yml` runs only when a tag `v*.*.*` is pushed. It builds, tests and packs,
  checks that the package version equals the tag, and then publishes to nuget.org with **trusted
  publishing**. It uses no stored API key.

## Releasing a version

1. Bump `"version"` in `Version.json` (for example to `0.4.1`), then commit and push it.
2. Check that the Build workflow run for that commit passed.
3. Tag that commit with the same version, prefixed with `v`, and push the tag:

   ```powershell
   git tag v0.4.1
   git push origin v0.4.1
   ```

   If the tag doesn't match the version in `Version.json` at the tagged commit, the release workflow
   fails before it publishes anything.

## One-time setup: NuGet trusted publishing

Trusted publishing lets the release workflow get a short-lived nuget.org API key from GitHub's OIDC
token. The key is valid for 1 hour and can be used once. Reference:
<https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing>.

### 1. GitHub: environment and user name

The publish job runs in the GitHub environment **`Release`**, which already exists in the repository.

1. Open the repository on GitHub, then go to **Settings > Environments > Release**.
2. Under **Environment secrets**, add a secret **`NUGET_USER`** with your **nuget.org profile name**
   (the user name shown on nuget.org, *not* your email address). `NuGet/login` needs it to request the
   key.
3. Recommended: under **Deployment branches and tags**, choose **Selected branches and tags** and add a
   tag rule `v*`. Only tag builds can then use the environment. You can also add yourself as a
   **Required reviewer** so each publish waits for your approval.

### 2. nuget.org: trusted publishing policy

1. Sign in to <https://www.nuget.org>, select your user name in the upper-right corner, and choose
   **Trusted Publishing**.
2. Add a new policy:

   | Field            | Value                            |
   |------------------|----------------------------------|
   | Policy name      | anything, for example `Bars.Mvvm.FluentApi.Generator release` |
   | Package owner    | the account that owns `Bars.Mvvm.FluentApi.Generator` on nuget.org (your user, or the organization if an organization owns it) |
   | Repository Owner | `bsundsbo`                       |
   | Repository       | `Bars.Mvvm.FluentApi.Generator`  |
   | Workflow File    | `release.yml` (file name only, without `.github/workflows/`) |
   | Environment      | `Release`                        |

   Values are case-insensitive. Setting Environment means only jobs that run in the `Release`
   environment can publish.

**How the policy relates to package ownership:** the policy belongs to the package owner you select,
and it covers all packages that owner owns. It doesn't create or transfer ownership. If you choose an
organization, you must be a member; if you are removed from the organization, or it is locked or
deleted, the policy becomes inactive until that is fixed.

A new policy can show as **temporarily active for 7 days**, which mostly happens with private
repositories (this one is public). If nothing is published within those 7 days, the policy becomes
inactive; you can restart the 7-day window from the same page. After the first successful publish,
the policy stays active permanently.

### 3. First release: what to check

- **build** job: the tests pass and "Check that the package version matches the tag" succeeds.
- **publish** job: it runs in the `Release` environment (and waits for your approval if you added a
  reviewer). "Get a short-lived nuget.org API key" succeeds. If it fails, compare the policy fields
  with the repository, workflow file name, environment and `NUGET_USER`.
- "Push to nuget.org" reports the package as pushed, and the new version appears on
  <https://www.nuget.org/packages/Bars.Mvvm.FluentApi.Generator> after validation and indexing, which
  can take a few minutes.
- On nuget.org, **Trusted Publishing** now shows the policy as active.

### 4. Remove the old API key

After the first successful trusted publish:

1. On nuget.org, select your user name, choose **API Keys**, find the key used by this repository,
   and **Delete** it. A deleted key stops working immediately and cannot be restored.
2. On GitHub, go to **Settings > Secrets and variables > Actions** and delete the repository secret
   **`NUGET_API_KEY`**. No workflow uses it anymore.
