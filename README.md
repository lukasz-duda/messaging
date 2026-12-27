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

Test:

<img width="591" height="548" alt="publish" src="./docs/assets/publish.png" />

<img width="844" height="68" alt="logs" src="./docs/assets/logs.png" />
