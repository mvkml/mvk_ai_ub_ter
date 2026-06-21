# Build Fix — Windows MAX_PATH Error
**Date:** 2026-06-02
**Project:** df_ub_process (Azure Durable Functions — C# .NET 8)
**Status:** Resolved

---

## Error

```
Worker runtime cannot be 'None'. Please set a valid runtime.
```

Followed by:

```
error MSB3030: Could not copy the file
  "...\df_ub_process\df_ub_process\df_ub_process\obj\Debug\net8.0\
   WorkerExtensions\bin\Release\net8.0\runtimes\win\lib\netstandard2.0\
   System.Security.Cryptography.ProtectedData.dll"
because it was not found.
```

---

## Root Cause

**Windows MAX_PATH limit (260 characters) exceeded.**

The Visual Studio project was created with the default triple-nested folder structure:

```
df_ub_process\          ← solution folder
  df_ub_process\        ← solution file folder (.vs/)
    df_ub_process\      ← project folder (.csproj)
      obj\Debug\net8.0\WorkerExtensions\bin\Release\net8.0\
        runtimes\win\lib\netstandard2.0\
          System.Security.Cryptography.ProtectedData.dll
```

Adding `Microsoft.Azure.Cosmos` NuGet package introduced a transitive dependency on
`System.Security.Cryptography.ProtectedData`. The MSBuild `WorkerExtensions`
intermediate project copies this DLL to a nested path under `obj\`.

**Total path length: 263 characters — 3 over the 260 limit.**

Windows reports the file as "not found" for any path exceeding MAX_PATH, which is
why MSB3030 says the DLL was not found even though the file existed on disk.

The Functions host then failed to initialise and showed the generic
"Worker runtime cannot be 'None'" error because the function DLL was never built.

---

## Fix Applied

### File Created: `Directory.Build.props`

**Location:** `df_ub_process\df_ub_process\df_ub_process\Directory.Build.props`

```xml
<Project>
  <PropertyGroup>
    <BaseIntermediateOutputPath>$(TEMP)\dfu_ubp\obj\</BaseIntermediateOutputPath>
  </PropertyGroup>
</Project>
```

This redirects the MSBuild intermediate output (`obj\`) from the deep project path
to `%TEMP%\dfu_ubp\obj\`, reducing the longest path to ~170 characters.

**Why `Directory.Build.props` and not `df_ub_process.csproj`?**
MSBuild requires `BaseIntermediateOutputPath` to be set *before* `Microsoft.Common.props`
is imported. Setting it inside a `.csproj` file is too late in the evaluation order.
`Directory.Build.props` is evaluated first, making it the correct location.

---

## Steps to Reproduce the Fix

```bash
# 1. Create Directory.Build.props (done above)

# 2. Delete stale obj\ folder (it has files from the broken build)
Remove-Item -Recurse -Force .\obj

# 3. Delete any partial TEMP output
Remove-Item -Recurse -Force "$env:TEMP\dfu_ubp"

# 4. Clean restore and build
dotnet restore
dotnet build
```

---

## Build Result After Fix

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## Permanent Alternative (requires Admin)

If you want to remove the path limit entirely for the machine:

**Option A — PowerShell (Admin):**
```powershell
Set-ItemProperty `
  -Path 'HKLM:\SYSTEM\CurrentControlSet\Control\FileSystem' `
  -Name 'LongPathsEnabled' `
  -Value 1 -Force
```

**Option B — Windows Settings:**
Settings → System → For Developers → Enable long file paths → On

After enabling, restart any open terminals or Visual Studio.

---

## Files Affected

| File | Change |
|------|--------|
| `df_ub_process.csproj` | No change needed (setting belongs in Directory.Build.props) |
| `Directory.Build.props` | **Created** — redirects obj\ to %TEMP%\dfu_ubp\obj\ |
| `obj\` folder | Deleted (stale build artifacts — regenerated on next build) |

---

## Notes for Future Developers

- The `df_ub_process\df_ub_process\df_ub_process` triple-nesting is standard Visual Studio
  solution structure (solution folder / .sln folder / project folder all share the name).
- Any NuGet package that adds transitive `runtimes\win\lib\netstandard2.0\` DLLs will
  hit this limit given this folder depth.
- The `Directory.Build.props` fix is transparent — VS and `dotnet` both pick it up
  automatically without any project file changes.
- `%TEMP%\dfu_ubp\obj\` is NOT committed to git (it lives in the user temp folder).
  The `obj\` folder is already in `.gitignore`.
