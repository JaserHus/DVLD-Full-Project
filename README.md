# DVLD — Driving and Vehicle License Department

DVLD is a C# Windows Forms application for managing driving license applications, tests, and license records. It uses SQL Server to store people, drivers, users, and licensing data.

## Features

- Manage people, driver records, and user accounts.
- Process local driving license applications and issue first-time licenses.
- Schedule vision, written, and road tests and record their results.
- Issue international driving licenses and view a driver's license history.
- Renew licenses and replace lost or damaged licenses.
- Detain licenses and manage their release.
- Manage application types, test types, and fees.

## Technologies

- C# and Windows Forms
- .NET Framework 4.7.2
- Microsoft SQL Server
- Visual Studio
- MSTest

## Project Structure

| Project | Responsibility |
| --- | --- |
| [DVLD](DVLD/) | Windows Forms user interface. |
| [DVLD_Business](DVLD_Business/) | Business rules for applications, licenses, tests, and authentication. |
| [DVLD_DataAccess](DVLD_DataAccess/) | SQL Server queries and database access. |
| [DVLD.Tests](DVLD.Tests/) | MSTest project. |

## Getting Started

1. Install Visual Studio on Windows with the **.NET desktop development** workload and the **.NET Framework 4.7.2 Developer Pack** or targeting pack.
2. Clone the repository and open [DVLD.sln](DVLD.sln).
3. Restore a compatible DVLD development database on SQL Server. Obtain the database separately from this repository.
4. Configure the database connection in [ConnectionWithDatabase.cs](DVLD_DataAccess/ConnectionWithDatabase.cs). Keep real credentials out of Git.
5. Set **DVLD** as the startup project, build the solution, and press **F5**.
6. Sign in with an active user account. If your database still has plaintext passwords, follow the steps below before signing in.

## Password Hashing

This project uses SHA-256 as part of its password hashing implementation. The application stores the result as a 64-character hexadecimal string, so the `dbo.Users.Password` column must be at least 64 characters wide.

If you restore an older development database with plaintext passwords, back it up first. Then reset those passwords or migrate the known plaintext values once using [clsPasswordHasher](DVLD_Business/clsPasswordHasher.cs). Leave existing hashes as they are. After migration, users can sign in with their original passwords.

For production password storage, use a maintained implementation of a salted password-hashing algorithm such as Argon2id or PBKDF2.
