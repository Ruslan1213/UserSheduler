# Task Scheduler API (Test Assignment)

## Overview
A simple web API for managing users and tasks.  
The main feature is a periodic scheduler that **reassigns all active tasks to random users every 2 minutes** according to several rules.

## Technologies
- **.NET 8 / ASP.NET Core**
- **EF Core** (PostgreSQL)
- **CQRS **
- **BackgroundService** for scheduling
- **Unit of Work** for transactional consistency

## How to Run
1. Clone the repository
   ```bash
   git clone ...
   ```
2. Apply migrations
   ```bash
   dotnet ef database update
   ```
3. Start the service
   ```bash
   dotnet run
   ```
Or use Docker:
```bash
    docker-compose up --build
```
4. You need to install postgres and then run the Update Database command

Once started, the scheduler will run every 2 minutes to reassign tasks.

## Business Rules

1. **Users**
   - Each has a unique name.
   - Can have up to 3 active tasks at the same time (per iteration).

2. **Tasks**
   - Have a unique title and status (`Waiting`, `InProgress`, `Completed`).
   - When created, a task is automatically assigned to a user if available.
   - If no users exist, it stays in `Waiting` state.

3. **Assignment**
   - A new **iteration** is created every 2 minutes.
   - A task cannot be assigned to the same user as in the current or previous iteration.
   - Eventually, each task must be assigned to every user at least once in round.
   - Once all users have received the task, it is marked as `Completed`.

4. **User Deletion**
   - For simplicity, cascade delete is used. If a user is deleted, their assignments are removed as well.
   - This follows the KISS principle for this test task.

---

## Architecture

### CQRS + MediatR
- **Queries**: fetching tasks, users, and histories.
- **Commands**: assigning, completing, updating status, adding history.
- Improves testability and separation of concerns.

### Unit of Work
- Ensures atomic commits per task processing.

### Iterations
- Every reassignment is recorded in a history table.
- The "3 tasks per user" limit is counted **within the current iteration only**, since old assignments expire.

---

## Key Decisions

- **Iterations as atomic state**  
  The 3-task limit is calculated only for the current iteration. Previous iterations don’t count since all assignments are reset every 2 minutes.

- **User deletion**  
  Implemented with hard delete and cascade relations. Keeps things simple.  
  In a production system, soft delete with `IsActive` flag could be used.

- **Randomization**  
  Implemented via `ORDER BY NEWID()` / `Guid.NewGuid()`.  
  This is not optimal for large sets but works fine here. In production, a better randomization strategy would be applied.

- **Transactional integrity**  
  Task state changes and history inserts are committed atomically via `UnitOfWork.CommitAsync`.


