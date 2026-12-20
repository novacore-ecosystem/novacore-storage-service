# novacore-storage-service
Centralized resource storage and management service for NovaCore, providing physical file storage, resource lifecycle management, media processing, virtual directories, personal libraries, access control, storage usage tracking, and cross-resource operations through pluggable object storage providers.

## Place in NovaCore
**Serves:** apps that need files: media libraries (`nova-wcm`), avatars, attachments, with quotas and signed access.
**Does not own:** the AI context file system (AI service keeps its own), content metadata (content service).
**Used by:** `nova-wcm`, other services and apps that upload or read files.

## Layout
`src/NovaCore.Storage.{Domain,Application,Persistence,Infrastructure,API,DbMigrator}`, tests in `tests/NovaCore.Storage.UnitTests`.

## Run locally
1. Start PostgreSQL, MinIO and (optional) MongoDB.
2. `dotnet run --project src/NovaCore.Storage.DbMigrator`
3. `dotnet run --project src/NovaCore.Storage.API`

Settings sections: `ConnectionStrings:DefaultConnection`, `Jwt`, `Minio`, `MongoUsage`, `StorageLimits`, `Cors`. Required or secret values are `{{placeholders}}` in `appsettings.json`; `appsettings.Development.json` holds local values.

## API
Swagger lists every endpoint with its description. Tokens carry `tenant_id` and `permission` claims; backend services also carry `service_name`. The tenant is never read from the request.

## Tasks
Open and done work is tracked in `Tasks/README.md`.
