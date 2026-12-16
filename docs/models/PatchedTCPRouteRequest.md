# PidginHost.Sdk.Model.PatchedTCPRouteRequest
A Service route owns one public port for its protocol.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Namespace** | **string** |  | [optional] 
**Port** | **int** | External port to expose and open on the public IP firewall | [optional] 
**BackendServiceName** | **string** | Name of the backend Kubernetes Service | [optional] 
**BackendServicePort** | **int** | Port of the backend Service | [optional] 
**BackendNamespace** | **string** | Namespace of the backend Service | [optional] [default to "default"]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

