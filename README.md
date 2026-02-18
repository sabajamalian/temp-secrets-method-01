# ConsoleApp1 for GIT Secret Example

A .NET Framework 4.8 console application that demonstrates how to keep sensitive configuration files (such as `App.config` containing database connection strings) out of source control by using GPG symmetric encryption.

---

## How It Works

The application reads a SQL Server connection string from `App.config` at runtime. Because `App.config` contains sensitive information (connection strings, credentials, etc.), it is listed in `.gitignore` and **never committed** to the repository.

Instead, an encrypted copy — `App.config.gpg` — is committed. Team members decrypt this file locally using a shared password that is distributed **offline** (in person, phone call, secure chat, etc.).

### Files Overview

| File | Tracked in Git? | Description |
|------|-----------------|-------------|
| `App.config` | **No** (git-ignored) | The actual configuration file used at runtime. Contains sensitive data. |
| `App.config.gpg` | **Yes** | The GPG-encrypted version of `App.config`. Safe to commit. |

---

## Installing GPG on Windows

### Option 1: Gpg4win (Recommended)

1. Download the latest installer from [https://www.gpg4win.org/download.html](https://www.gpg4win.org/download.html).
2. Run the installer. The default components are sufficient — at minimum ensure **GnuPG** is selected.
3. Complete the installation wizard.
4. Open a new **Command Prompt** or **PowerShell** window and verify the installation:

   ```
   gpg --version
   ```

   You should see output similar to:

   ```
   gpg (GnuPG) 2.x.x
   ```

### Option 2: Install via winget

```powershell
winget install GnuPG.GnuPG
```

After installation, restart your terminal and verify with `gpg --version`.

### Option 3: Install via Chocolatey

```powershell
choco install gpg4win
```

> **Note:** After installing via any method, you may need to close and reopen your terminal (or Visual Studio) for the `gpg` command to be available on your `PATH`.

---

## Encrypting App.config (When Configuration Changes)

When you update `App.config` and need to share the changes with the team, re-encrypt it:

```powershell
gpg --symmetric --cipher-algo AES256 .\App.config
```

- You will be prompted to enter and confirm a passphrase.
- This produces (or overwrites) `App.config.gpg` in the same directory.
- Use the **shared team password** so that all team members can decrypt it.
- Commit the updated `App.config.gpg` to the repository.

---

## Decrypting App.config (First-Time Setup / After Pulling Changes)

After cloning the repository or pulling an updated `App.config.gpg`, decrypt it:

```powershell
gpg -d --output .\App.config .\App.config.gpg
```

- You will be prompted for the passphrase. Enter the shared team password.
- This produces `App.config` in the project directory, ready for the application to use.

> **Tip:** If you omit `--output .\App.config`, GPG will print the decrypted content to the console instead of writing it to a file.

---

## Quick-Start Guide for New Team Members

1. **Install GPG** — follow one of the installation options above.
2. **Clone the repository:**

   ```
   git clone <repository-url>
   ```

3. **Obtain the shared passphrase** from a team member (offline / in person).
4. **Decrypt the configuration file:**

   ```powershell
   cd "ConsoleApp1 for GIT Secret Example"
   gpg -d --output .\App.config .\App.config.gpg
   ```

5. **Open the solution** in Visual Studio and build/run as normal.
6. **After updating `App.config`** — whenever you change connection strings or other settings in `App.config`, re-encrypt and commit the updated file:

   ```powershell
   cd "ConsoleApp1 for GIT Secret Example"
   gpg --symmetric --cipher-algo AES256 .\App.config
   ```

   Enter the **shared team password** when prompted, then commit the new `App.config.gpg`:

   ```powershell
   git add App.config.gpg
   git commit -m "Update encrypted App.config"
   ```

---

## GitHub Actions — Build on Demand

A GitHub Actions workflow (`.github/workflows/build.yml`) is included so you can compile the project and download the executable directly from GitHub without needing Visual Studio installed locally.

### Prerequisites

The GPG passphrase must be stored as a **GitHub repository secret** named `gpg_passphrase`.

To add or update the secret:

1. Go to your repository on GitHub.
2. Navigate to **Settings → Secrets and variables → Actions**.
3. Click **New repository secret** (or update the existing one).
4. Set the name to `gpg_passphrase` and paste the shared team passphrase as the value.

### Running the Workflow

1. Go to your repository on GitHub.
2. Click the **Actions** tab.
3. Select the **Build and Publish** workflow in the left sidebar.
4. Click **Run workflow** → choose the branch → click the green **Run workflow** button.
5. Once the run completes, open it and scroll to the **Artifacts** section.
6. Download **ConsoleApp1-Release** — this ZIP contains the compiled executable and all supporting files.

### What the Workflow Does

| Step | Description |
|------|-------------|
| Checkout | Clones the repository. |
| Decrypt App.config | Uses `gpg` with the `gpg_passphrase` secret to decrypt `App.config.gpg` into `App.config`. |
| Setup MSBuild | Adds MSBuild to the runner PATH (needed for .NET Framework 4.8). |
| Build | Compiles the solution in **Release** configuration. |
| Upload artifact | Publishes the `bin\Release\` output so it can be downloaded from the Actions tab. |

---

## Important Reminders

- **Never commit `App.config`** — it is git-ignored for a reason. Always commit the encrypted `App.config.gpg` instead.
- **Re-encrypt after changes** — if you modify `App.config`, run the encryption command and commit the new `.gpg` file.
- **Share the passphrase offline only** — do not put it in chat logs, emails, or documentation that could be compromised.
- **Keep GPG updated** — periodically update your GPG installation to get security patches.
