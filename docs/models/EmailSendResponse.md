# PidginHost.Sdk.Model.EmailSendResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MessageId** | **string** | Id of the message to the first recipient. | 
**QueuedAt** | **string** |  | 
**Status** | **EmailSendResponseStatusEnum** | Partial means that some recipients were refused. See messages.  * &#x60;queued&#x60; - queued * &#x60;partial&#x60; - partial | 
**Messages** | [**List&lt;SentMessage&gt;**](SentMessage.md) |  | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

