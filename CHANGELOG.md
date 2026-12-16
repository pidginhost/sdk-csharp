# Changelog

All notable changes to the PidginHost C#/.NET SDK are documented here.

This SDK is auto-generated from the [PidginHost API schema](https://www.pidginhost.com/api/schema/).
Version bumps reflect schema changes, not hand-written code changes.

## v0.19.0

### Added

- **Server alert thresholds.** `ServerMonitoring` gained optional
  `cpu_percent`, `ram_percent` and `net_out_mbps`. An email goes out when
  usage stays above the threshold for 10 minutes; null turns it off.
- **Server alert history.** `CloudServersMonitoringEventsList` lists when a
  server's alerts fired and resolved (`MonitoringEvent`).
- `KubernetesClustersToggleCloudVmAccessCreate` takes an optional
  `ToggleCloudVMAccessRequest`; `enabled` sets the state instead of flipping it.

### Changed

- `KubeVersionEnum` offers 1.35.11 and 1.36.7 in place of 1.35.10 and 1.36.6,
  and new clusters default to 1.36.7. Code that names the old versions must
  change.
- Gateway forwards accept `preserve_client_ip: true` when the server's default
  route goes through the gateway. A new forward keeps the client's address
  whenever that holds.

## v0.18.0

First release of the C#/.NET SDK, covering the same API as the other
PidginHost SDKs at v0.18.0 (including the bucket destroy protection and server
monitoring endpoints added in this release).

### Added

- `PidginHostClient`, a wrapper that takes an API token and exposes one
  property per API group (`Account`, `Auth`, `Billing`, `Cloud`, `Dedicated`,
  `Domain`, `Email`, `Freedns`, `Hosting`, `Kubernetes`, `Support`).
- Decimal amounts (prices, balances) are `string`, matching what the API sends.
