# Contract Tests for SimpleMicroservice

## What Are Contract Tests?
Contract tests verify that the API behaves as expected from the perspective of a client or consumer. They check that the API endpoints, request/response formats, and status codes match the agreed contract, ensuring that any client using the API can rely on its behavior.

## What Do These Contract Tests Check?
The contract tests in this project (see `SimpleMicroservice.Tests/UnitTest1.cs`) perform a full lifecycle check for the `Item` resource:

- **Create**: Sends a POST request to `/items` to create a new item. Verifies that the response is `201 Created` and the item is stored.
- **Read**: Sends a GET request to `/items/{id}` to fetch the created item. Verifies that the response is `200 OK` and the correct item is returned.
- **Update**: Sends a PUT request to `/items/{id}` to update the item. Verifies that the response is `204 No Content` and the item is updated.
- **Read Updated**: Fetches the updated item and checks that the new data is present.
- **Delete**: Sends a DELETE request to `/items/{id}` to remove the item. Verifies that the response is `204 No Content`.
- **Read Deleted**: Attempts to fetch the deleted item and expects a `404 Not Found` response.

## Why Use Contract Tests?
- **Reliability**: Ensures the API contract is always met, so clients can trust the API's behavior.
- **Regression Safety**: Quickly detects breaking changes in endpoints, status codes, or data formats.
- **Documentation**: Serves as living documentation for how the API is expected to behave.
- **Consumer Confidence**: Enables teams to develop clients and services independently, knowing the contract is enforced by tests.

## How to Run
From the root of the repository:

```powershell
cd SimpleMicroservice.Tests
 dotnet test
```

All contract tests will run and report their results.

---

For more details, see the test code in `SimpleMicroservice.Tests/UnitTest1.cs`.
