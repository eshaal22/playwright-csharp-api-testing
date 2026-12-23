# 🎭 Playwright API Tests

API tests for a REST `users` resource, written in C# with Playwright and NUnit. They run against a local mock API served by json-server.

## ✨ Key Features

- **CRUD coverage:** one test each for `GET`, `POST`, `PUT`, `PATCH`, and `DELETE`
- **API-only testing:** uses Playwright's `APIRequestContext`, so no browser install is needed
- **Response checks:** asserts status codes, plus the returned `name` field in the `GET` test
- **Duplicate-safe `POST`:** skips users whose names already exist
- **Local mock backend:** data lives in a single `db.json` file

## 🛠️ Tech Stack

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![Playwright](https://img.shields.io/badge/Playwright-1.66.1-2EAD33)
![NUnit](https://img.shields.io/badge/NUnit-4.3.2-22B14C)
![json-server](https://img.shields.io/badge/json--server-1.0.0--beta.15-333333)

## 📁 Project Structure

```text
api-s/
├── Getapi.cs       # GET /users/1
├── PostAPI.cs      # POST /users
├── put.cs          # PUT /users/1
├── modify.cs       # PATCH /users/{id}
├── delete.cs       # DELETE /users/2
├── UnitTest1.cs    # Default NUnit template test
├── db.json         # Mock API data
├── api-s.csproj    # Target framework and packages
└── api-s.slnx      # Solution file
```

## 🚀 Setup & Installation

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org/)

**1. Clone the repository and restore packages**

```bash
git clone https://github.com/eshaal22/<repo-name>.git
cd <repo-name>
dotnet restore
```

**2. Set the starting data**

The tests change `db.json`, so replace its contents with this before each full run:

```json
{
  "users": [
    { "id": "1", "name": "Ali", "role": "Tester" },
    { "id": "2", "name": "Sara", "role": "Developer" },
    { "id": "3", "name": "Hira", "role": "Analyst" }
  ]
}
```

**3. Start the mock API** and leave it running

```bash
npx json-server@1.0.0-beta.15 db.json
```

**4. Run the tests** in a second terminal

```bash
dotnet test
```

No `.env` file is needed. The tests expect the API at `http://127.0.0.1:3000`.

## 📸 Usage / Screenshots

Run a single test by name:

```bash
dotnet test --filter "Name=APITest_GetResponse"
```

| Test | Request |
| --- | --- |
| `APITest_GetResponse` | `GET /users/1` |
| `APITest_PostResponse` | `POST /users` |
| `APITest_PutUser` | `PUT /users/1` |
| `APITest_ModifyName` | `PATCH /users/{id}` |
| `APITest_DeleteUser` | `DELETE /users/2` |

![Test Results](assets/test-results.png)
![Mock API](assets/mock-api.png)

## 👤 Author

**Eshaal Atif** — GitHub: [@eshaal22](https://github.com/eshaal22)
