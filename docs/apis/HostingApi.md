# PidginHost.Sdk.Api.HostingApi

All URIs are relative to *https://www.pidginhost.com*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**HostingHostingChangePasswordCreate**](HostingApi.md#hostinghostingchangepasswordcreate) | **POST** /api/hosting/hosting/{id}/change-password/ |  |
| [**HostingHostingList**](HostingApi.md#hostinghostinglist) | **GET** /api/hosting/hosting/ |  |
| [**HostingHostingRetrieve**](HostingApi.md#hostinghostingretrieve) | **GET** /api/hosting/hosting/{id}/ |  |
| [**HostingHostingRevisionsRetrieve**](HostingApi.md#hostinghostingrevisionsretrieve) | **GET** /api/hosting/hosting/{id}/revisions/ |  |
| [**HostingHostingRevisionsUpdate**](HostingApi.md#hostinghostingrevisionsupdate) | **PUT** /api/hosting/hosting/{id}/revisions/ |  |
| [**HostingHostingSitesCreate**](HostingApi.md#hostinghostingsitescreate) | **POST** /api/hosting/hosting/{id}/sites/ |  |
| [**HostingHostingSitesDeploysCreate**](HostingApi.md#hostinghostingsitesdeployscreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/deploys/ |  |
| [**HostingHostingSitesDeploysRetrieve**](HostingApi.md#hostinghostingsitesdeploysretrieve) | **GET** /api/hosting/hosting/{id}/sites/{domain}/deploys/{deploy_id}/ |  |
| [**HostingHostingSitesDestroy**](HostingApi.md#hostinghostingsitesdestroy) | **DELETE** /api/hosting/hosting/{id}/sites/{domain}/ |  |
| [**HostingHostingSitesInventoryCreate**](HostingApi.md#hostinghostingsitesinventorycreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/inventory/ |  |
| [**HostingHostingSitesList**](HostingApi.md#hostinghostingsiteslist) | **GET** /api/hosting/hosting/{id}/sites/ |  |
| [**HostingHostingSitesNamesCreate**](HostingApi.md#hostinghostingsitesnamescreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/names/ |  |
| [**HostingHostingSitesNamesDestroy**](HostingApi.md#hostinghostingsitesnamesdestroy) | **DELETE** /api/hosting/hosting/{id}/sites/{domain}/names/{name}/ |  |
| [**HostingHostingSitesNamesList**](HostingApi.md#hostinghostingsitesnameslist) | **GET** /api/hosting/hosting/{id}/sites/{domain}/names/ |  |
| [**HostingHostingSitesNamesProveCreate**](HostingApi.md#hostinghostingsitesnamesprovecreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/names/{name}/prove/ |  |
| [**HostingHostingSitesPartialUpdate**](HostingApi.md#hostinghostingsitespartialupdate) | **PATCH** /api/hosting/hosting/{id}/sites/{domain}/ |  |
| [**HostingHostingSitesReleasesActivateCreate**](HostingApi.md#hostinghostingsitesreleasesactivatecreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/releases/{release_id}/activate/ |  |
| [**HostingHostingSitesReleasesDestroy**](HostingApi.md#hostinghostingsitesreleasesdestroy) | **DELETE** /api/hosting/hosting/{id}/sites/{domain}/releases/{release_id}/ |  |
| [**HostingHostingSitesReleasesList**](HostingApi.md#hostinghostingsitesreleaseslist) | **GET** /api/hosting/hosting/{id}/sites/{domain}/releases/ |  |
| [**HostingHostingSitesRetrieve**](HostingApi.md#hostinghostingsitesretrieve) | **GET** /api/hosting/hosting/{id}/sites/{domain}/ |  |
| [**HostingHostingSitesTokensCreate**](HostingApi.md#hostinghostingsitestokenscreate) | **POST** /api/hosting/hosting/{id}/sites/{domain}/tokens/ |  |
| [**HostingHostingSitesTokensDestroy**](HostingApi.md#hostinghostingsitestokensdestroy) | **DELETE** /api/hosting/hosting/{id}/sites/{domain}/tokens/{token_id}/ |  |
| [**HostingHostingSitesTokensList**](HostingApi.md#hostinghostingsitestokenslist) | **GET** /api/hosting/hosting/{id}/sites/{domain}/tokens/ |  |
| [**HostingHostingUpgradeOptionsRetrieve**](HostingApi.md#hostinghostingupgradeoptionsretrieve) | **GET** /api/hosting/hosting/{id}/upgrade-options/ |  |
| [**HostingHostingUsageRetrieve**](HostingApi.md#hostinghostingusageretrieve) | **GET** /api/hosting/hosting/{id}/usage/ |  |

<a id="hostinghostingchangepasswordcreate"></a>
# **HostingHostingChangePasswordCreate**
> HostingChangePasswordResponse HostingHostingChangePasswordCreate (int id, ChangePasswordRequest changePasswordRequest)



Change the cPanel password for this hosting service.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** | A unique integer value identifying this service. |  |
| **changePasswordRequest** | [**ChangePasswordRequest**](ChangePasswordRequest.md) |  |  |

### Return type

[**HostingChangePasswordResponse**](HostingChangePasswordResponse.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostinglist"></a>
# **HostingHostingList**
> PaginatedHostingServiceList HostingHostingList (int page = null, string type = null)



List web hosting by default. Request static hosting explicitly while older clients expect cPanel.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **page** | **int** | A page number within the paginated result set. | [optional]  |
| **type** | **string** |  | [optional] [default to web] |

### Return type

[**PaginatedHostingServiceList**](PaginatedHostingServiceList.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingretrieve"></a>
# **HostingHostingRetrieve**
> HostingService HostingHostingRetrieve (int id)



List web hosting by default. Request static hosting explicitly while older clients expect cPanel.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** | A unique integer value identifying this service. |  |

### Return type

[**HostingService**](HostingService.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingrevisionsretrieve"></a>
# **HostingHostingRevisionsRetrieve**
> StaticRevisions HostingHostingRevisionsRetrieve (int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** |  |  |

### Return type

[**StaticRevisions**](StaticRevisions.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingrevisionsupdate"></a>
# **HostingHostingRevisionsUpdate**
> StaticRevisions HostingHostingRevisionsUpdate (int id, ChangeStaticRevisionsRequest changeStaticRevisionsRequest)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** |  |  |
| **changeStaticRevisionsRequest** | [**ChangeStaticRevisionsRequest**](ChangeStaticRevisionsRequest.md) |  |  |

### Return type

[**StaticRevisions**](StaticRevisions.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |
| **400** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitescreate"></a>
# **HostingHostingSitesCreate**
> StaticSite HostingHostingSitesCreate (int id, AddStaticSiteRequest addStaticSiteRequest)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** |  |  |
| **addStaticSiteRequest** | [**AddStaticSiteRequest**](AddStaticSiteRequest.md) |  |  |

### Return type

[**StaticSite**](StaticSite.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesdeployscreate"></a>
# **HostingHostingSitesDeploysCreate**
> StaticTicket HostingHostingSitesDeploysCreate (string domain, int id, OpenStaticDeployRequest openStaticDeployRequest)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **openStaticDeployRequest** | [**OpenStaticDeployRequest**](OpenStaticDeployRequest.md) |  |  |

### Return type

[**StaticTicket**](StaticTicket.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** |  |  * Cache-Control -  <br>  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesdeploysretrieve"></a>
# **HostingHostingSitesDeploysRetrieve**
> StaticDeploy HostingHostingSitesDeploysRetrieve (string deployId, string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **deployId** | **string** |  |  |
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticDeploy**](StaticDeploy.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesdestroy"></a>
# **HostingHostingSitesDestroy**
> void HostingHostingSitesDestroy (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

void (empty response body)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No response body |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesinventorycreate"></a>
# **HostingHostingSitesInventoryCreate**
> StaticInventory HostingHostingSitesInventoryCreate (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticInventory**](StaticInventory.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  * Cache-Control -  <br>  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsiteslist"></a>
# **HostingHostingSitesList**
> StaticSiteList HostingHostingSitesList (int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** |  |  |

### Return type

[**StaticSiteList**](StaticSiteList.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesnamescreate"></a>
# **HostingHostingSitesNamesCreate**
> StaticName HostingHostingSitesNamesCreate (string domain, int id, AddStaticNameRequest addStaticNameRequest)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **addStaticNameRequest** | [**AddStaticNameRequest**](AddStaticNameRequest.md) |  |  |

### Return type

[**StaticName**](StaticName.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesnamesdestroy"></a>
# **HostingHostingSitesNamesDestroy**
> void HostingHostingSitesNamesDestroy (string domain, int id, string name)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **name** | **string** |  |  |

### Return type

void (empty response body)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No response body |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesnameslist"></a>
# **HostingHostingSitesNamesList**
> StaticNameList HostingHostingSitesNamesList (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticNameList**](StaticNameList.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesnamesprovecreate"></a>
# **HostingHostingSitesNamesProveCreate**
> StaticName HostingHostingSitesNamesProveCreate (string domain, int id, string name)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **name** | **string** |  |  |

### Return type

[**StaticName**](StaticName.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitespartialupdate"></a>
# **HostingHostingSitesPartialUpdate**
> StaticSite HostingHostingSitesPartialUpdate (string domain, int id, PatchedUpdateStaticSiteRequest patchedUpdateStaticSiteRequest = null)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **patchedUpdateStaticSiteRequest** | [**PatchedUpdateStaticSiteRequest**](PatchedUpdateStaticSiteRequest.md) |  | [optional]  |

### Return type

[**StaticSite**](StaticSite.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesreleasesactivatecreate"></a>
# **HostingHostingSitesReleasesActivateCreate**
> void HostingHostingSitesReleasesActivateCreate (string domain, int id, string releaseId, ActivateStaticReleaseRequest activateStaticReleaseRequest = null)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **releaseId** | **string** |  |  |
| **activateStaticReleaseRequest** | [**ActivateStaticReleaseRequest**](ActivateStaticReleaseRequest.md) |  | [optional]  |

### Return type

void (empty response body)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No response body |  -  |
| **409** |  |  -  |
| **503** |  |  -  |
| **400** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesreleasesdestroy"></a>
# **HostingHostingSitesReleasesDestroy**
> void HostingHostingSitesReleasesDestroy (string domain, int id, string releaseId)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **releaseId** | **string** |  |  |

### Return type

void (empty response body)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No response body |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesreleaseslist"></a>
# **HostingHostingSitesReleasesList**
> StaticReleaseList HostingHostingSitesReleasesList (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticReleaseList**](StaticReleaseList.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitesretrieve"></a>
# **HostingHostingSitesRetrieve**
> StaticSite HostingHostingSitesRetrieve (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticSite**](StaticSite.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitestokenscreate"></a>
# **HostingHostingSitesTokensCreate**
> CreatedStaticToken HostingHostingSitesTokensCreate (string domain, int id, CreateStaticTokenRequest createStaticTokenRequest)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **createStaticTokenRequest** | [**CreateStaticTokenRequest**](CreateStaticTokenRequest.md) |  |  |

### Return type

[**CreatedStaticToken**](CreatedStaticToken.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** |  |  * Cache-Control -  <br>  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitestokensdestroy"></a>
# **HostingHostingSitesTokensDestroy**
> void HostingHostingSitesTokensDestroy (string domain, int id, string tokenId)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |
| **tokenId** | **string** |  |  |

### Return type

void (empty response body)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | No response body |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingsitestokenslist"></a>
# **HostingHostingSitesTokensList**
> StaticTokenList HostingHostingSitesTokensList (string domain, int id)



Adds :class:`~account.iam_enforcement.IAMActionPermission` as an intersection with the route's existing permission classes (spec §6).  Detail routes (``self.detail``) defer the role/scope check to ``has_object_permission`` so the account-scoped ``get_object`` answers 404 for foreign IDs before any role denial; every other route enforces in ``has_permission``. A detail action that never calls ``get_object`` would skip enforcement — the route probes pin the denial for each route.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **domain** | **string** |  |  |
| **id** | **int** |  |  |

### Return type

[**StaticTokenList**](StaticTokenList.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |
| **503** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingupgradeoptionsretrieve"></a>
# **HostingHostingUpgradeOptionsRetrieve**
> HostingUpgradeOptions HostingHostingUpgradeOptionsRetrieve (int id)



List web hosting by default. Request static hosting explicitly while older clients expect cPanel.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** | A unique integer value identifying this service. |  |

### Return type

[**HostingUpgradeOptions**](HostingUpgradeOptions.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |
| **409** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

<a id="hostinghostingusageretrieve"></a>
# **HostingHostingUsageRetrieve**
> HostingUsage HostingHostingUsageRetrieve (int id)



List web hosting by default. Request static hosting explicitly while older clients expect cPanel.


### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **int** | A unique integer value identifying this service. |  |

### Return type

[**HostingUsage**](HostingUsage.md)

### Authorization

[tokenAuth](../README.md#tokenAuth), [cookieAuth](../README.md#cookieAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** |  |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

