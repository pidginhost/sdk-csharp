# Changelog

All notable changes to the PidginHost C#/.NET SDK are documented here.

This SDK is auto-generated from the [PidginHost API schema](https://www.pidginhost.com/api/schema/).
Version bumps reflect schema changes, not hand-written code changes.

## v0.24.0

### Added

- `CloudBucketsRetryProvisionCreateAsync` starts the creation of a failed
  bucket again.
- `FreednsDnsAddDomainCreateAsync`, `FreednsDnsExternalDomainsListAsync` and
  `FreednsDnsRemoveDomainCreateAsync` manage DNS for domains registered
  elsewhere.
- `EmailDomainsDestroyAsync` deletes a sending domain.
- `EmailServicesMessagesRetrieveAsync` filters by `recipient`, and each
  message shows its recipient and the reason of a failure.
- `EmailSendResponse` has `Messages`, the result for each recipient. Its
  status is `partial` when some were refused.
- HTTP 503 responses when sending email can include a result for each
  recipient.
- Sending domains show the previous DKIM selector and when you can remove
  its DNS record.

### Changed

- **Breaking.** The success response from `EmailMessagesRetrieveAsync` now
  exposes `EmailMessageDetail` through `Ok()`.
- **Breaking.** `EmailServicesMessagesRetrieveAsync` takes `recipient` before
  `cancellationToken`.
- **Breaking.** The `EmailSendResponse` and `EmailMessageSummary` constructors
  take the new required fields.
- **Breaking.** Email send results require `Messages` and a string
  `MessageId` identifying the first recipient's message.
- **Breaking.** Message summaries require `Recipient` and `Reason`, and
  `Status` must be a value from `EmailMessageStatusEnum`.
- **Breaking.** Sending domains require `DkimPreviousSelector`,
  `ReturnPathRecord` and a nullable `DkimPreviousRetireAt`.
- **Breaking.** Sending domain checks now report `LastCheckErrors` as a list
  of strings.
- **Breaking.** Saved inbound routes are read-only and no longer have a
  public constructor.
- **Breaking.** `WebhookUrl`, `ForwardTo` and `Active` on saved inbound routes
  are no longer optional.
- **Breaking.** Attachment validation now limits the length of names and
  content types.
- Publish the required return-path CNAME using `ReturnPathRecord` and leave
  your SPF record unchanged.

### Removed

- **Breaking.** You can still read saved inbound routes, but the SDK no longer
  includes `EmailDomainsInboundRoutesCreateAsync`,
  `EmailInboundRoutesCreateAsync`, `EmailInboundRoutesPartialUpdateAsync`,
  `EmailInboundRoutesDestroyAsync` or `EmailDomainsToggleInboundCreateAsync`.
- **Breaking.** The dedicated sending IP calls
  `EmailServicesDedicatedIpCreateAsync` and
  `EmailServicesDedicatedIpDestroyAsync` are gone.

## v0.23.0

### Added

- `HostingHostingRevisionsRetrieveAsync` shows whether a static hosting service
  keeps earlier versions of its sites. `HostingHostingRevisionsUpdateAsync`
  turns this on or off. Turning it off deletes them and needs `DeleteVersions`.
- `StaticRelease` has `StoredBytes`, the space of an earlier version, and
  `Incomplete`, true when files are missing.
- `HostingHostingSitesReleasesActivateCreateAsync` can activate an
  incomplete release: set `AcceptIncomplete` in `ActivateStaticReleaseRequest`.

### Changed

- **Breaking.** `HostingHostingSitesReleasesActivateCreateAsync` takes
  `activateStaticReleaseRequest` before `cancellationToken`.
- **Breaking.** The `StaticRelease` constructor also takes `incomplete`.

## v0.22.0

### Added

- `SupportTicketsCreateAsync` and `SupportTicketsReplyCreateAsync` send a file
  with `attachment`, a `FileParameter`. Give it a file name: the API refuses a
  file without an extension.
- `OperationEnum` has `refund_hold` and `refund_release`, the funds log entries
  of a card refund.

### Changed

- **Breaking.** Both ticket calls take each field on its own, such as
  `SupportTicketsCreateAsync(subject, department, message)`. They no longer
  take `TicketCreateRequest` or `TicketReplyRequest`.

## v0.21.0

### Added

- `LBUpgradeConflictResponse` describes the plan returned with HTTP 409 when
  `KubernetesClustersUpgradeLbCreate` is refused.

### Changed

- **Breaking.** `DomainCreateRequest` requires `contact`, `technical`, `admin`
  and `billing`, each a `DomainRegistrantRequest`.
- **Breaking.** `DomainDomainRenewCreate` returns `RenewDomainResponse` with a
  `status`. `RenewDomain` is gone.
- **Breaking.** `DomainDomainTransferRoDomainCreate` returns
  `TransferRoDomainResponse` with `success`. `TransferRoDomain` is gone.
- **Breaking.** `CloudServerPackagesByGenerationRetrieve` returns lists of
  `GenerationPackage` keyed by generation slug. It returned one `ServerProduct`.
- **Breaking.** `TicketCreateRequest` and `TicketReplyRequest` no longer have
  `attachment`. These calls send JSON, which cannot carry a file.
- `DomainDomainCreate` now answers with the full domain name and the number of
  years you ordered. It answered with the name without its extension.

## v0.20.0

### Added

- **Static sites.** `HostingHostingSitesList`, `Create`, `Retrieve`,
  `PartialUpdate` and `Destroy` manage the sites of a static hosting service
  (`StaticSite`). `HostingHostingSitesNames*` manage extra domain names,
  `HostingHostingSitesTokens*` manage deploy tokens,
  `HostingHostingSitesDeploys*` and `HostingHostingSitesInventoryCreate`
  publish files, and `HostingHostingSitesReleases*` list, activate and delete
  releases.
- **Dedicated vCPUs.** `CloudServersModifyGenerationCreate` moves a server from
  shared to dedicated vCPUs and keeps its package.
- `HostingService` gained `type`, `panel`, `operations` and an optional
  `hosting` status. `HostingHostingList` takes a `type` filter: `web` (the
  default), `static` or `all`.
- `DeactivateFreeDNSResponse` gained an optional `warning`.
- Support tickets and replies are also documented as `multipart/form-data`.

### Changed

- The hosting service `id` is an integer in `HostingHostingRetrieve`,
  `HostingHostingChangePasswordCreate`, `HostingHostingUpgradeOptionsRetrieve`
  and `HostingHostingUsageRetrieve`. It was a string.
- `nameservers` is required to register a domain (`DomainCreateRequest`), and
  `address` is required in `AddressRequest`, up to 100 characters.
- New HTTP routes use plain HTTP unless you set `enable_tls` to true. HTTPS
  needs a Gateway listener named `https` with your own certificate.
- A server `hostname` is limited to 200 characters on create.
- More operations document the HTTP 409, 502 and 503 answers they give while a
  bucket, volume, dedicated server or hosting service is busy.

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
