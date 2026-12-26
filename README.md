# Messaging

Requirements

- [.NET SDK 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker](https://docker.com/)

Start RabbitMQ:

```bash
cd compose
docker compose up -d
```

Start web app:

```bash
cd src/Messaging
dotnet run
```
