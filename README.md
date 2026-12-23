# 🎭 Playwright C# API Testing

![C#](https://img.shields.io/badge/C%23-239120)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![Playwright](https://img.shields.io/badge/Playwright-1.66.1-2EAD33)
![NUnit](https://img.shields.io/badge/NUnit-4.3.2-22B14C)
![JSON Server](https://img.shields.io/badge/JSON%20Server-1.0.0--beta.15-333333)

Automated REST API CRUD tests using Playwright for .NET and NUnit, run against a local JSON Server mock API.

## 🔄 CRUD Operations

Base URL: `http://127.0.0.1:3000`

| File | HTTP Method | Operation | Description |
| --- | --- | --- | --- |
| `PostAPI.cs` | `POST` | Create | Adds new users to `/users`, skipping names that already exist |
| `Getapi.cs` | `GET` | Read | Fetches `/users/1` and expects `200` and the name `Ali` |
| `put.cs` | `PUT` | Full update | Replaces `/users/1` with `Ali Updated`, `Senior Tester` |
| `modify.cs` | `PATCH` | Partial update | Finds "Hira" (`/users/3`) and changes only the name to `Hira Khan` |
| `delete.cs` | `DELETE` | Delete | Removes `/users/2` and expects `200` or `204` |

## 🛠️ Tech Stack & Project Structure

- **Language:** C# / .NET 10
- **API client:** Microsoft.Playwright (`APIRequest`)
- **Test framework:** NUnit
- **Mock API:** JSON Server

```text
playwright-csharp-api-testing/
├── PostAPI.cs      # POST test
├── Getapi.cs       # GET test
├── put.cs          # PUT test
├── modify.cs       # PATCH test
├── delete.cs       # DELETE test
├── UnitTest1.cs    # Default starter test
├── db.json         # Mock database (users)
├── api-s.csproj    # Project file
└── api-s.slnx      # Solution file
```

## 🚀 Setup & Running Tests

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org/)

**1. Clone and restore**

```bash
git clone https://github.com/eshaal22/playwright-csharp-api-testing.git
cd playwright-csharp-api-testing
dotnet restore
```

**2. Check the starting data**

The tests change `db.json`, so make sure it contains this before each run:

```json
{
  "users": [
    { "id": "1", "name": "Ali", "role": "Tester" },
    { "id": "2", "name": "Sara", "role": "Developer" },
    { "id": "3", "name": "Hira", "role": "Analyst" }
  ]
}
```

**3. Start JSON Server** and leave it running

```bash
npx json-server@1.0.0-beta.15 db.json --port 3000
```

**4. Run the tests** in a second terminal

```bash
# All tests
dotnet test

# GET
dotnet test --filter "FullyQualifiedName~APITest_GetResponse"

# PUT
dotnet test --filter "FullyQualifiedName~put"

# PATCH
dotnet test --filter "FullyQualifiedName~modify"

# DELETE
dotnet test --filter "FullyQualifiedName~APITest_DeleteUser"
```

## 🧪 Test Results (JSON Outputs)

The `users` data in `db.json` after running these tests one at a time, in this order, from the starting data.

**1. After `PUT`** (`put.cs`): user `1` is replaced

```json
[
  { "id": "1", "name": "Ali Updated", "role": "Senior Tester" },
  { "id": "2", "name": "Sara", "role": "Developer" },
  { "id": "3", "name": "Hira", "role": "Analyst" }
]
```

**2. After `PATCH`** (`modify.cs`): user `3` has a new name and the same role

```json
[
  { "id": "1", "name": "Ali Updated", "role": "Senior Tester" },
  { "id": "2", "name": "Sara", "role": "Developer" },
  { "id": "3", "name": "Hira Khan", "role": "Analyst" }
]
```

**3. After `DELETE`** (`delete.cs`): user `2` is removed

```json
[
  { "id": "1", "name": "Ali Updated", "role": "Senior Tester" },
  { "id": "3", "name": "Hira Khan", "role": "Analyst" }
]
```

A full `dotnet test` run also includes `POST`, so its final `db.json` contains more users.

## 🩺 Troubleshooting

**`EADDRINUSE`: port 3000 is busy**

JSON Server may already be running in another terminal; stop it with `Ctrl+C`. Otherwise, find and stop the process (Windows):

```powershell
netstat -ano | findstr :3000
taskkill /PID <PID> /F
```

**`404 Not Found`**

The user isn't in `db.json`, usually because an earlier run deleted user `2`. Restore the starting data from step 2, and make sure every user has an `id`, written as a string (`"2"`, not `2`) to match the tests.

**`json-server` is not recognized**

It isn't installed globally. Run it through `npx`, as in step 3.

## 👤 Author

**Eshaal Atif** — [github.com/eshaal22](https://github.com/eshaal22)
