# HEM Congratulations

Birthday and anniversary cards for Hema Foundation, as its own portal with its own
database, users, roles, rights and profiles. (Moved out of the HemFoundation project.)

## Run

**Visual Studio 2022 / 2026:** open `HemCongratulations.sln`, then press F5.

**Command line:**

1. Install the .NET 10 SDK and PostgreSQL.
2. Check the connection in `appsettings.json` → `ConnectionStrings:DefaultConnection`
   (database `Hem_Congratulation`).
3. `dotnet run`

On start the app applies the EF Core migrations: the **database and all tables are
created automatically** the first time, and later migrations are applied the same way.

## First admin

Open the site. While there is no user, it opens **/Account/Setup** to create the first
admin (this page closes after that). Or set `Seed:AdminEmail`, `Seed:AdminPassword`
(and `Seed:AdminName`) before the first run.

## Users, roles, rights

* **Users** – admin adds users (name, email, mobile, role, password), edits them,
  turns them on / off. A user turned off, or given a new role / password, is logged out.
* **Roles & Rights** – add roles and tick View / Add / Edit / Delete / Export / Print
  for every page. The *Admin* role always has every right.
* **My profile** – every user edits their own details and photo and changes the password.

Login works with email or mobile, with a picture code (captcha) and a 5-try lock.

## Old data (optional)

`Data/Scripts/Optional_CopyDataFromHemFoundation.sql` copies the contacts and cards from
the old HemFoundation database (read only there). Then copy the photo folder
`App_Data/Congratulations` from the old site to this one.

## Settings

| Key | Meaning |
|---|---|
| `Captcha:Enabled` | picture code on the login page (default true) |
| `Captcha:Secret` | signing key for the picture code; set a long random text in production |
| `Congratulations:TimeZone` | business time zone (default Asia/Kolkata) |
| `Congratulations:TransliterateUrl` | Hindi typing service (default Google Input Tools) |

## New migration (developers)

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> -o Migrations
```
