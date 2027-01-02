# PidginHost.Sdk.Model.ExternalDomain

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Domain** | **string** |  | [readonly] 
**Status** | **ExternalDomainStatusEnum** |  | [readonly] 
**Nameservers** | **List&lt;string&gt;** | Set exactly these at the domain&#39;s registrar. | [readonly] 
**TxtName** | **string** | Name of the TXT record that also proves control. | [readonly] 
**TxtValue** | **string** | Value of that TXT record. | [readonly] 
**EndsAt** | **string** | When the domain is dropped if nothing changes. Null when it is in use. | [readonly] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

