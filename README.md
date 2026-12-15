# JC2-MP Remote Administrator

An unfinished C# administration client for Just Cause 2 Multiplayer. It includes a login window, a chat command parser, a player list and experimental UDP networking.

**Offline prototype. Authentication was unfinished. The archive opens the main form with a local placeholder administrator. It does not connect to a game server. Do not enter real credentials.**

## Building on Windows

Open the solution in Visual Studio with the .NET desktop workload. The original project targets .NET Framework 4.5. The verification workflow builds against the 4.8 targeting pack. From a Visual Studio Developer PowerShell, run the following in the repository root.

```powershell
msbuild (Get-ChildItem *.sln).FullName /restore /p:Configuration=Release /p:TargetFrameworkVersion=v4.8
```

## Archive notes

The first 16 commits replay the December 2013 history, including a recovered local commit from 20 December. Messages and dates are retained. Author contact details were normalised and login defaults and password persistence removed. Commit IDs therefore differ. The final historical snapshot incorporates uncommitted edits dated 4 January 2014.

The reconstructed working copy uses the final source timestamp as its author date. Its committer date records the 2026 recovery.

Archived by Robert O’Leary in 2026. MIT licence for the project code. Third-party libraries retain their own licences.

## Windows preview

![Restored Windows client with fictional players and sample chat generated offline.](docs/preview.png)

Restored Windows client with fictional players and sample chat generated offline.
