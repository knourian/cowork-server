# cowork-server

An ASP.NET Core API for booking shared meeting rooms. The booking handler holds a semaphore for a room and date while it checks for overlap and saves the reservation. That semaphore is shared by requests in one API process, not by multiple API instances.

## Run locally

Use an x86-64 machine with Docker, the .NET 8 SDK (tested with 8.0.428), Bash, OpenSSL, and curl. Check that `dotnet --version` reports `8.0.x` in the checkout; newer SDKs can enable analyzer rules this project treats as errors. Ports `14333` and `8051` must be free. This setup binds both services to loopback and uses a disposable database. Do not use it as a production configuration.

```bash
git clone https://github.com/knourian/cowork-server.git
cd cowork-server

export MSSQL_SA_PASSWORD="Aa1!$(openssl rand -hex 18)"
docker run --detach --rm --name cowork-quickstart \
  -p 127.0.0.1:14333:1433 -e ACCEPT_EULA=Y -e MSSQL_PID=Developer \
  -e MSSQL_SA_PASSWORD mcr.microsoft.com/mssql/server:2022-latest
```

Run the following until it returns `1`. SQL Server can take a short time to accept connections.

```bash
docker exec cowork-quickstart bash -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -l 3 -Q "SET NOCOUNT ON; SELECT 1"'
```

In the same terminal, choose a throwaway admin password with at least eight characters, including an uppercase letter, a lowercase letter, a digit, and a symbol. Keep it handy for the booking check. The API applies migrations and seeds the admin and three rooms at startup. Redis and SMTP are not needed for this check.

```bash
read -r -s -p 'Local admin password: ' AdminUserSeed__Password
printf '\n'
export AdminUserSeed__Password
export AdminUserSeed__Username=cowork-demo AdminUserSeed__Email=cowork-demo@example.test
export AdminUserSeed__NeedSeed=true JwtConfig__Secret="$(openssl rand -hex 32)"
export ConnectionStrings__DefaultConnection="Server=127.0.0.1,14333;Database=CoworkQuickstart;User Id=sa;Password=$MSSQL_SA_PASSWORD;TrustServerCertificate=True"

dotnet run --configuration Release --project src/Cowork.Web.Api/CoWork.Web.Api.csproj \
  --no-launch-profile -- --urls http://127.0.0.1:8051
```

Leave the API running. In a second terminal, `curl -fsS http://127.0.0.1:8051/healthz` should print `Healthy`. Swagger UI is at <http://127.0.0.1:8051/swagger/index.html>.

## Check two competing bookings

In the second terminal, from the repository root, opt in to the [xUnit integration test](tests/Cowork.Infrastructure.Tests/MeetingRooms/MeetingRoomBookingTests.cs) and enter the demo admin password you chose. Leave the local API and its disposable database running.

```bash
(
read -r -s -p 'Local admin password: ' COWORK_BOOKING_TEST_PASSWORD
printf '\n'
export COWORK_BOOKING_TEST_PASSWORD
COWORK_RUN_BOOKING_TEST=1 dotnet test tests/Cowork.Infrastructure.Tests/CoWork.Infrastructure.Tests.csproj \
  --configuration Release --filter FullyQualifiedName~MeetingRoomBookingTests
)
```

The test sends two competing requests to **one API instance**. It checks that one is rejected for overlap and exactly one reservation is saved. The test is skipped unless you opt in, and it leaves a reservation behind; recreate the disposable database before rerunning it. It does not test multi-instance coordination.

When finished, stop the API with Ctrl+C, then run `docker stop cowork-quickstart`. The container and its disposable database are removed.
