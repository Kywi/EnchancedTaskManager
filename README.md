# Enhanced Task Manager

A small Windows utility for finding and killing processes by **process name** or **owning user**.

It came out of a real need: on a shared server you sometimes have to take down every instance of a program before you can update or service it. The trouble is that several users may be connected to that server and each running their own copy of the app. The built-in Task Manager doesn't make it easy to filter all of those instances down and kill them in one go — this tool does.

## What it does

- Lists every running process with its **Name**, owning **User**, and **PID**.
- Filter the list by process name (e.g. show only `1cv7s` instances).
- Filter the list by user name (e.g. show everything a given user is running).
- Select one or more rows and kill them all at once.
- Sort by any column (Name, User, Id).

A typical workflow: search for the process you're about to update, see who's holding it open, select the rows, and hit **Kill processes**.

## Screenshot of the layout

```
+-------------------------------+   Find by process name
|  Name      User      Id       |   [ 1cv7s        ] [Find] [X]
|  ...       ...       ...       |
|  ...       ...       ...       |   Find by user name
|                               |   [             ] [Find] [X]
|                               |
|                               |   [     Kill processes     ]
+-------------------------------+
```

## Usage

1. Run the app **as Administrator**. Reading process owners and killing processes that belong to other users requires elevated rights.
2. To find by process name: type part of the name in the **Find by process name** box and click **Find**. Matching is a substring match, so `chrome` matches `chrome`, `chrome.exe`, etc.
3. To find by user name: type part of the user name in the **Find by user name** box and click **Find**.
4. Click the **X** next to a box to clear it and reload the full list.
5. Select the rows you want to stop (click cells; you can select across multiple rows) and click **Kill processes**. The grid reloads afterwards so you can confirm they're gone.

## How it works

Process owners aren't exposed directly by `Process.GetProcesses()`, so the app opens each process token, reads the owner SID via the Win32 token APIs (`OpenProcessToken` / `GetTokenInformation`), and resolves it to an account name with `LookupAccountSid`. Processes whose token can't be opened (system processes, or anything above the current privilege level) are simply skipped.

## Build

- **Windows** with **.NET Framework 4.6+** and Windows Forms.
- Open `EnchancedTaskManager.sln` in Visual Studio and build, or use MSBuild.

NuGet dependencies (restored automatically):

- [NWin32](https://www.nuget.org/packages/NWin32/) — Win32 API wrappers (`OpenProcessToken`, `LookupAccountSid`, etc.)
- [NStandard](https://www.nuget.org/packages/NStandard/) — small helper extensions
- [Native](https://www.nuget.org/packages/Native/)

```sh
msbuild EnchancedTaskManager.sln /t:Restore,Build /p:Configuration=Release
```

The build produces `EnchancedTaskManager.exe`.

## Notes and limitations

- Windows only — it relies on Win32 APIs and Windows Forms.
- Killing a process is immediate and gives the app no chance to save state. Make sure you've picked the right rows.
- Without administrator rights you'll see fewer user names resolved and won't be able to kill processes owned by other accounts.
