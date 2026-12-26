# PidginHost.Sdk.Model.HostingService
Read-only serializer for web and static hosting services.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** |  | [readonly] 
**Panel** | **string** |  | [readonly] 
**Operations** | **List&lt;string&gt;** |  | [readonly] 
**Id** | **int** |  | [readonly] 
**Hostname** | **string** |  | [readonly] 
**Status** | **ServiceStatusEnum** |  | [readonly] 
**Price** | **string** | Euro without TVA | [readonly] 
**NextInvoice** | **DateOnly** |  | [readonly] 
**Created** | **string** |  | [readonly] 
**BillingCycle** | **string** |  | [readonly] 
**Billing** | [**ResourceBilling**](ResourceBilling.md) |  | [readonly] 
**Hosting** | [**ServiceHostingStatus**](ServiceHostingStatus.md) |  | [optional] 
**PackageName** | **string** |  | [readonly] 
**NodeUrl** | **string** |  | [readonly] 
**Username** | **string** |  | [readonly] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

