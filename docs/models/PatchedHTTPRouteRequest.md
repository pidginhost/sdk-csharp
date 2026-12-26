# PidginHost.Sdk.Model.PatchedHTTPRouteRequest
New routes use HTTP by default. Omit enable_tls on updates to keep the current listener.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | [optional] 
**Namespace** | **string** |  | [optional] 
**Hostnames** | **List&lt;string&gt;** | List of hostnames to route (e.g., [\&quot;example.com\&quot;, \&quot;www.example.com\&quot;]) | [optional] 
**BackendServiceName** | **string** | Name of the backend Kubernetes Service | [optional] 
**BackendServicePort** | **int** | Port of the backend Service | [optional] 
**BackendNamespace** | **string** | Namespace of the backend Service | [optional] [default to "default"]
**PathPrefix** | **string** | Path prefix to match (default: /) | [optional] [default to "/"]
**EnableTls** | **bool** | Attach the route to the Gateway listener named https. New clusters do not have one: add it with your own certificate first, as the cluster documentation shows. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

