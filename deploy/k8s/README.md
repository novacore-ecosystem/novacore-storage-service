# Kubernetes deployment

Kustomize manifests for the API and the database migrator. PostgreSQL, MinIO, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Service, NetworkPolicy
base/migrator     Job that migrates, adds the default quotas
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Publish the building block versions listed in `Directory.Packages.props` to the package feed.
2. Replace the example hosts, Vault address and image names in `overlays/<env>`.
3. Build and push both images with an immutable tag.

## Vault secrets

Paths `nova-core/<env>/backend/common` then `nova-core/<env>/backend/storage-service` (KV v2 mount `nova-core`, set as `Vault__Paths__0` and `Vault__Paths__1`); the later path wins. Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

Every `{{name}}` value of `appsettings.json` must be supplied, otherwise startup stops and lists the missing keys. Empty values belong to optional features and are only needed once the feature is on.

| Key | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL of the host, one database for all tenants |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `Minio__Endpoint`, `Minio__AccessKey`, `Minio__SecretKey` | Object storage; one bucket per tenant |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `MultiTenancy__Enabled`, `MultiTenancy__TenantServiceAddress`, `MultiTenancy__ServiceKey` | Tenant resolved per request from the tenant service; data stays in the shared database filtered by `TenantId` |
| `Encryption__DistributionKey` | Same value as the tenant service |
| `MongoUsage__Enabled`, `MongoUsage__ConnectionString` | Optional usage events to MongoDB |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic storage-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls storage-service-tls --cert=tls.crt --key=tls.key
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job storage-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/storage-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/storage-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/storage-migrator` and do not roll out the API.

## Known limits

- The gateway route uses the host name `storage-service:8080`, not verified in a cluster yet.
