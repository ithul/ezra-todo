# Ezra Todo

A fullstack task management application built with .NET Core (backend) and React/TS (frontend).

---

## Prerequisites

- [.NET SDK 8+](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org)

---

## Setup and Running

### Backend

```bash
cd backend/TodoApi
dotnet run
```

The API will be available at the port shown in terminal output (e.g. `http://localhost:5232`).

### Frontend

```bash
cd frontend
cp .env.example .env    # set VITE_API_URL to match your backend port
npm install
npm run dev
```

App will be available at `http://localhost:5173`.

---

## Running Tests

### Backend unit tests

```bash
cd backend
dotnet test
```

### Frontend e2e tests

Requires the backend to be running first.

```bash
cd frontend
npm run test:e2e        # headless
npm run test:e2e:ui     # visual/interactive mode
```

---

## Project Structure

```
ezra-todo/
├── frontend/
│   ├── src/
│   │   ├── api/                           # API client layer
│   │   ├── components/                     
│   │   ├── hooks/                         # Reusable notification state hook
│   │   ├── types/                         # Shared TypeScript types
│   │   ├── App.tsx                        # Root component, state and mutations
│   │   └── main.tsx                       # Entry point, providers
│   └── tests/e2e/                         # Playwright integration tests
└── backend/
    ├── TodoApi/
    │   ├── Controllers/                   # HTTP layer — routing and response shaping
    │   ├── Services/                      # Business logic
    │   ├── Models/                        # EF Core entities
    │   ├── DTOs/                          # Request/response shapes
    │   ├── Data/                          # DbContext
    │   └── Middleware/                    # Global exception handling
    └── TodoApi.Tests/
        ├── Helpers/                       # DbContext factory for test isolation
        └── Services/                      # xUnit service tests
```

---

## API Reference

| Method   | Route            | Description               |
|----------|------------------|---------------------------|
| `GET`    | `/tasks`         | Get all tasks             |
| `GET`    | `/tasks/{id}`    | Get task by id            |
| `POST`   | `/tasks`         | Create a task             |
| `PUT`    | `/tasks/{id}`    | Update a task             |
| `DELETE` | `/tasks/{id}`    | Delete a task             |
| `GET`    | `/health`        | Health check              |
| `DELETE` | `/testing/reset` | Reset database (dev only) |

---

## Design and Engineering Notes

### Architecture decisions

**Controller and Service layer separation**

When deciding on the layers for the backend architecture, and with my limited .net experience, I looked at two common options. Just a Controller which would work for a small, quick, POC. Or a Controller with a Service layer (MSC). While initially I thought to keep the architecture simple, the boilerplate for abstracting to a service layer when the app is so simple wouldn’t be much extra work. And since the project ask is for a 'Production MVP' rather than a POC, the service layer will be in place for any future scaleability and will make the core logic more testable.

**DTOs separate from the database model**

Using Data Transfer Objects to to explicitly control the shape of requests and responses is just a good practice. It abstracts the api entrypoints from the database schema and protects potentially sensitive data from leaking into the responses. And assuming this is a production app that will continue to grow, this abstraction layer gives a bit more flexibility as requests become more varied and complex.

**EF Core in memory over SQLite**

I chose to use EF Core in memory for this small project since has zero setup, no database file to manage, and anyone can clone the project and immedialty get up and running with `dotnet run`. EF Core by default looks to be mostly database agnostic and switching to a persistent store looks to be a couple simple changes to `Program.cs` and adding a migration.

**State management**

When choosing the state management structure, both ui state and server state matter. So I went with a combination of React Query for easy server state handling, and built in useState hooks for ui. This lets us offload relevant state to the server, lessens the amount of useState hooks needed, and helps to avoid useEffect calls.

### Testing approach

**Backend tests with xUnit and EF Core in memory**

Reading up on .NET testing there were a couple of options. Moq + EF Core DbContext looked to be complex and a bit overkill for this project. Many .NET developers pointed out how difficult mocking DbContext is and consider it an antipattern.

So I went with xUnit + EF Core which is much simpler, plenty good for the simple logic of this project, and provides good isolation since you can give each test it's own in memory db instance.

**Playwright for frontend tests**

Due to the simple nature of the frontend and noticeably little viable code for unit testing, I chose to use playwright for ui testing. This was my first time getting to use playwright and it is pretty clean. It spins up its Chromium browser and has a `ui` option to run the tests from a gui where you can watch the tests happen. And like most ui frameworks, we needed a `testing/reset` endpoint to clear the db and ensure isolation.

---

### Tradeoffs and assumptions

**Data doesn't persist on server restart.** 

For this simple project, an in memory store was more than enough, and since I'm new to .NET, this was a good way to interact with an ORM that was designed for .NET. And as mentioned earlier, switching to a persistent store should be simple.

**Single user and no authentication.** 

For an MVP assignment that runs locally, uses a non persistent store, and to not over engineer, I opted out of adding support for true users and thus Authentication. I would also want to spend more time reading up on .NET best practices for managing users and auth, which felt out of scope.

**No pagination.** 

`GET /tasks` returns all tasks. For a simple local todo app this is fine, but it would become a problem at scale. But this is something that is solved everywhere and I'm sure .NET has it's version of it. Some form of simple limit/offset query params and frontend pagination based on scroll or user input

**The `/testing/reset` endpoint is always available.** 

In a real deployment this would either be removed entirely or wrapped in an environment check to ensure it can't be called in production.

---

### Future implementations

**Authentication and User implementation.** 

This would require a few things, like a Users table, a foreign key of Tasks, and scoping queries based on an authenticated user. Auth would probably be a part of a larger framework like OAuth2, or a simple JWT based auth within the middleware on the api. The front end would then need a login flow and token storage/management.

**Persistent database.** 

Since it should be simple to make this change in the future, I looked up the specific change to make. Swap `UseInMemoryDatabase` for `UseSqlite` or `UseNpgsql` in `Program.cs` and add EF Core migrations...and that's pretty much it. if all you want is a simple persistent Db then SQLite would be fine. But if the ask is to scale much larger and support many users, then Postgres is much more applicable.

**Multiple todo lists.** 

Currently this is just a single list, personal app. The steps to support multiple are fairly clear. A `TaskLists` table with a one to many relationship to `Tasks`. Nested api routes scoped by the tasklist like: `/tasklists/{id}/tasks`, and some ui for tasklist CRUD and navigation. A sidebar, popup, or whatever the designs called for. I did go down the road of implementing this for a bit (you'll see a revert of the backend changes in the git history). The backend changes came together pretty quickly. But the frontend changes were pretty fiddly and this would complicate the state management enough to see this as out of scope.

If this were a real on the job project, deciding the overall structure and expected scalability with stakeholders and PM's before development would be important. Then we could avoid over engineering if not needed, or expand the scope to avoid a large structural change later.

**Pagination.** 

This was discussed above but general limit/offset implementation on `GET /tasks`. And actually, React Query has a hook `useInfiniteQuery` that manages a lot of the frontend data state for pagination and infinite scrolling.

---

### General thoughts

This was a very interesting technical assessment and I enjoyed getting some experience in .NET. It was nice to see how smooth .NET + REACT development was in modern vscode with proper devkit extensions. I also appreciated how well React with TS paired with the backend. I used Claude to scaffold and help sort out .NET structure, syntax, and debugging. And I made a point to go slowly and manually since it was a good chance to learn how .NET comes together. I had a fun time working on this and I hope to hear back!