- **Performance**  
  Multiple Mediator calls per task may cause overhead.  
  In production: batch queries, in-memory distribution, bulk inserts. There was not enough time to realize everything I wanted :(
---

## BackgroundService

The scheduler runs inside a `BackgroundService`.

```csharp
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        time = new(TimeSpan.FromMinutes(_options.Value.CheckIntervalInMinutes));

        while (await time.WaitForNextTickAsync(stoppingToken))
        {
            if (!await _lock.WaitAsync(0, stoppingToken))
            {
                _logger.LogWarning("Previous scheduling iteration is still running. Skipping this tick.");
                continue;
            }

            try
            {
                using var scope = _serviceProvider.CreateScope();
                await SheduleWorks(scope.ServiceProvider.GetRequiredService<IMediator>(),
                    scope.ServiceProvider.GetRequiredService<IUnitOfWork>(),
                    scope.ServiceProvider.GetRequiredService<IOptions<ShedulerConfiguration>>(),
                    stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occurred while processing the WorkSheduler - {ex}", ex);
                throw;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
```

This ensures:
- If an iteration takes < 2 minutes → wait the remainder.
- If it takes longer → next iteration is skipped immediately but never in start parallel.

---

## Possible Improvements (Production-Ready)

1. Add **distributed lock** to avoid multiple schedulers running concurrently across instances.
2. Optimize random selection (remove `ORDER BY NEWID()`, replace with more efficient approach).
3. Improve performance with batch processing and inserts.
4. Add integration tests for rules:
   - no more than 3 tasks per user,
   - tasks assigned to all users at least once,
   - new users also receive tasks,
   - tasks completed correctly.

---

# Task Management API

This project implements a simple web API for managing **Users** and **Tasks (Works)** with automated reassignments every 2 minutes.  
The system is designed using **CQRS** and **PostgreSQL** for clarity, scalability, and consistency.

---

## Why CQRS

I chose **CQRS (Command Query Responsibility Segregation)** because this task naturally splits into two flows:  

- **Queries** – reading current state (works, users, iterations). These operations are highly optimized for reads.  
- **Commands** – performing state changes (assign work, complete work, create iteration). These operations require transactional consistency.  

Using CQRS makes the solution easier to extend and reason about:
- Read side can be optimized for reporting, statistics, and API consumers.  
- Write side focuses on enforcing business rules (limits, iteration rules, completion rules).  
- Commands and queries stay simple and single-purpose, which matches the "clear rules" nature of the assignment.  

---

## Why PostgreSQL

I chose **PostgreSQL** as the database for several reasons:  

- **Reliability**: battle-tested relational database with strong transactional guarantees.  
- **Rich SQL support**: complex queries (with filtering, ordering, distinct counts) are easier to express and optimize in SQL.  
- **Scalability**: PostgreSQL handles medium to large workloads well.  
- **Extensions**: support for JSONB and advanced indexing could be useful if requirements grow (audit, history, reporting).  
- **Developer familiarity**: widely known and supported by EF Core.  

For this case, PostgreSQL fits perfectly: it gives both consistency (critical for task assignment rules) and performance (aggregations, joins, ordering).  

---

## Tests

I added **unit and integration tests** to validate the most critical rules:  

- **AssignWorkToUserCommand** – ensures that users are not reused within previous iterations, limits per user are respected, and randomization works.  

---

## Code Structure Explanation

###  `SheduleWorks`
- Orchestrates the scheduling iteration.  
- Fetches works, previous iterations, creates a new iteration, counts users.  
- Immediately completes works that reached the "all users assigned" condition.  
- Iterates over remaining works, assigns users if possible, updates statuses, and saves history.  
- **Improvement**: still sequential (N+1 problem for many works), could be optimized with batch inserts/updates.  

### 2. `GetWorkInfoQuery`
- Reads active works (`!= Completed`).  
- Projects minimal info (`Id`, `State`, `UsersCount`) and sorts by least assigned users.  
- **Improvement**: can preload more fields (Priority, AssignedUserId) to avoid extra queries later.  

### 3. `GetPreviosIterations`
- Reads the last N iteration IDs.  
- Keeps rule enforcement simple: no user reuse from the last iteration(s).  

### 4. `AssignWorkToUserCommand`
- Core business logic:  
  - If `ShouldFinishWorkQuery` says "done" → complete work.  
  - Else tries to assign a new user via `GetAvailableUserQuery`.  
  - Updates status accordingly.  
- **Improvement**: assignment query uses `Guid.NewGuid()` for randomization, which is correct but can be slow on large sets. Alternative: random pick in memory after ordering.  

### 5. `ShouldFinishWorkQuery`
- Checks if all users have been assigned to this work.  
- Compares `UniqueUsersCount` vs `TotalUsersCount`.  
- **Improvement**: requires filtering active users (deleted/inactive users should not be counted).  

### 6. `GetAvailableUserIdAsync`
- Selects a candidate user with these rules:  
  - Not assigned in previous iterations.  
  - Not exceeding max works in current iteration.  
  - Priority: fewer assignments in this iteration → fewer total assignments → random tie breaker.  
- **Improvement**: could be optimized by preloading all users and doing assignment in memory for many works instead of querying per work.  

### 7. `CreateUserWorkHistoriesCommand`
- Saves new user assignments and commits changes.  
- Uses `UnitOfWork` to group with status changes.  
- **Improvement**: batch save would reduce DB round trips.  

---

## Known Trade-offs

- **N+1 queries**: current implementation executes multiple queries per work. Works fine for small scale, but for hundreds of works performance will degrade.  
- **Randomization**: `Guid.NewGuid()` in SQL ensures fairness but can be inefficient; could be replaced by random ordering in application code.  
- **BackgroundService**: scheduling interval is safe (single runner), but needs a lock/flag to ensure no overlap if execution > 2 minutes.  
- **User deletion**: I used cascade delete for simplicity (KISS principle), which removes history as well. In real systems, soft delete or historical preservation is usually better.  


## Summary
The solution implements all test requirements.  
The chosen architecture (CQRS ) improves readability and testability.  
Known trade-offs (performance, concurrency) are documented, and potential improvements are described.  
