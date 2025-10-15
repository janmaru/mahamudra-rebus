# Rebus Sample Project

A demonstration project showcasing [Rebus](https://github.com/rebus-org/Rebus) - a lean service bus implementation for .NET, featuring message-based communication patterns with both in-memory and SQL Server transport options.

## Project Structure

The solution consists of four projects:

- **RebusSample.Messages** - Shared message contracts library
- **RebusSample.Combined** - Single process with both sender and receiver (in-memory transport)
- **RebusSample.Sender** - Standalone message sender application
- **RebusSample.Receiver** - Standalone message receiver/handler application

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for SQL Server container)
- [Docker Compose](https://docs.docker.com/compose/) (usually included with Docker Desktop)

## Getting Started

### Option 1: In-Memory Transport (Quick Start)

Run the combined application with in-memory transport (no Docker required):

```bash
dotnet run --project RebusSample.Combined
```

This will start both sender and receiver in a single process. Press any key to send messages, or 'Q' to quit.

### Option 2: SQL Server Transport (Distributed)

#### 1. Start SQL Server Container

Start the SQL Server container using Docker Compose:

```bash
docker-compose up -d
```

This will:
- Start SQL Server 2022 container
- Expose port 1433
- Create a persistent volume for database storage
- Configure health checks to ensure the database is ready

Wait for SQL Server to be healthy (about 30 seconds):

```bash
docker-compose ps
```

You should see `healthy` status for the sqlserver service.

#### 2. Create Database

```bash
docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -Q "CREATE DATABASE RebusTest"
```

#### 3. Run Receiver Application

In one terminal window:

```bash
dotnet run --project RebusSample.Receiver
```

The receiver will:
- Initialize Rebus tables in SQL Server
- Start listening for messages on the queue
- Display received messages with full details

#### 4. Run Sender Application

In another terminal window:

```bash
dotnet run --project RebusSample.Sender
```

Press any key to send messages, or 'Q' to quit. You'll see:
- Confirmation of sent messages in the sender window
- Processed messages appearing in the receiver window

## Docker Container Details

### SQL Server Configuration

The `docker-compose.yml` configures:

```yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=RebusTest123!
      - MSSQL_PID=Developer
    ports:
      - "1433:1433"
    healthcheck:
      test: /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -Q "SELECT 1"
      interval: 10s
      timeout: 3s
      retries: 10
```

**Connection String:**
```
Server=localhost,1433;Database=RebusTest;User Id=sa;Password=RebusTest123!;TrustServerCertificate=True;
```

### Docker Commands

**Start containers:**
```bash
docker-compose up -d
```

**View logs:**
```bash
docker-compose logs -f sqlserver
```

**Stop containers:**
```bash
docker-compose down
```

**Stop and remove volumes (clean slate):**
```bash
docker-compose down -v
```

**Check container health:**
```bash
docker-compose ps
```

**Access SQL Server CLI:**
```bash
docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123!
```

## Message Contract

The `OrderCreatedMessage` demonstrates a typical domain event:

```csharp
public class OrderCreatedMessage
{
    public string? OrderId { get; set; }
    public string? CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
}
```

## Building the Solution

### Build all projects:
```bash
dotnet build
```

### Build specific project:
```bash
dotnet build RebusSample.Sender
```

### Clean build artifacts:
```bash
dotnet clean
```

### Restore dependencies:
```bash
dotnet restore
```

## Testing the Flow

1. Start SQL Server container: `docker-compose up -d`
2. Wait for health check: `docker-compose ps` (should show "healthy")
3. Create database: `docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -Q "CREATE DATABASE RebusTest"`
4. Start receiver: `dotnet run --project RebusSample.Receiver`
5. Start sender: `dotnet run --project RebusSample.Sender`
6. Press keys in sender terminal to send messages
7. Observe messages being processed in receiver terminal

## Troubleshooting

### SQL Server Connection Issues

If you get connection errors:

```bash
# Check if container is running
docker ps

# Check SQL Server logs
docker-compose logs sqlserver

# Verify SQL Server is accepting connections
docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -Q "SELECT 1"

# Check if database exists
docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -Q "SELECT name FROM sys.databases"
```

### Port Already in Use

If port 1433 is already in use:

```bash
# Stop existing SQL Server instance or change port in docker-compose.yml
# Edit ports section: "1434:1433" and update connection strings accordingly
```

### Container Won't Start

```bash
# Remove old containers and volumes
docker-compose down -v

# Pull latest image
docker-compose pull

# Start fresh
docker-compose up -d
```

### Rebus Tables Not Created

Rebus automatically creates required tables on first run. If you encounter issues:

```bash
# Check if tables exist
docker exec -it rebus-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P RebusTest123! -d RebusTest -Q "SELECT name FROM sys.tables"
```

Expected tables: `RebusMessages`, `RebusTimeouts`, `RebusSubscriptions`

## Features Demonstrated

- **Message-based architecture** - Decoupled sender and receiver
- **Multiple transport options** - In-memory (dev) and SQL Server (production-like)
- **Automatic table creation** - Rebus creates required database tables
- **Type-based routing** - Messages routed by their .NET type
- **Async message handling** - Non-blocking message processing
- **Health checks** - Docker container health monitoring
- **Persistent volumes** - Database data survives container restarts

## Architecture Overview

```
┌─────────────────┐         ┌──────────────────┐          ┌─────────────────┐
│  Sender App     │────────>│  SQL Server      │<─────────│  Receiver App   │
│                 │  Publish│  (Rebus Queue)   │ Subscribe│                 │
│  - Sends msgs   │         │  - RebusMessages │          │  - Handles msgs │
│  - No handlers  │         │  - RebusTimeouts │          │  - Processes    │
└─────────────────┘         └──────────────────┘          └─────────────────┘
```

## Learning Resources

- [Rebus Documentation](https://github.com/rebus-org/Rebus/wiki)
- [Rebus Getting Started](https://github.com/rebus-org/Rebus/wiki/Getting-started)
- [Service Bus Pattern](https://docs.microsoft.com/en-us/azure/architecture/patterns/competing-consumers)
- [Docker SQL Server Image](https://hub.docker.com/_/microsoft-mssql-server)

## License

This is a sample project for learning and demonstration purposes.
