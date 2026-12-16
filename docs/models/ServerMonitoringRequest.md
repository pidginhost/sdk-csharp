# PidginHost.Sdk.Model.ServerMonitoringRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Enabled** | **bool** | Email the account when this server stops unexpectedly or its host stops responding. Free. | 
**CpuPercent** | **int** | Email when CPU usage stays above this percent for 10 minutes. Null turns it off. | [optional] 
**RamPercent** | **int** | Email when memory usage stays above this percent for 10 minutes. Null turns it off. | [optional] 
**NetOutMbps** | **int** | Email when outbound traffic stays above this many Mbps for 10 minutes. Null turns it off. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

