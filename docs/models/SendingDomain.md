# PidginHost.Sdk.Model.SendingDomain

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **int** |  | [readonly] 
**Name** | **string** |  | [readonly] 
**Status** | **SendingDomainStatusEnum** |  | [readonly] 
**DnsSource** | **DnsSourceEnum** |  | [readonly] 
**UseInbound** | **bool** |  | [readonly] 
**DkimSelector** | **string** |  | [readonly] 
**DkimRecord** | **string** | Required. TXT value for &lt;dkim_selector&gt;._domainkey.&lt;name&gt;. | [readonly] 
**DkimPreviousSelector** | **string** |  | [readonly] 
**ReturnPathRecord** | **string** | Required. CNAME target for psrp.&lt;name&gt;. | [readonly] 
**SpfRecord** | **string** | Always empty. Keep your own SPF record as it is. | [readonly] 
**DmarcRecord** | **string** | Optional. TXT value for _dmarc.&lt;name&gt; if neither it nor a parent domain has a DMARC policy. | [readonly] 
**LastCheckErrors** | **List&lt;string&gt;** |  | [readonly] 
**DkimPreviousRetireAt** | **string** |  | [readonly] 
**VerifiedAt** | **string** |  | [readonly] 
**LastCheckAt** | **string** |  | [readonly] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

