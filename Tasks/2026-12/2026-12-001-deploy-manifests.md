# 2026-12-001 Add deploy manifests
- Status: open
- Created: 2026-12-19
- Done: -
- Commit: -

## Goal
Kubernetes manifests like the other services (base, dev and prod overlays, migrator job).

## Where
deploy/k8s.

## Reuse check
Copy the layout of an existing service's deploy folder.

## Notes
The gateway storage route uses the host name storage-service:8080, unverified.
