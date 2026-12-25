#### [DiGi\.Node](DiGi.Node.Overview.md 'DiGi\.Node\.Overview')

## DiGi\.Node\.Interfaces Namespace
### Interfaces

<a name='DiGi.Node.Interfaces.INodeMailSender'></a>

## INodeMailSender Interface

The seam to the mail queue \(D40, 17 §7\.2\): it takes the events of an account that may be mailed\. Combining, limits and retries happen behind it\. Until the mail service exists, a sender that takes nothing is registered\.

```csharp
public interface INodeMailSender
```
### Methods

<a name='DiGi.Node.Interfaces.INodeMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken)'></a>

## INodeMailSender\.SendAsync\(NodeUser, List\<NodeEvent\>, CancellationToken\) Method

Takes the pending events of one account over into the mail queue\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> SendAsync(DiGi.Node.Classes.NodeUser nodeUser, System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent> nodeEvents, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.INodeMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')

The account and its address\.

<a name='DiGi.Node.Interfaces.INodeMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).nodeEvents'></a>

`nodeEvents` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The events that are not mailed yet, oldest first\.

<a name='DiGi.Node.Interfaces.INodeMailSender.SendAsync(DiGi.Node.Classes.NodeUser,System.Collections.Generic.List_DiGi.Node.Classes.NodeEvent_,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The events the sender took, which are not handed to it again; null or empty for none\.

<a name='DiGi.Node.Interfaces.INodeObject'></a>

## INodeObject Interface

Defines the base contract of every DiGi Node object\.

```csharp
public interface INodeObject : DiGi.Core.Interfaces.IObject
```

Derived  
↳ [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')  
↳ [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')  
↳ [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')  
↳ [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')  
↳ [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')  
↳ [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')  
↳ [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval')  
↳ [NodeAccessToken](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessToken 'DiGi\.Node\.Classes\.NodeAccessToken')  
↳ [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult')  
↳ [NodeAdminJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminJob 'DiGi\.Node\.Classes\.NodeAdminJob')  
↳ [NodeAdminJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminJobsResult 'DiGi\.Node\.Classes\.NodeAdminJobsResult')  
↳ [NodeAdminNode](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminNode 'DiGi\.Node\.Classes\.NodeAdminNode')  
↳ [NodeAdminNodesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminNodesResult 'DiGi\.Node\.Classes\.NodeAdminNodesResult')  
↳ [NodeAdminPackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminPackage 'DiGi\.Node\.Classes\.NodeAdminPackage')  
↳ [NodeAdminPackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminPackagesResult 'DiGi\.Node\.Classes\.NodeAdminPackagesResult')  
↳ [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest')  
↳ [NodeAdminWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminWorkflow 'DiGi\.Node\.Classes\.NodeAdminWorkflow')  
↳ [NodeAiPauseRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPauseRequest 'DiGi\.Node\.Classes\.NodeAiPauseRequest')  
↳ [NodeAiPermissionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPermissionRequest 'DiGi\.Node\.Classes\.NodeAiPermissionRequest')  
↳ [NodeAiPermissionsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPermissionsResult 'DiGi\.Node\.Classes\.NodeAiPermissionsResult')  
↳ [NodeAiSubject](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiSubject 'DiGi\.Node\.Classes\.NodeAiSubject')  
↳ [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm')  
↳ [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult')  
↳ [NodeApprovalRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeApprovalRequest 'DiGi\.Node\.Classes\.NodeApprovalRequest')  
↳ [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')  
↳ [NodeArtifactPinRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactPinRequest 'DiGi\.Node\.Classes\.NodeArtifactPinRequest')  
↳ [NodeArtifactResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactResult 'DiGi\.Node\.Classes\.NodeArtifactResult')  
↳ [NodeArtifactUploadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactUploadRequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')  
↳ [NodeArtifactUploadResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactUploadResult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult')  
↳ [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')  
↳ [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent')  
↳ [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest')  
↳ [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest')  
↳ [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult')  
↳ [NodeEstimateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEstimateRequest 'DiGi\.Node\.Classes\.NodeEstimateRequest')  
↳ [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')  
↳ [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest')  
↳ [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult')  
↳ [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult')  
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest')  
↳ [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')  
↳ [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings')  
↳ [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob')  
↳ [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest')  
↳ [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest')  
↳ [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')  
↳ [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult')  
↳ [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest')  
↳ [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest')  
↳ [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult')  
↳ [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult')  
↳ [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest')  
↳ [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner')  
↳ [NodeJobPermission](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobPermission 'DiGi\.Node\.Classes\.NodeJobPermission')  
↳ [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest')  
↳ [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult')  
↳ [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest')  
↳ [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest')  
↳ [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation')  
↳ [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest')  
↳ [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult')  
↳ [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult')  
↳ [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult')  
↳ [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest')  
↳ [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit')  
↳ [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult')  
↳ [NodeMapResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapResult 'DiGi\.Node\.Classes\.NodeMapResult')  
↳ [NodeMapRow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapRow 'DiGi\.Node\.Classes\.NodeMapRow')  
↳ [NodeMapTile](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapTile 'DiGi\.Node\.Classes\.NodeMapTile')  
↳ [NodeMemoryRerun](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMemoryRerun 'DiGi\.Node\.Classes\.NodeMemoryRerun')  
↳ [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')  
↳ [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet')  
↳ [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview')  
↳ [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult')  
↳ [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage')  
↳ [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit')  
↳ [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult')  
↳ [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest')  
↳ [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult')  
↳ [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference')  
↳ [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult')  
↳ [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing')  
↳ [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest')  
↳ [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult')  
↳ [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest')  
↳ [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult')  
↳ [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest')  
↳ [NodePermissionChoice](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionChoice 'DiGi\.Node\.Classes\.NodePermissionChoice')  
↳ [NodePermissionLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionLimits 'DiGi\.Node\.Classes\.NodePermissionLimits')  
↳ [NodePermissionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionResult 'DiGi\.Node\.Classes\.NodePermissionResult')  
↳ [NodePermissionRule](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionRule 'DiGi\.Node\.Classes\.NodePermissionRule')  
↳ [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')  
↳ [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest')  
↳ [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease')  
↳ [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')  
↳ [NodeResultOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeResultOverview 'DiGi\.Node\.Classes\.NodeResultOverview')  
↳ [NodeRunEstimate](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunEstimate 'DiGi\.Node\.Classes\.NodeRunEstimate')  
↳ [NodeRunSetup](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetup 'DiGi\.Node\.Classes\.NodeRunSetup')  
↳ [NodeRunSetupDifference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupDifference 'DiGi\.Node\.Classes\.NodeRunSetupDifference')  
↳ [NodeRunSetupRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupRequest 'DiGi\.Node\.Classes\.NodeRunSetupRequest')  
↳ [NodeRunSetupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupResult 'DiGi\.Node\.Classes\.NodeRunSetupResult')  
↳ [NodeRunSetupsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupsResult 'DiGi\.Node\.Classes\.NodeRunSetupsResult')  
↳ [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest')  
↳ [NodeServerStepReport](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeServerStepReport 'DiGi\.Node\.Classes\.NodeServerStepReport')  
↳ [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest')  
↳ [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult')  
↳ [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest')  
↳ [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult')  
↳ [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage')  
↳ [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent')  
↳ [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeStepRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStepRequest 'DiGi\.Node\.Classes\.NodeStepRequest')  
↳ [NodeStepRequestInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStepRequestInput 'DiGi\.Node\.Classes\.NodeStepRequestInput')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
↳ [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')  
↳ [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult')  
↳ [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest')  
↳ [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')  
↳ [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding')  
↳ [NodeWorkflowCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowCreateRequest 'DiGi\.Node\.Classes\.NodeWorkflowCreateRequest')  
↳ [NodeWorkflowDefinitionsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowDefinitionsResult 'DiGi\.Node\.Classes\.NodeWorkflowDefinitionsResult')  
↳ [NodeWorkflowDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowDetailsResult 'DiGi\.Node\.Classes\.NodeWorkflowDetailsResult')  
↳ [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')  
↳ [NodeWorkflowFailureResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailureResult 'DiGi\.Node\.Classes\.NodeWorkflowFailureResult')  
↳ [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput')  
↳ [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap')  
↳ [NodeWorkflowOutputResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowOutputResult 'DiGi\.Node\.Classes\.NodeWorkflowOutputResult')  
↳ [NodeWorkflowResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowResult 'DiGi\.Node\.Classes\.NodeWorkflowResult')  
↳ [NodeWorkflowsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowsResult 'DiGi\.Node\.Classes\.NodeWorkflowsResult')  
↳ [NodeWorkflowStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStateResult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult')  
↳ [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')  
↳ [NodeWorkflowStepResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStepResult 'DiGi\.Node\.Classes\.NodeWorkflowStepResult')  
↳ [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')  
↳ [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')  
↳ [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')  
↳ [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')  
↳ [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')  
↳ [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')  
↳ [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')  
↳ [PackageMap](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageMap 'DiGi\.Node\.Classes\.PackageMap')  
↳ [PackageMapValue](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageMapValue 'DiGi\.Node\.Classes\.PackageMapValue')  
↳ [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')  
↳ [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')  
↳ [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')  
↳ [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')  
↳ [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')  
↳ [INodeSerializableObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeSerializableObject 'DiGi\.Node\.Interfaces\.INodeSerializableObject')

Implements [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')

<a name='DiGi.Node.Interfaces.INodeSerializableObject'></a>

## INodeSerializableObject Interface

Defines the contract of a DiGi Node object that can be written to and read from JSON\.

```csharp
public interface INodeSerializableObject : DiGi.Node.Interfaces.INodeObject, DiGi.Core.Interfaces.IObject, DiGi.Core.Interfaces.ISerializableObject, DiGi.Core.Interfaces.ICloneableObject<DiGi.Core.Interfaces.ISerializableObject>, DiGi.Core.Interfaces.ICloneableObject
```

Derived  
↳ [BenchmarkSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.BenchmarkSpecification 'DiGi\.Node\.Classes\.BenchmarkSpecification')  
↳ [CapabilityRoute](DiGi.Node.Classes.md#DiGi.Node.Classes.CapabilityRoute 'DiGi\.Node\.Classes\.CapabilityRoute')  
↳ [CpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.CpuSpecification 'DiGi\.Node\.Classes\.CpuSpecification')  
↳ [GpuSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.GpuSpecification 'DiGi\.Node\.Classes\.GpuSpecification')  
↳ [MachineRequirement](DiGi.Node.Classes.md#DiGi.Node.Classes.MachineRequirement 'DiGi\.Node\.Classes\.MachineRequirement')  
↳ [Node](DiGi.Node.Classes.md#DiGi.Node.Classes.Node 'DiGi\.Node\.Classes\.Node')  
↳ [NodeAccessApproval](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessApproval 'DiGi\.Node\.Classes\.NodeAccessApproval')  
↳ [NodeAccessToken](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessToken 'DiGi\.Node\.Classes\.NodeAccessToken')  
↳ [NodeAdminActionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminActionResult 'DiGi\.Node\.Classes\.NodeAdminActionResult')  
↳ [NodeAdminJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminJob 'DiGi\.Node\.Classes\.NodeAdminJob')  
↳ [NodeAdminJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminJobsResult 'DiGi\.Node\.Classes\.NodeAdminJobsResult')  
↳ [NodeAdminNode](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminNode 'DiGi\.Node\.Classes\.NodeAdminNode')  
↳ [NodeAdminNodesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminNodesResult 'DiGi\.Node\.Classes\.NodeAdminNodesResult')  
↳ [NodeAdminPackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminPackage 'DiGi\.Node\.Classes\.NodeAdminPackage')  
↳ [NodeAdminPackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminPackagesResult 'DiGi\.Node\.Classes\.NodeAdminPackagesResult')  
↳ [NodeAdminSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminSettingRequest 'DiGi\.Node\.Classes\.NodeAdminSettingRequest')  
↳ [NodeAdminWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAdminWorkflow 'DiGi\.Node\.Classes\.NodeAdminWorkflow')  
↳ [NodeAiPauseRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPauseRequest 'DiGi\.Node\.Classes\.NodeAiPauseRequest')  
↳ [NodeAiPermissionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPermissionRequest 'DiGi\.Node\.Classes\.NodeAiPermissionRequest')  
↳ [NodeAiPermissionsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiPermissionsResult 'DiGi\.Node\.Classes\.NodeAiPermissionsResult')  
↳ [NodeAiSubject](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAiSubject 'DiGi\.Node\.Classes\.NodeAiSubject')  
↳ [NodeAlarm](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarm 'DiGi\.Node\.Classes\.NodeAlarm')  
↳ [NodeAlarmsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAlarmsResult 'DiGi\.Node\.Classes\.NodeAlarmsResult')  
↳ [NodeApprovalRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeApprovalRequest 'DiGi\.Node\.Classes\.NodeApprovalRequest')  
↳ [NodeArtifactContentResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactContentResult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')  
↳ [NodeArtifactPinRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactPinRequest 'DiGi\.Node\.Classes\.NodeArtifactPinRequest')  
↳ [NodeArtifactResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactResult 'DiGi\.Node\.Classes\.NodeArtifactResult')  
↳ [NodeArtifactUploadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactUploadRequest 'DiGi\.Node\.Classes\.NodeArtifactUploadRequest')  
↳ [NodeArtifactUploadResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeArtifactUploadResult 'DiGi\.Node\.Classes\.NodeArtifactUploadResult')  
↳ [NodeBudget](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeBudget 'DiGi\.Node\.Classes\.NodeBudget')  
↳ [NodeConsent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsent 'DiGi\.Node\.Classes\.NodeConsent')  
↳ [NodeConsentRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeConsentRequest 'DiGi\.Node\.Classes\.NodeConsentRequest')  
↳ [NodeDefaultRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeDefaultRequest 'DiGi\.Node\.Classes\.NodeDefaultRequest')  
↳ [NodeErrorResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeErrorResult 'DiGi\.Node\.Classes\.NodeErrorResult')  
↳ [NodeEstimateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEstimateRequest 'DiGi\.Node\.Classes\.NodeEstimateRequest')  
↳ [NodeEvent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEvent 'DiGi\.Node\.Classes\.NodeEvent')  
↳ [NodeEventReadRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventReadRequest 'DiGi\.Node\.Classes\.NodeEventReadRequest')  
↳ [NodeEventsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventsResult 'DiGi\.Node\.Classes\.NodeEventsResult')  
↳ [NodeEventSummaryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeEventSummaryResult 'DiGi\.Node\.Classes\.NodeEventSummaryResult')  
↳ [NodeFitItem](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitItem 'DiGi\.Node\.Classes\.NodeFitItem')  
↳ [NodeFitResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeFitResult 'DiGi\.Node\.Classes\.NodeFitResult')  
↳ [NodeHeartbeatRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatRequest 'DiGi\.Node\.Classes\.NodeHeartbeatRequest')  
↳ [NodeHeartbeatResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatResult 'DiGi\.Node\.Classes\.NodeHeartbeatResult')  
↳ [NodeHeartbeatSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeartbeatSettings 'DiGi\.Node\.Classes\.NodeHeartbeatSettings')  
↳ [NodeHeldJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeHeldJob 'DiGi\.Node\.Classes\.NodeHeldJob')  
↳ [NodeIdResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeIdResult 'DiGi\.Node\.Classes\.NodeIdResult')  
↳ [NodeJob](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJob 'DiGi\.Node\.Classes\.NodeJob')  
↳ [NodeJobAbandonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobAbandonRequest 'DiGi\.Node\.Classes\.NodeJobAbandonRequest')  
↳ [NodeJobCanceledRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCanceledRequest 'DiGi\.Node\.Classes\.NodeJobCanceledRequest')  
↳ [NodeJobCancellation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')  
↳ [NodeJobClaimResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobClaimResult 'DiGi\.Node\.Classes\.NodeJobClaimResult')  
↳ [NodeJobCompleteRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCompleteRequest 'DiGi\.Node\.Classes\.NodeJobCompleteRequest')  
↳ [NodeJobCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobCreateRequest 'DiGi\.Node\.Classes\.NodeJobCreateRequest')  
↳ [NodeJobDeliveryResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDeliveryResult 'DiGi\.Node\.Classes\.NodeJobDeliveryResult')  
↳ [NodeJobDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobDetailsResult 'DiGi\.Node\.Classes\.NodeJobDetailsResult')  
↳ [NodeJobFailRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobFailRequest 'DiGi\.Node\.Classes\.NodeJobFailRequest')  
↳ [NodeJobLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobLimits 'DiGi\.Node\.Classes\.NodeJobLimits')  
↳ [NodeJobMeasures](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobMeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')  
↳ [NodeJobOwner](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobOwner 'DiGi\.Node\.Classes\.NodeJobOwner')  
↳ [NodeJobPermission](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobPermission 'DiGi\.Node\.Classes\.NodeJobPermission')  
↳ [NodeJobProgressRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressRequest 'DiGi\.Node\.Classes\.NodeJobProgressRequest')  
↳ [NodeJobProgressResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobProgressResult 'DiGi\.Node\.Classes\.NodeJobProgressResult')  
↳ [NodeJobRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRequest 'DiGi\.Node\.Classes\.NodeJobRequest')  
↳ [NodeJobRerunRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobRerunRequest 'DiGi\.Node\.Classes\.NodeJobRerunRequest')  
↳ [NodeJobReservation](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobReservation 'DiGi\.Node\.Classes\.NodeJobReservation')  
↳ [NodeJobResumeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeRequest 'DiGi\.Node\.Classes\.NodeJobResumeRequest')  
↳ [NodeJobResumeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobResumeResult 'DiGi\.Node\.Classes\.NodeJobResumeResult')  
↳ [NodeJobsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobsResult 'DiGi\.Node\.Classes\.NodeJobsResult')  
↳ [NodeJobStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeJobStateResult 'DiGi\.Node\.Classes\.NodeJobStateResult')  
↳ [NodeKeyRotateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeKeyRotateRequest 'DiGi\.Node\.Classes\.NodeKeyRotateRequest')  
↳ [NodeMachineFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFit 'DiGi\.Node\.Classes\.NodeMachineFit')  
↳ [NodeMachineFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMachineFitsResult 'DiGi\.Node\.Classes\.NodeMachineFitsResult')  
↳ [NodeMapResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapResult 'DiGi\.Node\.Classes\.NodeMapResult')  
↳ [NodeMapRow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapRow 'DiGi\.Node\.Classes\.NodeMapRow')  
↳ [NodeMapTile](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMapTile 'DiGi\.Node\.Classes\.NodeMapTile')  
↳ [NodeMemoryRerun](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeMemoryRerun 'DiGi\.Node\.Classes\.NodeMemoryRerun')  
↳ [NodeNotificationPreference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')  
↳ [NodeNotificationPreferenceSet](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeNotificationPreferenceSet 'DiGi\.Node\.Classes\.NodeNotificationPreferenceSet')  
↳ [NodeOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverview 'DiGi\.Node\.Classes\.NodeOverview')  
↳ [NodeOverviewsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeOverviewsResult 'DiGi\.Node\.Classes\.NodeOverviewsResult')  
↳ [NodePackage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackage 'DiGi\.Node\.Classes\.NodePackage')  
↳ [NodePackageFit](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFit 'DiGi\.Node\.Classes\.NodePackageFit')  
↳ [NodePackageFitsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageFitsResult 'DiGi\.Node\.Classes\.NodePackageFitsResult')  
↳ [NodePackagePublishRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishRequest 'DiGi\.Node\.Classes\.NodePackagePublishRequest')  
↳ [NodePackagePublishResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagePublishResult 'DiGi\.Node\.Classes\.NodePackagePublishResult')  
↳ [NodePackageReference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackageReference 'DiGi\.Node\.Classes\.NodePackageReference')  
↳ [NodePackagesResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePackagesResult 'DiGi\.Node\.Classes\.NodePackagesResult')  
↳ [NodePairing](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairing 'DiGi\.Node\.Classes\.NodePairing')  
↳ [NodePairingApproveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingApproveRequest 'DiGi\.Node\.Classes\.NodePairingApproveRequest')  
↳ [NodePairingLookupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingLookupResult 'DiGi\.Node\.Classes\.NodePairingLookupResult')  
↳ [NodePairingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingRequest 'DiGi\.Node\.Classes\.NodePairingRequest')  
↳ [NodePairingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingResult 'DiGi\.Node\.Classes\.NodePairingResult')  
↳ [NodePairingTokenRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePairingTokenRequest 'DiGi\.Node\.Classes\.NodePairingTokenRequest')  
↳ [NodePermissionChoice](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionChoice 'DiGi\.Node\.Classes\.NodePermissionChoice')  
↳ [NodePermissionLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionLimits 'DiGi\.Node\.Classes\.NodePermissionLimits')  
↳ [NodePermissionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionResult 'DiGi\.Node\.Classes\.NodePermissionResult')  
↳ [NodePermissionRule](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionRule 'DiGi\.Node\.Classes\.NodePermissionRule')  
↳ [NodePermissionSettings](DiGi.Node.Classes.md#DiGi.Node.Classes.NodePermissionSettings 'DiGi\.Node\.Classes\.NodePermissionSettings')  
↳ [NodeReasonRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReasonRequest 'DiGi\.Node\.Classes\.NodeReasonRequest')  
↳ [NodeRelease](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRelease 'DiGi\.Node\.Classes\.NodeRelease')  
↳ [NodeReleaseIndex](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeReleaseIndex 'DiGi\.Node\.Classes\.NodeReleaseIndex')  
↳ [NodeResultOverview](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeResultOverview 'DiGi\.Node\.Classes\.NodeResultOverview')  
↳ [NodeRunEstimate](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunEstimate 'DiGi\.Node\.Classes\.NodeRunEstimate')  
↳ [NodeRunSetup](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetup 'DiGi\.Node\.Classes\.NodeRunSetup')  
↳ [NodeRunSetupDifference](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupDifference 'DiGi\.Node\.Classes\.NodeRunSetupDifference')  
↳ [NodeRunSetupRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupRequest 'DiGi\.Node\.Classes\.NodeRunSetupRequest')  
↳ [NodeRunSetupResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupResult 'DiGi\.Node\.Classes\.NodeRunSetupResult')  
↳ [NodeRunSetupsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeRunSetupsResult 'DiGi\.Node\.Classes\.NodeRunSetupsResult')  
↳ [NodeSelfRemoveRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSelfRemoveRequest 'DiGi\.Node\.Classes\.NodeSelfRemoveRequest')  
↳ [NodeServerStepReport](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeServerStepReport 'DiGi\.Node\.Classes\.NodeServerStepReport')  
↳ [NodeSessionChallengeRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeRequest 'DiGi\.Node\.Classes\.NodeSessionChallengeRequest')  
↳ [NodeSessionChallengeResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionChallengeResult 'DiGi\.Node\.Classes\.NodeSessionChallengeResult')  
↳ [NodeSessionRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionRequest 'DiGi\.Node\.Classes\.NodeSessionRequest')  
↳ [NodeSessionResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSessionResult 'DiGi\.Node\.Classes\.NodeSessionResult')  
↳ [NodeSettingDefinition](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingDefinition 'DiGi\.Node\.Classes\.NodeSettingDefinition')  
↳ [NodeSettingResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingResult 'DiGi\.Node\.Classes\.NodeSettingResult')  
↳ [NodeSettingsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingsResult 'DiGi\.Node\.Classes\.NodeSettingsResult')  
↳ [NodeSettingUsage](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSettingUsage 'DiGi\.Node\.Classes\.NodeSettingUsage')  
↳ [NodeSignedContent](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedContent 'DiGi\.Node\.Classes\.NodeSignedContent')  
↳ [NodeSignedManifestResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSignedManifestResult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')  
↳ [NodeSpecification](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeSpecification 'DiGi\.Node\.Classes\.NodeSpecification')  
↳ [NodeStatusOptions](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStatusOptions 'DiGi\.Node\.Classes\.NodeStatusOptions')  
↳ [NodeStepRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStepRequest 'DiGi\.Node\.Classes\.NodeStepRequest')  
↳ [NodeStepRequestInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeStepRequestInput 'DiGi\.Node\.Classes\.NodeStepRequestInput')  
↳ [NodeTaskResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeTaskResult 'DiGi\.Node\.Classes\.NodeTaskResult')  
↳ [NodeUser](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUser 'DiGi\.Node\.Classes\.NodeUser')  
↳ [NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult')  
↳ [NodeUserSettingRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserSettingRequest 'DiGi\.Node\.Classes\.NodeUserSettingRequest')  
↳ [NodeWorkflow](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflow 'DiGi\.Node\.Classes\.NodeWorkflow')  
↳ [NodeWorkflowBinding](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowBinding 'DiGi\.Node\.Classes\.NodeWorkflowBinding')  
↳ [NodeWorkflowCreateRequest](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowCreateRequest 'DiGi\.Node\.Classes\.NodeWorkflowCreateRequest')  
↳ [NodeWorkflowDefinitionsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowDefinitionsResult 'DiGi\.Node\.Classes\.NodeWorkflowDefinitionsResult')  
↳ [NodeWorkflowDetailsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowDetailsResult 'DiGi\.Node\.Classes\.NodeWorkflowDetailsResult')  
↳ [NodeWorkflowFailurePolicy](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailurePolicy 'DiGi\.Node\.Classes\.NodeWorkflowFailurePolicy')  
↳ [NodeWorkflowFailureResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowFailureResult 'DiGi\.Node\.Classes\.NodeWorkflowFailureResult')  
↳ [NodeWorkflowInput](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowInput 'DiGi\.Node\.Classes\.NodeWorkflowInput')  
↳ [NodeWorkflowMap](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowMap 'DiGi\.Node\.Classes\.NodeWorkflowMap')  
↳ [NodeWorkflowOutputResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowOutputResult 'DiGi\.Node\.Classes\.NodeWorkflowOutputResult')  
↳ [NodeWorkflowResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowResult 'DiGi\.Node\.Classes\.NodeWorkflowResult')  
↳ [NodeWorkflowsResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowsResult 'DiGi\.Node\.Classes\.NodeWorkflowsResult')  
↳ [NodeWorkflowStateResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStateResult 'DiGi\.Node\.Classes\.NodeWorkflowStateResult')  
↳ [NodeWorkflowStep](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStep 'DiGi\.Node\.Classes\.NodeWorkflowStep')  
↳ [NodeWorkflowStepResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeWorkflowStepResult 'DiGi\.Node\.Classes\.NodeWorkflowStepResult')  
↳ [PackageEntryPoint](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageEntryPoint 'DiGi\.Node\.Classes\.PackageEntryPoint')  
↳ [PackageExecution](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageExecution 'DiGi\.Node\.Classes\.PackageExecution')  
↳ [PackageFile](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageFile 'DiGi\.Node\.Classes\.PackageFile')  
↳ [PackageKey](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKey 'DiGi\.Node\.Classes\.PackageKey')  
↳ [PackageKeyList](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageKeyList 'DiGi\.Node\.Classes\.PackageKeyList')  
↳ [PackageLimits](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageLimits 'DiGi\.Node\.Classes\.PackageLimits')  
↳ [PackageManifest](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageManifest 'DiGi\.Node\.Classes\.PackageManifest')  
↳ [PackageMap](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageMap 'DiGi\.Node\.Classes\.PackageMap')  
↳ [PackageMapValue](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageMapValue 'DiGi\.Node\.Classes\.PackageMapValue')  
↳ [PackagePort](DiGi.Node.Classes.md#DiGi.Node.Classes.PackagePort 'DiGi\.Node\.Classes\.PackagePort')  
↳ [PackageRequirements](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageRequirements 'DiGi\.Node\.Classes\.PackageRequirements')  
↳ [PackageResources](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageResources 'DiGi\.Node\.Classes\.PackageResources')  
↳ [PackageSignature](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageSignature 'DiGi\.Node\.Classes\.PackageSignature')  
↳ [PackageVerificationResult](DiGi.Node.Classes.md#DiGi.Node.Classes.PackageVerificationResult 'DiGi\.Node\.Classes\.PackageVerificationResult')

Implements [INodeObject](DiGi.Node.Interfaces.md#DiGi.Node.Interfaces.INodeObject 'DiGi\.Node\.Interfaces\.INodeObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject'), [DiGi\.Core\.Interfaces\.ICloneableObject&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1')[DiGi\.Core\.Interfaces\.ISerializableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iserializableobject 'DiGi\.Core\.Interfaces\.ISerializableObject')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject-1 'DiGi\.Core\.Interfaces\.ICloneableObject\`1'), [DiGi\.Core\.Interfaces\.ICloneableObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.icloneableobject 'DiGi\.Core\.Interfaces\.ICloneableObject')

<a name='DiGi.Node.Interfaces.IUserDirectory'></a>

## IUserDirectory Interface

The only way DiGi\.Node reads accounts\. It is implemented outside DiGi\.Node, over the user database, so DiGi\.Node never holds the connection to it\.

```csharp
public interface IUserDirectory
```
### Methods

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.ExistingUserIdsAsync\(IEnumerable\<int\>, int, CancellationToken\) Method

Gets those of the identifiers that belong to an existing account\. This is the only answer from which an account is taken to be gone\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> ExistingUserIdsAsync(System.Collections.Generic.IEnumerable<int>? userIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers\.

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.ExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The existing identifiers, empty when none exists; null when they could not be read, which says nothing about any account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.IsSharedDataWriterAsync\(int, int, CancellationToken\) Method

Gets the answer whether an account may write shared data\.

```csharp
System.Threading.Tasks.Task<bool> IsSharedDataWriterAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.IsSharedDataWriterAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may; false when it may not, does not exist or could not be read\.

<a name='DiGi.Node.Interfaces.IUserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.NodeAccessTokensAsync\(Nullable\<int\>, int, CancellationToken\) Method

Gets the active personal access tokens of the node scopes: not revoked and not expired\. A token itself is never part of the answer\.

```csharp
System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAccessToken>?> NodeAccessTokensAsync(System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for every account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.NodeAccessTokensAsync(System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAccessToken](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeAccessToken 'DiGi\.Node\.Classes\.NodeAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The tokens, empty when there is none; null when they could not be read, which says nothing about any token\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.TryGetUserAsync\(int, int, CancellationToken\) Method

Gets the account with an identifier\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> TryGetUserAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken)'></a>

## IUserDirectory\.TryGetUserAsync\(string, int, CancellationToken\) Method

Gets the account with an email\.

```csharp
System.Threading.Tasks.Task<DiGi.Node.Classes.NodeUserResult?> TryGetUserAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a database command in seconds\.

<a name='DiGi.Node.Interfaces.IUserDirectory.TryGetUserAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeUserResult](DiGi.Node.Classes.md#DiGi.Node.Classes.NodeUserResult 'DiGi\.Node\.Classes\.NodeUserResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, holding no account when there is no such account; null when the accounts could not be read, which says nothing about any account\.