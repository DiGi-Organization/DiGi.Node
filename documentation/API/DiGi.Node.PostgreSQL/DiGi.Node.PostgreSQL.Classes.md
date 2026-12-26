#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL\.Classes Namespace
### Classes

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult'></a>

## NodeAdminMachineResult Class

One machine with what the operator list is made of: the machine, its owners, the jobs it holds and the evidence of its dispute mark \(04, operator routes, D92\)\.

```csharp
public class NodeAdminMachineResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAdminMachineResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string)'></a>

## NodeAdminMachineResult\(Node, List\<NodeUser\>, List\<NodeJob\>, Nullable\<Guid\>, string\) Constructor

Initializes a new instance of the [NodeAdminMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAdminMachineResult') class\.

```csharp
public NodeAdminMachineResult(DiGi.Node.Classes.Node node, System.Collections.Generic.List<DiGi.Node.Classes.NodeUser>? owners, System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>? nodeJobs, System.Nullable<System.Guid> disputedJobId, string? disputeEvidenceJson);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine as the server holds it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string).owners'></a>

`owners` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The accounts that own the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string).nodeJobs'></a>

`nodeJobs` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The jobs the machine holds, interrupted ones included, without their input, result and messages\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string).disputedJobId'></a>

`disputedJobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job whose result was disputed, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeAdminMachineResult(DiGi.Node.Classes.Node,System.Collections.Generic.List_DiGi.Node.Classes.NodeUser_,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,System.Nullable_System.Guid_,string).disputeEvidenceJson'></a>

`disputeEvidenceJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The evidence of the dispute as JSON, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.DisputedJobId'></a>

## NodeAdminMachineResult\.DisputedJobId Property

Gets the job whose result was disputed, or null\.

```csharp
public System.Nullable<System.Guid> DisputedJobId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.DisputeEvidenceJson'></a>

## NodeAdminMachineResult\.DisputeEvidenceJson Property

Gets the evidence of the dispute as JSON, or null\.

```csharp
public string? DisputeEvidenceJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.Node'></a>

## NodeAdminMachineResult\.Node Property

Gets the machine as the server holds it\.

```csharp
public DiGi.Node.Classes.Node Node { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.NodeJobs'></a>

## NodeAdminMachineResult\.NodeJobs Property

Gets the jobs the machine holds, interrupted ones included\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeJob> NodeJobs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult.Owners'></a>

## NodeAdminMachineResult\.Owners Property

Gets the accounts that own the machine\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeUser> Owners { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision'></a>

## NodeAiDecision Class

What the pause switch and the permissions answer for one run an AI model asks for\.

```csharp
public class NodeAiDecision
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAiDecision
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings)'></a>

## NodeAiDecision\(bool, NodePermission, NodePermissionRule, bool, NodePermissionSettings\) Constructor

Initializes a new instance of the [NodeAiDecision](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiDecision 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiDecision') class\.

```csharp
public NodeAiDecision(bool isPaused, DiGi.Node.Enums.NodePermission permission, DiGi.Node.Classes.NodePermissionRule? nodePermissionRule, bool sharedData, DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings).isPaused'></a>

`isPaused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether all AI models of the account are paused\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings).permission'></a>

`permission` [DiGi\.Node\.Enums\.NodePermission](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermission 'DiGi\.Node\.Enums\.NodePermission')

The answer\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings).nodePermissionRule'></a>

`nodePermissionRule` [DiGi\.Node\.Classes\.NodePermissionRule](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionrule 'DiGi\.Node\.Classes\.NodePermissionRule')

The rule that gave the answer, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings).sharedData'></a>

`sharedData` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run, once allowed, may change shared data\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.NodeAiDecision(bool,DiGi.Node.Enums.NodePermission,DiGi.Node.Classes.NodePermissionRule,bool,DiGi.Node.Classes.NodePermissionSettings).nodePermissionSettings'></a>

`nodePermissionSettings` [DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The permissions of the subject, or null when they cannot be read\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.IsPaused'></a>

## NodeAiDecision\.IsPaused Property

Gets whether all AI models of the account are paused\.

```csharp
public bool IsPaused { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.Permission'></a>

## NodeAiDecision\.Permission Property

Gets the answer\.

```csharp
public DiGi.Node.Enums.NodePermission Permission { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodePermission](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermission 'DiGi\.Node\.Enums\.NodePermission')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.Rule'></a>

## NodeAiDecision\.Rule Property

Gets the rule that gave the answer, or null\.

```csharp
public DiGi.Node.Classes.NodePermissionRule? Rule { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodePermissionRule](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionrule 'DiGi\.Node\.Classes\.NodePermissionRule')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.Settings'></a>

## NodeAiDecision\.Settings Property

Gets the permissions of the subject, or null when they cannot be read\.

```csharp
public DiGi.Node.Classes.NodePermissionSettings? Settings { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiDecision.SharedData'></a>

## NodeAiDecision\.SharedData Property

Gets whether the run, once allowed, may change shared data\.

```csharp
public bool SharedData { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun'></a>

## NodeAiRun Class

A run an AI model asks for, as the permissions need it \(DiGi\.Node documentation 19 §4\)\. The server builds it from the
credential and its own data, never from what the model says, except for the reason\.

```csharp
public class NodeAiRun
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAiRun
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool)'></a>

## NodeAiRun\(NodeJobCreator, Nullable\<Guid\>, string, string, NodePermissionAction, IEnumerable\<PackageManifest\>, IEnumerable\<Guid\>, bool\) Constructor

Initializes a new instance of the [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun') class\.

```csharp
public NodeAiRun(DiGi.Node.Enums.NodeJobCreator nodeJobCreator, System.Nullable<System.Guid> accessTokenId, string? tokenName, string? reason, DiGi.Node.Enums.NodePermissionAction nodePermissionAction, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest>? packageManifests, System.Collections.Generic.IEnumerable<System.Guid>? nodeIds, bool changesSharedData=false);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

Who asks: the AI Assistant or an access token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The identifier of the access token, or null for the AI Assistant\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the access token, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The model's own words on why, or null; cut to the longest kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).nodePermissionAction'></a>

`nodePermissionAction` [DiGi\.Node\.Enums\.NodePermissionAction](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionaction 'DiGi\.Node\.Enums\.NodePermissionAction')

The action: a run on own or on shared machines\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The scripts the run would use\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines it could go to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeAiRun(DiGi.Node.Enums.NodeJobCreator,System.Nullable_System.Guid_,string,string,DiGi.Node.Enums.NodePermissionAction,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IEnumerable_System.Guid_,bool).changesSharedData'></a>

`changesSharedData` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the run would write shared data when allowed to\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.AccessTokenId'></a>

## NodeAiRun\.AccessTokenId Property

Gets the identifier of the access token, or null\.

```csharp
public System.Nullable<System.Guid> AccessTokenId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.Action'></a>

## NodeAiRun\.Action Property

Gets the action\.

```csharp
public DiGi.Node.Enums.NodePermissionAction Action { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodePermissionAction](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionaction 'DiGi\.Node\.Enums\.NodePermissionAction')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.ChangesSharedData'></a>

## NodeAiRun\.ChangesSharedData Property

Gets whether the run would write shared data when allowed to\.

```csharp
public bool ChangesSharedData { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.CreatedBy'></a>

## NodeAiRun\.CreatedBy Property

Gets who asks\.

```csharp
public DiGi.Node.Enums.NodeJobCreator CreatedBy { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.NodeIds'></a>

## NodeAiRun\.NodeIds Property

Gets the machines the run could go to\.

```csharp
public System.Collections.Generic.List<System.Guid> NodeIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.Packages'></a>

## NodeAiRun\.Packages Property

Gets the scripts the run would use, by name and trust level\.

```csharp
public System.Collections.Generic.List<(string Name,DiGi.Node.Enums.PackageTrust Trust)> Packages { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.Reason'></a>

## NodeAiRun\.Reason Property

Gets the model's own words on why, or null\.

```csharp
public string? Reason { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.Subject'></a>

## NodeAiRun\.Subject Property

Gets the subject whose permissions apply\.

```csharp
public DiGi.Node.Enums.NodePermissionSubject Subject { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAiRun.TokenName'></a>

## NodeAiRun\.TokenName Property

Gets the name of the access token, or null\.

```csharp
public string? TokenName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult'></a>

## NodeAlarmRaiseResult Class

The answer to the raising of an operator alarm\.

```csharp
public class NodeAlarmRaiseResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeAlarmRaiseResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult.NodeAlarmRaiseResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int)'></a>

## NodeAlarmRaiseResult\(NodeTransitionOutcome, int\) Constructor

Initializes a new instance of the [NodeAlarmRaiseResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAlarmRaiseResult') class\.

```csharp
public NodeAlarmRaiseResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome outcome, int eventCount=0);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult.NodeAlarmRaiseResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int).outcome'></a>

`outcome` [NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult.NodeAlarmRaiseResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int).eventCount'></a>

`eventCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of events written, one for each account that is told\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult.EventCount'></a>

## NodeAlarmRaiseResult\.EventCount Property

Gets the number of events written, one for each account that is told\.

```csharp
public int EventCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult.Outcome'></a>

## NodeAlarmRaiseResult\.Outcome Property

Gets what became of the request: [Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Done') when the alarm was raised, [Repeated](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Repeated 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Repeated') when an alarm with the key is open already, [Invalid](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Invalid 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Invalid') for a key, a severity or data that is not allowed, and [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') without a connection or tables\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome { get; }
```

#### Property Value
[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult'></a>

## NodeApproveResult Class

The answer to the approval of a pairing\.

```csharp
public class NodeApproveResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeApproveResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult.NodeApproveResult(DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome,System.Nullable_System.Guid_)'></a>

## NodeApproveResult\(NodeApproveOutcome, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodeApproveResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeApproveResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeApproveResult') class\.

```csharp
public NodeApproveResult(DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome outcome, System.Nullable<System.Guid> nodeId=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult.NodeApproveResult(DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome,System.Nullable_System.Guid_).outcome'></a>

`outcome` [NodeApproveOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeApproveOutcome')

What became of the approval\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult.NodeApproveResult(DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome,System.Nullable_System.Guid_).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of the pairing, or null when there is none\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult.NodeId'></a>

## NodeApproveResult\.NodeId Property

Gets the machine of the pairing, or null when there is none\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeApproveResult.Outcome'></a>

## NodeApproveResult\.Outcome Property

Gets what became of the approval\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome Outcome { get; }
```

#### Property Value
[NodeApproveOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeApproveOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeApproveOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult'></a>

## NodeArtifactCommitResult Class

The answer to the commit of an upload\.

```csharp
public class NodeArtifactCommitResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactCommitResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult.NodeArtifactCommitResult(DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome,DiGi.Node.Classes.NodeArtifactResult)'></a>

## NodeArtifactCommitResult\(NodeArtifactOutcome, NodeArtifactResult\) Constructor

Initializes a new instance of the [NodeArtifactCommitResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactCommitResult') class\.

```csharp
public NodeArtifactCommitResult(DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome nodeArtifactOutcome, DiGi.Node.Classes.NodeArtifactResult? nodeArtifactResult);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult.NodeArtifactCommitResult(DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome,DiGi.Node.Classes.NodeArtifactResult).nodeArtifactOutcome'></a>

`nodeArtifactOutcome` [NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')

What became of it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult.NodeArtifactCommitResult(DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome,DiGi.Node.Classes.NodeArtifactResult).nodeArtifactResult'></a>

`nodeArtifactResult` [DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult')

The artifact, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult.NodeArtifact'></a>

## NodeArtifactCommitResult\.NodeArtifact Property

Gets the artifact, or null\.

```csharp
public DiGi.Node.Classes.NodeArtifactResult? NodeArtifact { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult.Outcome'></a>

## NodeArtifactCommitResult\.Outcome Property

Gets what became of it\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome Outcome { get; }
```

#### Property Value
[NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile'></a>

## NodeArtifactFile Class

A stored artifact as a caller may download it\.

```csharp
public class NodeArtifactFile
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactFile
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.NodeArtifactFile(string,string,string)'></a>

## NodeArtifactFile\(string, string, string\) Constructor

Initializes a new instance of the [NodeArtifactFile](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactFile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile') class\.

```csharp
public NodeArtifactFile(string sha256, string storedSha256, string? fileName);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.NodeArtifactFile(string,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact, which names its file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.NodeArtifactFile(string,string,string).storedSha256'></a>

`storedSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the stored file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.NodeArtifactFile(string,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the account gave the file, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.FileName'></a>

## NodeArtifactFile\.FileName Property

Gets the name the account gave the file, or null\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.Sha256'></a>

## NodeArtifactFile\.Sha256 Property

Gets the id of the artifact, which names its file\.

```csharp
public string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactFile.StoredSha256'></a>

## NodeArtifactFile\.StoredSha256 Property

Gets the SHA\-256 of the stored file\.

```csharp
public string StoredSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem'></a>

## NodeArtifactItem Class

What a workflow must know of an artifact its account may use, without opening the file\.

```csharp
public class NodeArtifactItem
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactItem
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string)'></a>

## NodeArtifactItem\(string, NodeArtifactKind, IReadOnlyList\<string\>, Nullable\<int\>, string, string\) Constructor

Initializes a new instance of the [NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem') class\.

```csharp
public NodeArtifactItem(string sha256, DiGi.Node.Enums.NodeArtifactKind nodeArtifactKind, System.Collections.Generic.IReadOnlyList<string>? typeNames, System.Nullable<int> elementCount, string? mediaType, string? fileName);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).nodeArtifactKind'></a>

`nodeArtifactKind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

The kind\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).typeNames'></a>

`typeNames` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The types of its elements, or null for a file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).elementCount'></a>

`elementCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of its elements, or null for a file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type of a file, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.NodeArtifactItem(string,DiGi.Node.Enums.NodeArtifactKind,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string,string).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file name the account gave it, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.ElementCount'></a>

## NodeArtifactItem\.ElementCount Property

Gets the number of its elements\. A file is one element\.

```csharp
public int ElementCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.FileName'></a>

## NodeArtifactItem\.FileName Property

Gets the file name the account gave it, or null\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.Kind'></a>

## NodeArtifactItem\.Kind Property

Gets the kind\.

```csharp
public DiGi.Node.Enums.NodeArtifactKind Kind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.MediaType'></a>

## NodeArtifactItem\.MediaType Property

Gets the media type of a file, or null\.

```csharp
public string? MediaType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.Sha256'></a>

## NodeArtifactItem\.Sha256 Property

Gets the id of the artifact\.

```csharp
public string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactItem.TypeNames'></a>

## NodeArtifactItem\.TypeNames Property

Gets the types of its elements, or null for a file\.

```csharp
public System.Collections.Generic.IReadOnlyList<string>? TypeNames { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob'></a>

## NodeArtifactJob Class

The job a job token or a delivery token acts for at the artifact routes\.

```csharp
public class NodeArtifactJob
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactJob
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest)'></a>

## NodeArtifactJob\(Guid, int, Guid, Nullable\<Guid\>, PackageManifest\) Constructor

Initializes a new instance of the [NodeArtifactJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob') class\.

```csharp
public NodeArtifactJob(System.Guid jobId, int userId, System.Guid claimId, System.Nullable<System.Guid> workflowId, DiGi.Node.Classes.PackageManifest? packageManifest);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that created it and that its outputs belong to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim the token belongs to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow of the job, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.NodeArtifactJob(System.Guid,int,System.Guid,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest of its package, with the declared outputs\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.ClaimId'></a>

## NodeArtifactJob\.ClaimId Property

Gets the claim the token belongs to\.

```csharp
public System.Guid ClaimId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.JobId'></a>

## NodeArtifactJob\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.PackageManifest'></a>

## NodeArtifactJob\.PackageManifest Property

Gets the manifest of its package, with the declared outputs\.

```csharp
public DiGi.Node.Classes.PackageManifest? PackageManifest { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.UserId'></a>

## NodeArtifactJob\.UserId Property

Gets the account that created it and that its outputs belong to\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactJob.WorkflowId'></a>

## NodeArtifactJob\.WorkflowId Property

Gets the workflow of the job, or null\.

```csharp
public System.Nullable<System.Guid> WorkflowId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart'></a>

## NodeArtifactPart Class

One received part of an upload\.

```csharp
public class NodeArtifactPart
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactPart
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.NodeArtifactPart(int,long,long,string)'></a>

## NodeArtifactPart\(int, long, long, string\) Constructor

Initializes a new instance of the [NodeArtifactPart](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactPart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart') class\.

```csharp
public NodeArtifactPart(int number, long storedBytes, long contentBytes, string? sha256);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.NodeArtifactPart(int,long,long,string).number'></a>

`number` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the part; the parts are joined in the order of their numbers\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.NodeArtifactPart(int,long,long,string).storedBytes'></a>

`storedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Its size as sent, compressed\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.NodeArtifactPart(int,long,long,string).contentBytes'></a>

`contentBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

Its uncompressed size\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.NodeArtifactPart(int,long,long,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the part as sent\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.ContentBytes'></a>

## NodeArtifactPart\.ContentBytes Property

Gets its uncompressed size\.

```csharp
public long ContentBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.Number'></a>

## NodeArtifactPart\.Number Property

Gets the number of the part; the parts are joined in the order of their numbers\.

```csharp
public int Number { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.Sha256'></a>

## NodeArtifactPart\.Sha256 Property

Gets the SHA\-256 of the part as sent\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactPart.StoredBytes'></a>

## NodeArtifactPart\.StoredBytes Property

Gets its size as sent, compressed\.

```csharp
public long StoredBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload'></a>

## NodeArtifactUpload Class

An upload of an artifact: what was promised and which parts are there\.

```csharp
public class NodeArtifactUpload
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactUpload
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool)'></a>

## NodeArtifactUpload\(Guid, int, Nullable\<Guid\>, Nullable\<Guid\>, string, string, string, NodeArtifactKind, string, List\<NodeArtifactPart\>, bool\) Constructor

Initializes a new instance of the [NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload') class\.

```csharp
public NodeArtifactUpload(System.Guid id, int userId, System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> claimId, string? outputName, string? mediaType, string? fileName, DiGi.Node.Enums.NodeArtifactKind kind, string sha256, System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeArtifactPart> parts, bool isCommitted);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the upload\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account it counts for\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job whose output it is, or null for an upload of a user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim that made the output, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).outputName'></a>

`outputName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The declared output, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).mediaType'></a>

`mediaType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The media type of a file, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).fileName'></a>

`fileName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the file, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).kind'></a>

`kind` [DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

What the artifact holds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The promised id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).parts'></a>

`parts` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeArtifactPart](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactPart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The received parts in the order of their numbers\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.NodeArtifactUpload(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,string,string,DiGi.Node.Enums.NodeArtifactKind,string,System.Collections.Generic.List_DiGi.Node.PostgreSQL.Classes.NodeArtifactPart_,bool).isCommitted'></a>

`isCommitted` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether it was committed; its parts are gone then\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.ClaimId'></a>

## NodeArtifactUpload\.ClaimId Property

Gets the claim that made the output, or null\.

```csharp
public System.Nullable<System.Guid> ClaimId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.FileName'></a>

## NodeArtifactUpload\.FileName Property

Gets the name of the file, or null\.

```csharp
public string? FileName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.Id'></a>

## NodeArtifactUpload\.Id Property

Gets the id of the upload\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.IsCommitted'></a>

## NodeArtifactUpload\.IsCommitted Property

Gets the answer whether it was committed; its parts are gone then\.

```csharp
public bool IsCommitted { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.JobId'></a>

## NodeArtifactUpload\.JobId Property

Gets the job whose output it is, or null for an upload of a user\.

```csharp
public System.Nullable<System.Guid> JobId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.Kind'></a>

## NodeArtifactUpload\.Kind Property

Gets what the artifact holds\.

```csharp
public DiGi.Node.Enums.NodeArtifactKind Kind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeArtifactKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactkind 'DiGi\.Node\.Enums\.NodeArtifactKind')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.MediaType'></a>

## NodeArtifactUpload\.MediaType Property

Gets the media type of a file, or null\.

```csharp
public string? MediaType { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.OutputName'></a>

## NodeArtifactUpload\.OutputName Property

Gets the declared output, or null\.

```csharp
public string? OutputName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.Parts'></a>

## NodeArtifactUpload\.Parts Property

Gets the received parts in the order of their numbers\.

```csharp
public System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeArtifactPart> Parts { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeArtifactPart](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactPart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.Sha256'></a>

## NodeArtifactUpload\.Sha256 Property

Gets the promised id of the artifact\.

```csharp
public string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload.UserId'></a>

## NodeArtifactUpload\.UserId Property

Gets the account it counts for\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage'></a>

## NodeArtifactUsage Class

What an account has stored \(18 §4\.3\)\.

```csharp
public class NodeArtifactUsage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeArtifactUsage
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.NodeArtifactUsage(long,long,long,int)'></a>

## NodeArtifactUsage\(long, long, long, int\) Constructor

Initializes a new instance of the [NodeArtifactUsage](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUsage') class\.

```csharp
public NodeArtifactUsage(long referenceBytes, long uploadBytes, long reservedBytes, int uploadCount);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.NodeArtifactUsage(long,long,long,int).referenceBytes'></a>

`referenceBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The artifacts it can use, each counted once\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.NodeArtifactUsage(long,long,long,int).uploadBytes'></a>

`uploadBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The received parts of its unfinished uploads\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.NodeArtifactUsage(long,long,long,int).reservedBytes'></a>

`reservedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

What its running workflows may still store\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.NodeArtifactUsage(long,long,long,int).uploadCount'></a>

`uploadCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of its unfinished uploads\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.ReferenceBytes'></a>

## NodeArtifactUsage\.ReferenceBytes Property

Gets the artifacts it can use, each counted once\.

```csharp
public long ReferenceBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.ReservedBytes'></a>

## NodeArtifactUsage\.ReservedBytes Property

Gets what its running workflows may still store\.

```csharp
public long ReservedBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.UploadBytes'></a>

## NodeArtifactUsage\.UploadBytes Property

Gets the received parts of its unfinished uploads\.

```csharp
public long UploadBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeArtifactUsage.UploadCount'></a>

## NodeArtifactUsage\.UploadCount Property

Gets the number of its unfinished uploads\.

```csharp
public int UploadCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult'></a>

## NodeClaimResult Class

The answer to a claim of a job by a machine\.

```csharp
public class NodeClaimResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeClaimResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult.NodeClaimResult(DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome,DiGi.Node.Classes.NodeJob)'></a>

## NodeClaimResult\(NodeClaimOutcome, NodeJob\) Constructor

Initializes a new instance of the [NodeClaimResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeClaimResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeClaimResult') class\.

```csharp
public NodeClaimResult(DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome outcome, DiGi.Node.Classes.NodeJob? nodeJob=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult.NodeClaimResult(DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome,DiGi.Node.Classes.NodeJob).outcome'></a>

`outcome` [NodeClaimOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeClaimOutcome')

What became of the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult.NodeClaimResult(DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome,DiGi.Node.Classes.NodeJob).nodeJob'></a>

`nodeJob` [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

The job given to the machine, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult.NodeJob'></a>

## NodeClaimResult\.NodeJob Property

Gets the job given to the machine, with its claim id, or null\.

```csharp
public DiGi.Node.Classes.NodeJob? NodeJob { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

<a name='DiGi.Node.PostgreSQL.Classes.NodeClaimResult.Outcome'></a>

## NodeClaimResult\.Outcome Property

Gets what became of the claim\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome Outcome { get; }
```

#### Property Value
[NodeClaimOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeClaimOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeClaimOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult'></a>

## NodeDisconnectResult Class

The answer to the disconnection of all machines of one account \(04 §5\.2, D104\)\.

```csharp
public class NodeDisconnectResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeDisconnectResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int,int,System.Collections.Generic.IEnumerable_System.Guid_)'></a>

## NodeDisconnectResult\(NodeTransitionOutcome, int, int, IEnumerable\<Guid\>\) Constructor

Initializes a new instance of the [NodeDisconnectResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisconnectResult') class\.

```csharp
public NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome outcome, int nodeCount=0, int jobCount=0, System.Collections.Generic.IEnumerable<System.Guid>? nodeIds=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int,int,System.Collections.Generic.IEnumerable_System.Guid_).outcome'></a>

`outcome` [NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int,int,System.Collections.Generic.IEnumerable_System.Guid_).nodeCount'></a>

`nodeCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of machines the account owned and lost\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int,int,System.Collections.Generic.IEnumerable_System.Guid_).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeDisconnectResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int,int,System.Collections.Generic.IEnumerable_System.Guid_).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The machines whose held heartbeat has to be answered at once\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.JobCount'></a>

## NodeDisconnectResult\.JobCount Property

Gets the number of jobs the disconnection ended\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeCount'></a>

## NodeDisconnectResult\.NodeCount Property

Gets the number of machines the account owned and lost: removed with their sessions, or, when another account owns them as well, only left by this account\.

```csharp
public int NodeCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.NodeIds'></a>

## NodeDisconnectResult\.NodeIds Property

Gets the machines that held a job of the account or were removed, so a caller can answer their held heartbeats at once\.

```csharp
public System.Collections.Generic.List<System.Guid> NodeIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult.Outcome'></a>

## NodeDisconnectResult\.Outcome Property

Gets what became of the request\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome { get; }
```

#### Property Value
[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult'></a>

## NodeDisputeResult Class

What marking a machine as disputed did\.

```csharp
public class NodeDisputeResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeDisputeResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.NodeDisputeResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,bool,string)'></a>

## NodeDisputeResult\(NodeTransitionOutcome, bool, string\) Constructor

Initializes a new instance of the [NodeDisputeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisputeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisputeResult') class\.

```csharp
public NodeDisputeResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome nodeTransitionOutcome, bool isOperatorOnly=false, string? machineName=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.NodeDisputeResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,bool,string).nodeTransitionOutcome'></a>

`nodeTransitionOutcome` [NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

Done when the mark was set now, Repeated when the machine was marked already and only the evidence grew\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.NodeDisputeResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,bool,string).isOperatorOnly'></a>

`isOperatorOnly` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when only the operator can clear the mark\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.NodeDisputeResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,bool,string).machineName'></a>

`machineName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the machine, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.IsOperatorOnly'></a>

## NodeDisputeResult\.IsOperatorOnly Property

Gets a value indicating whether only the operator can clear the mark, because the machine had too many of them lately\.

```csharp
public bool IsOperatorOnly { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.MachineName'></a>

## NodeDisputeResult\.MachineName Property

Gets the name of the machine, or null\.

```csharp
public string? MachineName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeDisputeResult.Outcome'></a>

## NodeDisputeResult\.Outcome Property

Gets the outcome: Done when the mark was set now, Repeated when the machine was marked already, NotFound when there is no such machine\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome { get; }
```

#### Property Value
[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails'></a>

## NodeJobClaimDetails Class

The pieces of the answer to a claim of a job \(04 §4\.1\) that the job row does not carry: the package of the job, its execution rules, the limits and the reservation of the job, the owner as the claiming machine sees it, and the capabilities of the manifest\.

Each piece is null when no row carries it.

```csharp
public class NodeJobClaimDetails
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobClaimDetails
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_)'></a>

## NodeJobClaimDetails\(NodePackageReference, PackageExecution, NodeJobLimits, NodeJobReservation, NodeJobOwner, IEnumerable\<string\>\) Constructor

Initializes a new instance of the [NodeJobClaimDetails](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails') class\.

```csharp
public NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference? package, DiGi.Node.Classes.PackageExecution? execution, DiGi.Node.Classes.NodeJobLimits? limits, DiGi.Node.Classes.NodeJobReservation? reservation, DiGi.Node.Classes.NodeJobOwner? jobOwner, System.Collections.Generic.IEnumerable<string>? capabilities);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).package'></a>

`package` [DiGi\.Node\.Classes\.NodePackageReference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagereference 'DiGi\.Node\.Classes\.NodePackageReference')

The package the job runs, or null when its row is missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).execution'></a>

`execution` [DiGi\.Node\.Classes\.PackageExecution](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packageexecution 'DiGi\.Node\.Classes\.PackageExecution')

The execution rules of the package, or null when its row is missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).limits'></a>

`limits` [DiGi\.Node\.Classes\.NodeJobLimits](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejoblimits 'DiGi\.Node\.Classes\.NodeJobLimits')

The limits of the job, or null when no row carries them\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).reservation'></a>

`reservation` [DiGi\.Node\.Classes\.NodeJobReservation](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobreservation 'DiGi\.Node\.Classes\.NodeJobReservation')

What the job reserves of the machine budget, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).jobOwner'></a>

`jobOwner` [DiGi\.Node\.Classes\.NodeJobOwner](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobowner 'DiGi\.Node\.Classes\.NodeJobOwner')

The account the job belongs to, as the claiming machine sees it, or null when the machine has no access row for that account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.NodeJobClaimDetails(DiGi.Node.Classes.NodePackageReference,DiGi.Node.Classes.PackageExecution,DiGi.Node.Classes.NodeJobLimits,DiGi.Node.Classes.NodeJobReservation,DiGi.Node.Classes.NodeJobOwner,System.Collections.Generic.IEnumerable_string_).capabilities'></a>

`capabilities` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

What the job may do, or null when the manifest declares none\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Capabilities'></a>

## NodeJobClaimDetails\.Capabilities Property

Gets what the job may do: the capabilities of the manifest\.

```csharp
public System.Collections.Generic.List<string>? Capabilities { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Execution'></a>

## NodeJobClaimDetails\.Execution Property

Gets the execution rules of the package: how often the job may run and whether it saves checkpoints\.

```csharp
public DiGi.Node.Classes.PackageExecution? Execution { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageExecution](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packageexecution 'DiGi\.Node\.Classes\.PackageExecution')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.JobOwner'></a>

## NodeJobClaimDetails\.JobOwner Property

Gets the account the job belongs to, as the claiming machine sees it: whether it owns the machine, its masked e\-mail address, and its access grant\.

```csharp
public DiGi.Node.Classes.NodeJobOwner? JobOwner { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobOwner](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobowner 'DiGi\.Node\.Classes\.NodeJobOwner')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Limits'></a>

## NodeJobClaimDetails\.Limits Property

Gets the limits of the job: its wall clock, memory, processor share and output\.

```csharp
public DiGi.Node.Classes.NodeJobLimits? Limits { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobLimits](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejoblimits 'DiGi\.Node\.Classes\.NodeJobLimits')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Package'></a>

## NodeJobClaimDetails\.Package Property

Gets the package the job runs: the SHA\-256 of the ZIP, the trust level and the entry point of the manifest\.

```csharp
public DiGi.Node.Classes.NodePackageReference? Package { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodePackageReference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackagereference 'DiGi\.Node\.Classes\.NodePackageReference')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails.Reservation'></a>

## NodeJobClaimDetails\.Reservation Property

Gets what the job reserves of the machine budget\.

```csharp
public DiGi.Node.Classes.NodeJobReservation? Reservation { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJobReservation](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobreservation 'DiGi\.Node\.Classes\.NodeJobReservation')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult'></a>

## NodeJobInsertResult Class

The answer to a request to create a job\.

```csharp
public class NodeJobInsertResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobInsertResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.NodeJobInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_,System.Nullable_System.Guid_)'></a>

## NodeJobInsertResult\(NodeInsertOutcome, Nullable\<Guid\>, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodeJobInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobInsertResult') class\.

```csharp
public NodeJobInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome outcome, System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> preferredNodeId=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.NodeJobInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_,System.Nullable_System.Guid_).outcome'></a>

`outcome` [NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')

What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.NodeJobInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_,System.Nullable_System.Guid_).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job that was added or found, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.NodeJobInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_,System.Nullable_System.Guid_).preferredNodeId'></a>

`preferredNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that got the head start of D57, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.JobId'></a>

## NodeJobInsertResult\.JobId Property

Gets the job that was added or found, or null when there is none\.

```csharp
public System.Nullable<System.Guid> JobId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.Outcome'></a>

## NodeJobInsertResult\.Outcome Property

Gets what became of the request\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome Outcome { get; }
```

#### Property Value
[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult.PreferredNodeId'></a>

## NodeJobInsertResult\.PreferredNodeId Property

Gets the machine that got the head start of D57, or null when there was none\.

```csharp
public System.Nullable<System.Guid> PreferredNodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap'></a>

## NodeJobMap Class

What the server needs to read the map file of a job \(25 §5\.2\): the declaration, the file and the inputs the file may name buildings of\.

```csharp
public class NodeJobMap
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeJobMap
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.NodeJobMap(System.Guid,DiGi.Node.Classes.PackageMap,string,System.Collections.Generic.IReadOnlyList_string_)'></a>

## NodeJobMap\(Guid, PackageMap, string, IReadOnlyList\<string\>\) Constructor

Initializes a new instance of the [NodeJobMap](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobMap 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap') class\.

```csharp
public NodeJobMap(System.Guid workflowId, DiGi.Node.Classes.PackageMap packageMap, string? sha256, System.Collections.Generic.IReadOnlyList<string> sha256s_Input);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.NodeJobMap(System.Guid,DiGi.Node.Classes.PackageMap,string,System.Collections.Generic.IReadOnlyList_string_).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow of the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.NodeJobMap(System.Guid,DiGi.Node.Classes.PackageMap,string,System.Collections.Generic.IReadOnlyList_string_).packageMap'></a>

`packageMap` [DiGi\.Node\.Classes\.PackageMap](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemap 'DiGi\.Node\.Classes\.PackageMap')

The map the signed manifest of the job's package declares\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.NodeJobMap(System.Guid,DiGi.Node.Classes.PackageMap,string,System.Collections.Generic.IReadOnlyList_string_).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The artifact of the output the map names, or null when the job gave none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.NodeJobMap(System.Guid,DiGi.Node.Classes.PackageMap,string,System.Collections.Generic.IReadOnlyList_string_).sha256s_Input'></a>

`sha256s_Input` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The artifacts of objects the job read\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.PackageMap'></a>

## NodeJobMap\.PackageMap Property

Gets the map the signed manifest declares\.

```csharp
public DiGi.Node.Classes.PackageMap PackageMap { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.PackageMap](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemap 'DiGi\.Node\.Classes\.PackageMap')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.Sha256'></a>

## NodeJobMap\.Sha256 Property

Gets the artifact of the output the map names, or null when the job gave none\.

```csharp
public string? Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.Sha256s_Input'></a>

## NodeJobMap\.Sha256s\_Input Property

Gets the artifacts of objects the job read\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Sha256s_Input { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeJobMap.WorkflowId'></a>

## NodeJobMap\.WorkflowId Property

Gets the workflow of the job\.

```csharp
public System.Guid WorkflowId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult'></a>

## NodeKeyResult Class

The key material of a machine: the key that signs its requests now, and the one that waits for its confirmation\.

The contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') deliberately carries no part of it.

```csharp
public class NodeKeyResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeKeyResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_)'></a>

## NodeKeyResult\(string, NodeKeyKind, Nullable\<DateTimeOffset\>, string, NodeKeyKind, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeKeyResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeKeyResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeKeyResult') class\.

```csharp
public NodeKeyResult(string? publicKey, DiGi.Node.Enums.NodeKeyKind keyKind, System.Nullable<System.DateTimeOffset> keyCreatedAt, string? pendingPublicKey, DiGi.Node.Enums.NodeKeyKind pendingKeyKind, System.Nullable<System.DateTimeOffset> pendingSince);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the current key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).keyKind'></a>

`keyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the current key is kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).keyCreatedAt'></a>

`keyCreatedAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the current key took over, or null when it is unknown\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).pendingPublicKey'></a>

`pendingPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the key that waits for its confirmation, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).pendingKeyKind'></a>

`pendingKeyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the waiting key is kept; [DiGi\.Node\.Enums\.NodeKeyKind\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind.undefined 'DiGi\.Node\.Enums\.NodeKeyKind\.Undefined') when there is none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.NodeKeyResult(string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_,string,DiGi.Node.Enums.NodeKeyKind,System.Nullable_System.DateTimeOffset_).pendingSince'></a>

`pendingSince` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the waiting key was set, or null when there is none\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.KeyCreatedAt'></a>

## NodeKeyResult\.KeyCreatedAt Property

Gets when the current key took over, or null when it is unknown\.

```csharp
public System.Nullable<System.DateTimeOffset> KeyCreatedAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.KeyKind'></a>

## NodeKeyResult\.KeyKind Property

Gets where the current key is kept\.

```csharp
public DiGi.Node.Enums.NodeKeyKind KeyKind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.PendingKeyKind'></a>

## NodeKeyResult\.PendingKeyKind Property

Gets where the waiting key is kept; [DiGi\.Node\.Enums\.NodeKeyKind\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind.undefined 'DiGi\.Node\.Enums\.NodeKeyKind\.Undefined') when there is none\.

```csharp
public DiGi.Node.Enums.NodeKeyKind PendingKeyKind { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.PendingPublicKey'></a>

## NodeKeyResult\.PendingPublicKey Property

Gets the public part of the key that waits for its confirmation, or null when there is none\.

```csharp
public string? PendingPublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.PendingSince'></a>

## NodeKeyResult\.PendingSince Property

Gets when the waiting key was set, or null when there is none\.

```csharp
public System.Nullable<System.DateTimeOffset> PendingSince { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeKeyResult.PublicKey'></a>

## NodeKeyResult\.PublicKey Property

Gets the public part of the current key, SPKI Base64\.

```csharp
public string? PublicKey { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob'></a>

## NodeMapJob Class

A finished job of a map, as the map route answers it\.

```csharp
public class NodeMapJob
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeMapJob
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.NodeMapJob(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.PostgreSQL.Classes.NodeJobMap)'></a>

## NodeMapJob\(Guid, NodeJobStatus, NodeJobMap\) Constructor

Initializes a new instance of the [NodeMapJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJob') class\.

```csharp
public NodeMapJob(System.Guid jobId, DiGi.Node.Enums.NodeJobStatus nodeJobStatus, DiGi.Node.PostgreSQL.Classes.NodeJobMap nodeJobMap);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.NodeMapJob(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.PostgreSQL.Classes.NodeJobMap).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.NodeMapJob(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.PostgreSQL.Classes.NodeJobMap).nodeJobStatus'></a>

`nodeJobStatus` [DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')

Its terminal status\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.NodeMapJob(System.Guid,DiGi.Node.Enums.NodeJobStatus,DiGi.Node.PostgreSQL.Classes.NodeJobMap).nodeJobMap'></a>

`nodeJobMap` [NodeJobMap](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobMap 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap')

What is needed to read its map file or its inputs\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.JobId'></a>

## NodeMapJob\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.NodeJobMap'></a>

## NodeMapJob\.NodeJobMap Property

Gets what is needed to read its map file or its inputs\.

```csharp
public DiGi.Node.PostgreSQL.Classes.NodeJobMap NodeJobMap { get; }
```

#### Property Value
[NodeJobMap](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobMap 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobMap')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJob.Status'></a>

## NodeMapJob\.Status Property

Gets its terminal status\.

```csharp
public DiGi.Node.Enums.NodeJobStatus Status { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs'></a>

## NodeMapJobs Class

The finished jobs of a workflow's maps since the last answer, with what holds for the whole workflow\.

```csharp
public class NodeMapJobs
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeMapJobs
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool)'></a>

## NodeMapJobs\(IReadOnlyList\<PackageMapValue\>, NodeMapCheck, IReadOnlyList\<NodeMapJob\>, long, bool\) Constructor

Initializes a new instance of the [NodeMapJobs](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJobs 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJobs') class\.

```csharp
public NodeMapJobs(System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.PackageMapValue> packageMapValues, DiGi.Node.Enums.NodeMapCheck nodeMapCheck, System.Collections.Generic.IReadOnlyList<DiGi.Node.PostgreSQL.Classes.NodeMapJob> nodeMapJobs, long after, bool hasMore);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool).packageMapValues'></a>

`packageMapValues` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.PackageMapValue](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemapvalue 'DiGi\.Node\.Classes\.PackageMapValue')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The values the steps of the workflow declare\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool).nodeMapCheck'></a>

`nodeMapCheck` [DiGi\.Node\.Enums\.NodeMapCheck](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodemapcheck 'DiGi\.Node\.Enums\.NodeMapCheck')

What the server has said about them\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool).nodeMapJobs'></a>

`nodeMapJobs` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeMapJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The jobs, in the order of their numbers\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool).after'></a>

`after` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number to ask with next\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.NodeMapJobs(System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageMapValue_,DiGi.Node.Enums.NodeMapCheck,System.Collections.Generic.IReadOnlyList_DiGi.Node.PostgreSQL.Classes.NodeMapJob_,long,bool).hasMore'></a>

`hasMore` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether more jobs wait than were asked for\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.After'></a>

## NodeMapJobs\.After Property

Gets the number to ask with next\.

```csharp
public long After { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.Check'></a>

## NodeMapJobs\.Check Property

Gets what the server has said about the values\.

```csharp
public DiGi.Node.Enums.NodeMapCheck Check { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeMapCheck](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodemapcheck 'DiGi\.Node\.Enums\.NodeMapCheck')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.HasMore'></a>

## NodeMapJobs\.HasMore Property

Gets a value indicating whether more jobs wait than were asked for\.

```csharp
public bool HasMore { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.Jobs'></a>

## NodeMapJobs\.Jobs Property

Gets the jobs, in the order of their numbers\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.PostgreSQL.Classes.NodeMapJob> Jobs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[NodeMapJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeMapJobs.PackageMapValues'></a>

## NodeMapJobs\.PackageMapValues Property

Gets the values the steps of the workflow declare\.

```csharp
public System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.PackageMapValue> PackageMapValues { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.PackageMapValue](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemapvalue 'DiGi\.Node\.Classes\.PackageMapValue')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter'></a>

## NodePostgreSQLConverter Class

The reads and actions of the operator routes that are not a stop of the service: the machine and job lists, the clearing of a dispute, the withdrawal of a package, the disconnection of an account and the lookup of a published package \(04, operator routes; 04 §5\.2, 06 §7\)\. The stops themselves are in the sweep half of this class\.

```csharp
public class NodePostgreSQLConverter : DiGi.PostgreSQL.Classes.PostgreSQLConverter<DiGi.Node.Classes.Node>, DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLObject, DiGi.Core.Interfaces.IObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1') → NodePostgreSQLConverter

Implements [INodePostgreSQLConverter](DiGi.Node.PostgreSQL.Interfaces.md#DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Interfaces\.INodePostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlconverter 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlobject 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject')
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData)'></a>

## NodePostgreSQLConverter\(ConnectionData\) Constructor

Initializes a new instance of the [NodePostgreSQLConverter](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Classes\.NodePostgreSQLConverter') class\.

```csharp
public NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData? connectionData);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData).connectionData'></a>

`connectionData` [DiGi\.PostgreSQL\.Classes\.ConnectionData](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.connectiondata 'DiGi\.PostgreSQL\.Classes\.ConnectionData')

The connection to `node_main`\.
### Methods

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.AbandonNodeJobAsync\(Guid, Guid, Guid, NodeJobReason, bool, NodeJobMeasures, int, CancellationToken\) Method

Records that a machine gives up a job for now or for good: at a shutdown, sleep, exit or update, or to hand it back\.

The job becomes interrupted at once, so its resume window starts without waiting for the lease. A job that may not run again and whose worker is gone expires at once. A hand-back returns a job that may run again to the queue without counting the attempt; a cancel in progress wins.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> AbandonNodeJobAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, bool workerAlive, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the machine gives it up\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the worker still exists and can go on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used so far, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AbandonNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,bool,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.AcknowledgeNodeJobCancellationAsync\(Guid, Guid, Guid, NodeJobReason, NodeJobMeasures, int, CancellationToken\) Method

Records that a machine stopped the worker of a job: the confirmation of a cancel or a hand\-back, or a cancel made at the machine\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> AcknowledgeNodeJobCancellationAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the machine stopped it when nothing asked for it, such as at the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ActiveNodeWorkflowIdsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ActiveNodeWorkflowIdsAsync\(int, CancellationToken\) Method

Gets the running workflows, the oldest first\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> ActiveNodeWorkflowIdsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ActiveNodeWorkflowIdsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ActiveNodeWorkflowIdsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The ids of the workflows, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.AdvanceNodeWorkflowAsync\(Guid, NodeWorkflowFiles, Func\<PackageManifest,NodeJobTarget,List\<Guid\>\>, Nullable\<int\>, IEnumerable\<PackageManifest\>, int, CancellationToken\) Method

Does everything a running workflow is ready for\. It may be called at any time and as often as wanted\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult> AdvanceNodeWorkflowAsync(System.Guid workflowId, DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles? nodeWorkflowFiles, System.Func<DiGi.Node.Classes.PackageManifest?,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List<System.Guid>>? func_PreferredNodeIds, System.Nullable<int> minimumWindowsBuild, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.PackageManifest>? packageManifests_ServerStep=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).nodeWorkflowFiles'></a>

`nodeWorkflowFiles` [NodeWorkflowFiles](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles')

The files of the artifacts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).func_PreferredNodeIds'></a>

`func_PreferredNodeIds` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Ranks the machines for the head start of a single job, or null for none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).packageManifests_ServerStep'></a>

`packageManifests_ServerStep` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The steps this server itself can run \(18 §7\), or null for none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.AdvanceNodeWorkflowAsync(System.Guid,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.PackageManifest_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What changed\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ApproveNodeJobAsync\(Guid, NodeUser, NodeJobTarget, Nullable\<Guid\>, PackageManifest, IReadOnlyList\<Guid\>, IReadOnlyList\<Guid\>, bool, Nullable\<int\>, int, CancellationToken\) Method

The user\\u2019s Run for a waiting job\.

```csharp
public System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,System.Nullable<System.Guid> PreferredNodeId)> ApproveNodeJobAsync(System.Guid jobId, DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, DiGi.Node.Classes.PackageManifest? packageManifest, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds, System.Collections.Generic.IReadOnlyList<System.Guid>? preferredNodeIds, bool isAlways, System.Nullable<int> minimumWindowsBuild, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The script\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines it may go to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).preferredNodeIds'></a>

`preferredNodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines with a head start\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).isAlways'></a>

`isAlways` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to allow the same from now on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that gets jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeJobAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Classes.PackageManifest,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ApproveNodePairingAsync\(NodePairing, NodeUser, string, Nullable\<Guid\>, int, CancellationToken\) Method

Approves a pairing and creates the machine it names, in one transaction, optionally replacing another machine of the account\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeApproveResult> ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing? nodePairing, DiGi.Node.Classes.NodeUser? nodeUser, string? name, System.Nullable<System.Guid> replaceNodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodePairing'></a>

`nodePairing` [DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')

The pairing row as it was read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that approves\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name the user gives the machine, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).replaceNodeId'></a>

`replaceNodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine of the caller that the new one takes the place of, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodePairingAsync(DiGi.Node.Classes.NodePairing,DiGi.Node.Classes.NodeUser,string,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeApproveResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeApproveResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeApproveResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the approval, with the id of the new machine when there is one\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ApproveNodeWorkflowAsync\(Guid, NodeUser, NodeJobTarget, Nullable\<Guid\>, IReadOnlyList\<PackageManifest\>, IReadOnlyList\<Guid\>, bool, bool, int, CancellationToken\) Method

The user\\u2019s Run for a waiting workflow\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> ApproveNodeWorkflowAsync(System.Guid workflowId, DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.PackageManifest> packageManifests, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds, bool isSharedData, bool isAlways, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).packageManifests'></a>

`packageManifests` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The scripts of its steps\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines it may go to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).isSharedData'></a>

`isSharedData` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it can write shared data\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).isAlways'></a>

`isAlways` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to allow the same from now on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ApproveNodeWorkflowAsync(System.Guid,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.PackageManifest_,System.Collections.Generic.IReadOnlyList_System.Guid_,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CancelNodeJobAsync\(Guid, int, Nullable\<Guid\>, int, CancellationToken\) Method

Cancels a job from the web: by its creator, or by an owner of the machine that holds it or that it names\.

A waiting or interrupted job ends at once. A job with a live claim is asked to stop, and ends when its machine confirms or its lease runs out; a cancel wins over a hand-back in progress.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> CancelNodeJobAsync(System.Guid jobId, int userId, System.Nullable<System.Guid> nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that cancels\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when an owner cancels a job on it; null when the creator cancels\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeJobAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CancelNodeWorkflowAsync\(Guid, int, int, CancellationToken\) Method

Cancels a workflow for its owner\.

```csharp
public System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome,DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult? NodeWorkflowAdvanceResult)> CancelNodeWorkflowAsync(System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CancelNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the workflow after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ClaimNodeJobAsync\(Guid, string, IUserDirectory, int, NodeStartupGrace, bool, int, CancellationToken\) Method

Gives one waiting job to a machine, in the fairness order of its accounts\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeClaimResult> ClaimNodeJobAsync(System.Guid nodeId, string? jobTokenHash, DiGi.Node.Interfaces.IUserDirectory? userDirectory, int minimumWindowsBuild, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace=null, bool isStepAllowed=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the job token the machine will use for this claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The directory of the accounts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The oldest Windows build that may run jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the server, or null for none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).isStepAllowed'></a>

`isStepAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

False while the disk of the artifacts is nearly full: no job of a step is given out then \(18 §4\.6\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClaimNodeJobAsync(System.Guid,string,DiGi.Node.Interfaces.IUserDirectory,int,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeClaimResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeClaimResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeClaimResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the claim, and the job when one was given\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ClearNodeDisputeAsync\(Guid, string, int, CancellationToken\) Method

Clears the dispute mark of a machine for the operator and tells its owners\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> ClearNodeDisputeAsync(System.Guid nodeId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeAsync(System.Guid,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeAsync(System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator clears the mark\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ClearNodeDisputeByOwnerAsync\(Guid, int, int, CancellationToken\) Method

Clears the dispute mark of a machine for one of its owners and tells the owners\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> ClearNodeDisputeByOwnerAsync(System.Guid nodeId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The owner who clears the mark\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CloseNodeAlarmAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CloseNodeAlarmAsync\(string, int, CancellationToken\) Method

Ends the open alarm of a key, so that it may be raised again\.

```csharp
public System.Threading.Tasks.Task<int> CloseNodeAlarmAsync(string? key, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CloseNodeAlarmAsync(string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CloseNodeAlarmAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CloseNodeAlarmAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of alarms that were ended, 0 or 1; \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CommitNodeArtifactUploadAsync\(Guid, int, Nullable\<Guid\>, NodeArtifactContentResult, string, long, Func\<bool,bool\>, NodeArtifactRole, Nullable\<Guid\>, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Makes an uploaded artifact visible: its file, its row and the reference of the account, all or none \(18 §4\.2\)\. The caller has checked the content\.

Bytes the server already holds keep their first file, unless that file is gone. The answer does not say which it was, so it tells nothing about other accounts (18 §4.3).

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult> CommitNodeArtifactUploadAsync(System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, DiGi.Node.Classes.NodeArtifactContentResult? nodeArtifactContentResult, string? storedSha256, long storedBytes, System.Func<bool,bool>? func_Place, DiGi.Node.Enums.NodeArtifactRole nodeArtifactRole, System.Nullable<System.Guid> workflowId, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that gets the reference\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeArtifactContentResult'></a>

`nodeArtifactContentResult` [DiGi\.Node\.Classes\.NodeArtifactContentResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactcontentresult 'DiGi\.Node\.Classes\.NodeArtifactContentResult')

What the check of the content found; its id must be the promised one\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).storedSha256'></a>

`storedSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the joined file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).storedBytes'></a>

`storedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the joined file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).func_Place'></a>

`func_Place` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Puts the joined file in its place\. It is told whether the artifact has a row, and then may leave a file that is there; it answers whether it placed its own\. It runs under the lock of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeArtifactRole'></a>

`nodeArtifactRole` [DiGi\.Node\.Enums\.NodeArtifactRole](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeartifactrole 'DiGi\.Node\.Enums\.NodeArtifactRole')

What the artifact is for the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow that made it, whose end decides how long it is kept, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the reference ends, or null while its workflow runs\. An existing reference is never shortened\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CommitNodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeArtifactContentResult,string,long,System.Func_bool,bool_,DiGi.Node.Enums.NodeArtifactRole,System.Nullable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactCommitResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactCommitResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactCommitResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it, with the artifact when it is visible\. An upload that was committed before gives the same answer again\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CompleteNodeServerStepAsync\(Guid, string, NodeJobReason, IReadOnlyDictionary\<string,List\<string\>\>, NodeServerStepReport, int, CancellationToken\) Method

Stores how a step ended that the server ran \(18 §7\)\. A step that failed fails its workflow\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult> CompleteNodeServerStepAsync(System.Guid workflowId, string stepId, DiGi.Node.Enums.NodeJobReason nodeJobReason, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>>? outputs, DiGi.Node.Classes.NodeServerStepReport? nodeServerStepReport=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it failed, or Undefined when it succeeded\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).outputs'></a>

`outputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each output\. Null without a reason means that the step was stopped and waits again\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).nodeServerStepReport'></a>

`nodeServerStepReport` [DiGi\.Node\.Classes\.NodeServerStepReport](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeserverstepreport 'DiGi\.Node\.Classes\.NodeServerStepReport')

What the step did with what the machines sent, or null; kept only for a step that succeeded\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CompleteNodeServerStepAsync(System.Guid,string,DiGi.Node.Enums.NodeJobReason,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,DiGi.Node.Classes.NodeServerStepReport,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The status of the workflow, or Undefined when nothing was stored\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ConfirmNodeKeyAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ConfirmNodeKeyAsync\(Guid, string, int, CancellationToken\) Method

Confirms the pending key of a machine: the new key takes over, and the sessions of the old one end at once \(05 §2\)\.

Only the pending key of this machine that has not lapsed confirms. A rotation down from a TPM to a software key is told to the owners.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> ConfirmNodeKeyAsync(System.Guid nodeId, string? pendingPublicKey, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ConfirmNodeKeyAsync(System.Guid,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that rotates its key\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ConfirmNodeKeyAsync(System.Guid,string,int,System.Threading.CancellationToken).pendingPublicKey'></a>

`pendingPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the pending key, SPKI Base64; the one the machine signed its confirmation with\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ConfirmNodeKeyAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ConfirmNodeKeyAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the pending key was confirmed, false when nothing matched \(the machine is gone, or the key is not its waiting one or its waiting has lapsed\), or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.CreateTablesAsync\(int, CancellationToken\) Method

Creates the tables and indexes where they are missing\.

```csharp
public System.Threading.Tasks.Task<bool> CreateTablesAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.CreateTablesAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the tables exist, false without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactReferencesAsync(bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteExpiredNodeArtifactReferencesAsync\(bool, int, CancellationToken\) Method

Ends the hold of accounts on artifacts whose time is over \(18 §4\.3\)\. Pinned ones stay\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<string>?> DeleteExpiredNodeArtifactReferencesAsync(bool isFull=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactReferencesAsync(bool,int,System.Threading.CancellationToken).isFull'></a>

`isFull` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to reckon every date anew, false for those only that seem to be over\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactReferencesAsync(bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactReferencesAsync(bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The ids of the artifacts an account no longer holds, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactUploadsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteExpiredNodeArtifactUploadsAsync\(int, CancellationToken\) Method

Deletes the uploads nobody finishes any more \(18 §4\.2\): unfinished ones 24 hours after their last part or as soon as their job has ended, and committed ones after 24 hours, those of a job not before it has ended\.

An `Expired` job still takes a late result (D20), so its uploads wait for the 24 hours.

```csharp
public System.Threading.Tasks.Task<int> DeleteExpiredNodeArtifactUploadsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactUploadsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeArtifactUploadsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of deleted rows; 0 without a connection\. Their files are deleted by the caller, who asks which uploads still exist\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeDataAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteExpiredNodeDataAsync\(int, CancellationToken\) Method

Deletes what is older than its retention period\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeRetentionResult?> DeleteExpiredNodeDataAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeDataAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteExpiredNodeDataAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeRetentionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeRetentionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeRetentionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What was deleted, or null when the settings could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodeArtifactsAsync\(string, IEnumerable\<string\>, Func\<string,bool\>, int, CancellationToken\) Method

Deletes the artifacts of one folder that no account holds any more, each file with its row, and files that have no row \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<int>> DeleteNodeArtifactsAsync(string? prefix, System.Collections.Generic.IEnumerable<string>? sha256s_File, System.Func<string,bool>? func_Delete, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).prefix'></a>

`prefix` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The first two digits of the ids, the name of the folder\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).sha256s_File'></a>

`sha256s_File` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of files found in the folder, to look for those without a row; or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).func_Delete'></a>

`func_Delete` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Deletes the file of an artifact and answers whether it is gone\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactsAsync(string,System.Collections.Generic.IEnumerable_string_,System.Func_string,bool_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of artifacts deleted, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodeArtifactUploadAsync\(Guid, int, CancellationToken\) Method

Deletes an unfinished upload whose content was refused\. Its files are deleted by the caller\.

```csharp
public System.Threading.Tasks.Task<bool> DeleteNodeArtifactUploadAsync(System.Guid uploadId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(System.Guid,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload, which the caller has checked to be its own\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeArtifactUploadAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was deleted; false when it is gone or committed, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodeJobAsync\(Guid, int, int, CancellationToken\) Method

Deletes an ended job of an account, that is not part of a workflow\. It cannot be undone\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DeleteNodeJobAsync(System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that started it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it; see [DeleteNodeJobAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DeleteNodeJobAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DeleteNodeJobAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, int, int, System\.Threading\.CancellationToken\)')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodePairingAsync\(string, int, CancellationToken\) Method

Removes one pairing request, once it is answered or no longer wanted\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> DeleteNodePairingAsync(string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingAsync(string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the row was removed, false when there was none, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingsAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodePairingsAsync\(Guid, int, CancellationToken\) Method

Removes every pairing request that waits for a machine, once the machine has its first session\. It runs at the first session of a machine\.

```csharp
public System.Threading.Tasks.Task<int> DeleteNodePairingsAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingsAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine created for these pairings\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingsAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodePairingsAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows removed, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeRunSetupAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodeRunSetupAsync\(Guid, int, int, CancellationToken\) Method

Deletes a saved setup of an account\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> DeleteNodeRunSetupAsync(System.Guid id, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeRunSetupAsync(System.Guid,int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeRunSetupAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeRunSetupAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeRunSetupAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was deleted, false when the account has no such setup, null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DeleteNodeWorkflowAsync\(Guid, int, int, CancellationToken\) Method

Deletes an ended workflow of an account with its steps and jobs\. It cannot be undone\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DeleteNodeWorkflowAsync(System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that started it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DeleteNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it; see [DeleteNodeWorkflowAsync\(this NpgsqlConnection, Guid, int, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DeleteNodeWorkflowAsync(thisNpgsql.NpgsqlConnection,System.Guid,int,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DeleteNodeWorkflowAsync\(this Npgsql\.NpgsqlConnection, System\.Guid, int, int, System\.Threading\.CancellationToken\)')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DenyNodeJobAsync\(Guid, int, int, CancellationToken\) Method

The user\\u2019s Deny for a waiting job\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> DenyNodeJobAsync(System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeJobAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DenyNodeWorkflowAsync\(Guid, int, int, CancellationToken\) Method

The user\\u2019s Deny for a waiting workflow\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeAiOutcome> DenyNodeWorkflowAsync(System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DenyNodeWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DisableNodePackageAsync\(Guid, string, int, CancellationToken\) Method

Withdraws a package for the operator; its running jobs finish\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome> DisableNodePackageAsync(System.Guid packageId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator withdraws it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableOutdatedNodePackagesAsync(System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DisableOutdatedNodePackagesAsync\(Nullable\<int\>, int, CancellationToken\) Method

Disables the scripts that may no longer be queued\. See [DisableOutdatedNodePackagesAsync\(this NpgsqlConnection, Nullable&lt;int&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.DisableOutdatedNodePackagesAsync(thisNpgsql.NpgsqlConnection,System.Nullable_int_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.DisableOutdatedNodePackagesAsync\(this Npgsql\.NpgsqlConnection, System\.Nullable\<int\>, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> DisableOutdatedNodePackagesAsync(System.Nullable<int> solverVersion, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableOutdatedNodePackagesAsync(System.Nullable_int_,int,System.Threading.CancellationToken).solverVersion'></a>

`solverVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The solver version of the server, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableOutdatedNodePackagesAsync(System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisableOutdatedNodePackagesAsync(System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.DisconnectNodeAccountAsync\(NodeUser, string, int, CancellationToken\) Method

"Disconnect all machines of this account": ends its jobs, removes its machines and tells it once\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult> DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser? nodeUser, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account to disconnect\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator does it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.DisconnectNodeAccountAsync(DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeDisconnectResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisconnectResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisconnectResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, the numbers of machines and jobs it ended, and the machines to wake\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ExistingNodeArtifactUploadIdsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ExistingNodeArtifactUploadIdsAsync\(IEnumerable\<Guid\>, int, CancellationToken\) Method

Gets which of the given uploads still exist unfinished, so the folders of the others can be deleted\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<System.Guid>?> ExistingNodeArtifactUploadIdsAsync(System.Collections.Generic.IEnumerable<System.Guid>? uploadIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ExistingNodeArtifactUploadIdsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).uploadIds'></a>

`uploadIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The uploads\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ExistingNodeArtifactUploadIdsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ExistingNodeArtifactUploadIdsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The unfinished ones among them, or null without a connection; the caller then deletes nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.FailNodeJobAsync\(Guid, Guid, Guid, NodeJobReason, string, string, string, NodeJobMeasures, int, CancellationToken\) Method

Marks a job as failed, with the type and message of its error\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> FailNodeJobAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, DiGi.Node.Enums.NodeJobReason nodeJobReason, string? errorType, string? errorMessage, string? activityJson, DiGi.Node.Classes.NodeJobMeasures? nodeJobMeasures, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it failed, such as a crash or a time limit, or Undefined for an error of the script\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).errorType'></a>

`errorType` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the error, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).errorMessage'></a>

`errorMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message, at most 4,000 characters are kept, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).activityJson'></a>

`activityJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job read and wrote through the broker, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).nodeJobMeasures'></a>

`nodeJobMeasures` [DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')

What the job used, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.FailNodeJobAsync(System.Guid,System.Guid,System.Guid,DiGi.Node.Enums.NodeJobReason,string,string,string,DiGi.Node.Classes.NodeJobMeasures,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.HandBackNodeJobAsync\(Nullable\<Guid\>, Guid, int, int, CancellationToken\) Method

Asks a machine to give a job back to the queue, on the word of one of its owners on the web\. Only a job that may run again, and that holds a part of the machine, can be handed back\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> HandBackNodeJobAsync(System.Nullable<System.Guid> nodeId, System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that holds the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The owner who asks\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HandBackNodeJobAsync(System.Nullable_System.Guid_,System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.HasClaimableNodeJobAsync\(Guid, Nullable\<int\>, bool, int, CancellationToken\) Method

Gets the answer whether the machine could claim a job right now: the `jobAvailable` of the heartbeat \(04 §3\), an EXISTS form of the job selection of the claim \(05 §4\) in `DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync`, which documents the conditions it copies from the claim and those it cannot reproduce\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> HasClaimableNodeJobAsync(System.Guid nodeId, System.Nullable<int> minimumWindowsBuild, bool isStepAllowed=true, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that may run jobs, or null for no minimum\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken).isStepAllowed'></a>

`isStepAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

False while the disk of the artifacts is nearly full: no job of a step is given out then \(18 §4\.6\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasClaimableNodeJobAsync(System.Guid,System.Nullable_int_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a job could be claimed now, false when none could \(a machine that is gone or not ready included\); null when the answer is unknown: the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.HasNodeEventSubjectAsync\(int, Nullable\<Guid\>, Nullable\<Guid\>, int, CancellationToken\) Method

Says whether an account knows the machine and the job a feed is filtered by\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> HasNodeEventSubjectAsync(int userId, System.Nullable<System.Guid> nodeId, System.Nullable<System.Guid> jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeEventSubjectAsync(int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when every id given is known to the account, false when one is not; null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.HasNodeJobClaimAsync\(Guid, Guid, Guid, int, CancellationToken\) Method

Says whether a machine made the given claim of a job, so a lost lease is told from somebody else's job\.

```csharp
public System.Threading.Tasks.Task<bool> HasNodeJobClaimAsync(System.Guid jobId, System.Guid nodeId, System.Guid claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeJobClaimAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the history of the job holds that claim of that machine; false when not, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.HasNodeWorkflowMapQuotaAsync\(Guid, string, long, int, CancellationToken\) Method

Tells whether the account can still store what the steps that map over an output will reserve, before the elements of that output are made \(18 §4\.3\)\.

It refuses only what [ExpandNodeWorkflowStepAsync\(this NpgsqlConnection, NodeWorkflowRun, NodeWorkflowStep, NodePackage, NodeWorkflowFiles, List&lt;NodeSettingResult&gt;, Func&lt;PackageManifest,NodeJobTarget,List&lt;Guid&gt;&gt;, Nullable&lt;int&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.ExpandNodeWorkflowStepAsync(thisNpgsql.NpgsqlConnection,DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,DiGi.Node.Classes.NodeWorkflowStep,DiGi.Node.Classes.NodePackage,DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles,System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,System.Func_DiGi.Node.Classes.PackageManifest,DiGi.Node.Enums.NodeJobTarget,System.Collections.Generic.List_System.Guid__,System.Nullable_int_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.ExpandNodeWorkflowStepAsync\(this Npgsql\.NpgsqlConnection, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun, DiGi\.Node\.Classes\.NodeWorkflowStep, DiGi\.Node\.Classes\.NodePackage, DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles, System\.Collections\.Generic\.List\<DiGi\.Node\.Classes\.NodeSettingResult\>, System\.Func\<DiGi\.Node\.Classes\.PackageManifest,DiGi\.Node\.Enums\.NodeJobTarget,System\.Collections\.Generic\.List\<System\.Guid\>\>, System\.Nullable\<int\>, int, System\.Threading\.CancellationToken\)') would refuse too: every result of the same package that the account has may be taken over and needs no space, so all of them are subtracted. That method decides in the end.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> HasNodeWorkflowMapQuotaAsync(System.Guid workflowId, string? binding, long elementCount, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken).binding'></a>

`binding` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The output, as a map names it: `step.output`\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken).elementCount'></a>

`elementCount` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of elements the output will have\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.HasNodeWorkflowMapQuotaAsync(System.Guid,string,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
False when it does not fit; true when it does or when nothing maps over the output; null when it could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeArtifactUploadAsync\(NodeArtifactUpload, long, bool, int, CancellationToken\) Method

Starts an upload of an artifact, while the account has room for it \(18 §4\.2, §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome> InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload? nodeArtifactUpload, long quotaBytes, bool isReserved=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).nodeArtifactUpload'></a>

`nodeArtifactUpload` [NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')

The upload; its parts are not read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).quotaBytes'></a>

`quotaBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

What the account may have stored \(`artifacts.quotaGB`\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).isReserved'></a>

`isReserved` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeArtifactUploadAsync(DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload,long,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeAsync(DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeAsync\(Node, string, int, CancellationToken\) Method

Adds a paired machine with the accepted owner row of the account that paired it, and tells that account\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodeAsync(DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeAsync(DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine: its id, account, kind of key and name\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeAsync(DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of its key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeAsync(DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeAsync(DiGi.Node.Classes.Node,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request: added, the key or the id already known, the account at its machine limit, or the settings unreadable\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeCancelRequestEventAsync\(Nullable\<Guid\>, Nullable\<Guid\>, string, int, CancellationToken\) Method

Tells the user once that a token wanted to cancel\.

```csharp
public System.Threading.Tasks.Task<bool> InsertNodeCancelRequestEventAsync(System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> workflowId, string? tokenName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeCancelRequestEventAsync(System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeEventAsync\(NodeUser, NodeEventType, NodeEventSeverity, NodeEventActor, JsonObject, int, CancellationToken\) Method

Records one event for one account\. It is called outside a transaction, on its own connection\.

```csharp
public System.Threading.Tasks.Task<bool> InsertNodeEventAsync(DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, System.Text.Json.Nodes.JsonObject? data, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The values of the message: names, counts and reasons, never a secret, an input or a result; or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeEventAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the event was written\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeJobAsync\(NodeJob, NodeJobCreator, IReadOnlyList\<Guid\>, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<int\>, NodeAiRun, int, CancellationToken\) Method

Creates a queued job and tells its creator\.

A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits `jobs.maxActive` and `jobs.maxPerHour` of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult> InsertNodeJobAsync(DiGi.Node.Classes.NodeJob? nodeJob, DiGi.Node.Enums.NodeJobCreator nodeJobCreator, System.Collections.Generic.IReadOnlyList<System.Guid>? preferredNodeIds, System.Nullable<System.Guid> accessTokenId, System.Nullable<System.Guid> resumeFromJobId=null, System.Nullable<int> minimumWindowsBuild=null, DiGi.Node.PostgreSQL.Classes.NodeAiRun? nodeAiRun=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeJob'></a>

`nodeJob` [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

The job: id, account, package, target, machine, request id, input and raised memory limit\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

Who asked for the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).preferredNodeIds'></a>

`preferredNodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The available machines in the server's ranking, the best first; the first that can claim the job gets the head start\. Null or empty for no head start\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The token that asked for the job, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).resumeFromJobId'></a>

`resumeFromJobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job "Run again" continues from, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).minimumWindowsBuild'></a>

`minimumWindowsBuild` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The oldest Windows build that gets jobs, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run as the AI permissions need it, required when a model asks and refused when the user does, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobAsync(DiGi.Node.Classes.NodeJob,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyList_System.Guid_,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_int_,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeJobEventAsync\(IEnumerable\<Guid\>, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\) Method

Records one event about each job for its creator\. See [InsertNodeJobEventAsync\(this NpgsqlConnection, IEnumerable&lt;Guid&gt;, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.InsertNodeJobEventAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.InsertNodeJobEventAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<System\.Guid\>, DiGi\.Node\.Enums\.NodeEventType, DiGi\.Node\.Enums\.NodeEventSeverity, DiGi\.Node\.Enums\.NodeEventActor, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable<System.Guid>? jobIds, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).jobIds'></a>

`jobIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeJobEventAsync(System.Collections.Generic.IEnumerable_System.Guid_,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeLongWaitingJobEventsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeLongWaitingJobEventsAsync\(int, CancellationToken\) Method

Tells the creator of each job that waited almost too long\. See [InsertNodeLongWaitingJobEventsAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.InsertNodeLongWaitingJobEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.InsertNodeLongWaitingJobEventsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> InsertNodeLongWaitingJobEventsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeLongWaitingJobEventsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeLongWaitingJobEventsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeMachineTimelyEventsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeMachineTimelyEventsAsync\(int, CancellationToken\) Method

Writes the events that only time causes for a machine\. See [InsertNodeMachineTimelyEventsAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.InsertNodeMachineTimelyEventsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.InsertNodeMachineTimelyEventsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> InsertNodeMachineTimelyEventsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeMachineTimelyEventsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeMachineTimelyEventsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeOwnerEventAsync\(Guid, NodeEventType, NodeEventSeverity, NodeEventActor, int, CancellationToken\) Method

Records one event about a machine for each of its active owners, with the name of the machine\. It is called outside a transaction, on its own connection\.

```csharp
public System.Threading.Tasks.Task<int> InsertNodeOwnerEventAsync(System.Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeOwnerEventAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events written, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodePackageAsync\(Guid, PackageManifest, string, byte\[\], NodeSignatureAlgorithm, byte\[\], string, NodeUser, NodePackageCreator, string, byte\[\], int, CancellationToken\) Method

Adds a package, with the columns the claim filters on taken from its manifest\. The signature is stored as given; checking it is the caller's duty\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodePackageAsync(System.Guid id, DiGi.Node.Classes.PackageManifest? packageManifest, string? sha256, byte[]? signature, DiGi.Node.Enums.NodeSignatureAlgorithm nodeSignatureAlgorithm, byte[]? content, string? contentPath, DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodePackageCreator nodePackageCreator, string? source, byte[]? manifestBytes=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).packageManifest'></a>

`packageManifest` [DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')

The manifest\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the ZIP, the content address\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).signature'></a>

`signature` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The signature over the canonical manifest bytes\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodeSignatureAlgorithm'></a>

`nodeSignatureAlgorithm` [DiGi\.Node\.Enums\.NodeSignatureAlgorithm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesignaturealgorithm 'DiGi\.Node\.Enums\.NodeSignatureAlgorithm')

The algorithm of the signature\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).content'></a>

`content` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The ZIP, or null when it is stored as a file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).contentPath'></a>

`contentPath` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The file of the ZIP in the package store, or null when the ZIP is stored here\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that owns a user package, or null for a system package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).nodePackageCreator'></a>

`nodePackageCreator` [DiGi\.Node\.Enums\.NodePackageCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepackagecreator 'DiGi\.Node\.Enums\.NodePackageCreator')

Who created the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).source'></a>

`source` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The C\# source of a user package, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).manifestBytes'></a>

`manifestBytes` [System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The manifest bytes exactly as received, which the manifest route serves \(D6\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePackageAsync(System.Guid,DiGi.Node.Classes.PackageManifest,string,byte[],DiGi.Node.Enums.NodeSignatureAlgorithm,byte[],string,DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePackageCreator,string,byte[],int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request: added, the same content already stored, the name and version taken, or an incomplete request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePairingAsync(DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodePairingAsync\(NodePairing, int, CancellationToken\) Method

Adds a pairing request: the codes, the reported machine with its hardware, and its public key\. No event is recorded here; the approval tells the account\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> InsertNodePairingAsync(DiGi.Node.Classes.NodePairing? nodePairing, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePairingAsync(DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).nodePairing'></a>

`nodePairing` [DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')

The pairing request: codes, machine, hardware, public key and expiry\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePairingAsync(DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodePairingAsync(DiGi.Node.Classes.NodePairing,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the row was added, false when the input is invalid or the device code is already known, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeResultsKeptPrivateEventAsync\(Guid, string, int, CancellationToken\) Method

Tells the account of a workflow that its results were kept as its own output and not written to the shared table \(17 §3\)\.

```csharp
public System.Threading.Tasks.Task<int> InsertNodeResultsKeptPrivateEventAsync(System.Guid workflowId, string why, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(System.Guid,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(System.Guid,string,int,System.Threading.CancellationToken).why'></a>

`why` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

`SharedDataWriter` or `SolverVersion`\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeResultsKeptPrivateEventAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events stored, or \-1 when it could not be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeRunSetupAsync\(NodeRunSetup, int, long, int, CancellationToken\) Method

Stores a new saved setup of an account\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup nodeRunSetup, int userId, long countMax, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).nodeRunSetup'></a>

`nodeRunSetup` [DiGi\.Node\.Classes\.NodeRunSetup](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetup 'DiGi\.Node\.Classes\.NodeRunSetup')

The setup\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).countMax'></a>

`countMax` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The most setups an account may hold\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened; [Unavailable](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Unavailable') without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeSessionAsync\(string, Guid, string, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Adds a session of a machine: the hash of the session token, the machine, and the hash of the public key that signs its requests\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> InsertNodeSessionAsync(string? tokenHash, System.Guid nodeId, string? keyPublicHash, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the session token the machine will carry\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine the session belongs to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).keyPublicHash'></a>

`keyPublicHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the public key that signed the session\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the session stops being valid\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeSessionAsync(string,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the session was added, false when the token is already known, or null when the input is invalid, without a connection, or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.InsertNodeWorkflowAsync\(NodeWorkflowRun, long, NodeAiRun, int, CancellationToken\) Method

Stores a new workflow with its steps, all waiting\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult> InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun? nodeWorkflowRun, long reservedBytes, DiGi.Node.PostgreSQL.Classes.NodeAiRun? nodeAiRun=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeWorkflowRun'></a>

`nodeWorkflowRun` [NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun')

The run\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).reservedBytes'></a>

`reservedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The storage to reserve for its outputs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).nodeAiRun'></a>

`nodeAiRun` [NodeAiRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAiRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAiRun')

The run as the AI permissions need it, required when a model asks and refused when the user does, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.InsertNodeWorkflowAsync(DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun,long,DiGi.Node.PostgreSQL.Classes.NodeAiRun,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened, and the workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeAiPausedAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeAiPausedAsync\(int, int, CancellationToken\) Method

Says whether all AI models of an account are paused\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeAiPausedAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeAiPausedAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeAiPausedAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeAiPausedAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeJobOfWorkflowAsync\(Guid, int, int, CancellationToken\) Method

Whether a job of an account is a step of a workflow\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeJobOfWorkflowAsync(System.Guid jobId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True or false, or null when the account has no such job or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeRemovedFromOwnerAsync\(Guid, int, int, CancellationToken\) Method

Says whether the account owned the machine until its removal, as `DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync` documents it\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeRemovedFromOwnerAsync(System.Guid nodeId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the removal of the machine ended the owner grant of the account, false otherwise, or null when it could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeServiceStoppedAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeServiceStoppedAsync\(int, CancellationToken\) Method

Gets the answer whether the operator has stopped the whole service\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeServiceStoppedAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeServiceStoppedAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeServiceStoppedAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True or false, or null when it could not be read or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowActiveAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeWorkflowActiveAsync\(Guid, int, CancellationToken\) Method

Tells whether the server may go on with a step of a workflow: the workflow has not ended and not everything is stopped\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> IsNodeWorkflowActiveAsync(System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowActiveAsync(System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowActiveAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowActiveAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer, or null when it is not known\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowSharedDataAllowedAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.IsNodeWorkflowSharedDataAllowedAsync\(Guid, int, CancellationToken\) Method

Says whether a workflow may write shared data as far as the AI permissions go\.

```csharp
public System.Threading.Tasks.Task<bool> IsNodeWorkflowSharedDataAllowedAsync(System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowSharedDataAllowedAsync(System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowSharedDataAllowedAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.IsNodeWorkflowSharedDataAllowedAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.LapseNodePendingKeysAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.LapseNodePendingKeysAsync\(int, CancellationToken\) Method

Clears the pending key of every machine whose waiting has lapsed \(04 §2\.1 rule 6\)\. No event is recorded\.

```csharp
public System.Threading.Tasks.Task<int> LapseNodePendingKeysAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.LapseNodePendingKeysAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.LapseNodePendingKeysAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of machines whose pending key was cleared, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.MarkNodeEventsReadAsync\(int, IEnumerable\<Guid\>, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Marks events of an account as read, by their ids or up to a time; an id that is not the account's is ignored\.

```csharp
public System.Threading.Tasks.Task<int> MarkNodeEventsReadAsync(int userId, System.Collections.Generic.IEnumerable<System.Guid>? ids, System.Nullable<System.DateTimeOffset> upTo, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that reads\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the events to mark, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).upTo'></a>

`upTo` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time up to which every event of the account is marked, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.MarkNodeEventsReadAsync(int,System.Collections.Generic.IEnumerable_System.Guid_,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of events that were marked; \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAccessSerialAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAccessSerialAsync\(Guid, int, CancellationToken\) Method

Gets the serial of the access grants of the machine \(04 §3\): the microseconds since the epoch of the newest change of any grant of the machine, revoked ones included, so a revocation counts\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<long>> NodeAccessSerialAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAccessSerialAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAccessSerialAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAccessSerialAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The serial, 0 when no grant was written yet; null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAdminJobsAsync\(Nullable\<NodeJobStatus\>, Nullable\<Guid\>, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads the jobs of every account for the operator, newest first\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminJob>?> NodeAdminJobsAsync(System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus=null, System.Nullable<System.Guid> nodeId=null, int count=100, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs that read as this status, or null for any\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only jobs of this machine, or null for any\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of jobs to return\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminJobsAsync(System.Nullable_DiGi.Node.Enums.NodeJobStatus_,System.Nullable_System.Guid_,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminjob 'DiGi\.Node\.Classes\.NodeAdminJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminMachineResultsAsync(System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAdminMachineResultsAsync\(Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads every machine that was not removed, for the operator\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult>?> NodeAdminMachineResultsAsync(System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminMachineResultsAsync(System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminMachineResultsAsync(System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminMachineResultsAsync(System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeAdminMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAdminMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAdminMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machines, the oldest first; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminPackagesAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAdminPackagesAsync\(int, CancellationToken\) Method

Reads every package for the operator, the withdrawn ones too, without its content\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminPackage>?> NodeAdminPackagesAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminPackagesAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminPackagesAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminPackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminpackage 'DiGi\.Node\.Classes\.NodeAdminPackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages ordered by name, the newest first; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAdminWorkflowsAsync\(Nullable\<NodeWorkflowStatus\>, Nullable\<Guid\>, int, int, CancellationToken\) Method

Reads the workflows of every account for the operator, newest first\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAdminWorkflow>?> NodeAdminWorkflowsAsync(System.Nullable<DiGi.Node.Enums.NodeWorkflowStatus> nodeWorkflowStatus=null, System.Nullable<System.Guid> nodeId=null, int count=100, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only workflows in this status, or null for any\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

Only workflows of this machine, or null for any\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of workflows to return\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAdminWorkflowsAsync(System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,System.Nullable_System.Guid_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAdminWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeadminworkflow 'DiGi\.Node\.Classes\.NodeAdminWorkflow')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflows; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiJobCountsAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAiJobCountsAsync\(int, int, CancellationToken\) Method

Counts the queued and the running jobs and workflows AI models started\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<(int Queued,int Running)>> NodeAiJobCountsAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiJobCountsAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiJobCountsAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiJobCountsAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAiPermissionAsync\(int, NodePermissionSubject, Nullable\<Guid\>, int, CancellationToken\) Method

Reads the permissions of one AI subject\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<(DiGi.Node.Classes.NodePermissionSettings? Settings,System.Nullable<System.DateTimeOffset> UpdatedAt)>> NodeAiPermissionAsync(int userId, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAiPermissionAsync(int,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAlarmsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAlarmsAsync\(int, CancellationToken\) Method

Reads the alarms of the operator: the open ones and those that were over within the last 90 days\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeAlarm>?> NodeAlarmsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAlarmsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAlarmsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeAlarm](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodealarm 'DiGi\.Node\.Classes\.NodeAlarm')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The alarms, the newest raised first; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactBytesAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactBytesAsync\(int, CancellationToken\) Method

Gets the size of all stored artifacts and unfinished uploads of all accounts together \(18 §4\.6\)\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<long>> NodeArtifactBytesAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactBytesAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactBytesAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The size in bytes, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactFileAsync(string,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactFileAsync\(string, int, int, CancellationToken\) Method

Gets an artifact an account may download: one it has a reference of its own for \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactFile?> NodeArtifactFileAsync(string? sha256, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactFileAsync(string,int,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactFileAsync(string,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactFileAsync(string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactFileAsync(string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactFile](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactFile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when the account has no reference for it or its time is over, whether or not the artifact exists; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactItemsAsync(int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactItemsAsync\(int, IEnumerable\<string\>, int, CancellationToken\) Method

Reads what a workflow must know of artifacts the account has a reference for\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<string,DiGi.Node.PostgreSQL.Classes.NodeArtifactItem>?> NodeArtifactItemsAsync(int userId, System.Collections.Generic.IEnumerable<string>? sha256s, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactItemsAsync(int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactItemsAsync(int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).sha256s'></a>

`sha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The ids of the artifacts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactItemsAsync(int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactItemsAsync(int,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[NodeArtifactItem](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactItem 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactItem')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifacts found, by their ids, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactJobAsync\(Guid, string, bool, int, CancellationToken\) Method

Gets the job a token acts for at the artifact routes \(04 §4\.2\)\.

A job token counts only while the job is claimed or running, its lease is alive and its creator has access to the machine. A delivery token counts where it is allowed, for the claim it was issued to.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactJob?> NodeArtifactJobAsync(System.Guid jobId, string? tokenHash, bool isDeliveryAllowed, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job of the route\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken).isDeliveryAllowed'></a>

`isDeliveryAllowed` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether a delivery token counts too, as for an upload\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactJobAsync(System.Guid,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactJob](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactJob 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The job, or null when the token does not count for it or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactResultAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactResultAsync\(string, int, CancellationToken\) Method

Gets what is known of a stored artifact\. It does not ask whose it is, so the caller has checked that before\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeArtifactResult?> NodeArtifactResultAsync(string? sha256, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactResultAsync(string,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactResultAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactResultAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeArtifactResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeartifactresult 'DiGi\.Node\.Classes\.NodeArtifactResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when it is not stored or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeArtifactUploadAsync\(Guid, int, Nullable\<Guid\>, int, CancellationToken\) Method

Gets an upload of an account, or of one claim of a job\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload?> NodeArtifactUploadAsync(System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it must be, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeArtifactUploadAsync(System.Guid,int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactUpload](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactUpload 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactUpload')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The upload, or null when it does not exist for the account and the claim, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeAsync\(Guid, int, CancellationToken\) Method

Gets the contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') of the machine with the given identifier from `SELECT * FROM node.node`\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.Node?> NodeAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The contract of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeCancelSubjectAsync\(Guid, int, bool, int, CancellationToken\) Method

Reads who created a job or a workflow of the account, for the rules of a cancel\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<(DiGi.Node.Enums.NodeJobCreator CreatedBy,System.Nullable<System.Guid> AccessTokenId,string? PackageName,DiGi.Node.Enums.PackageTrust PackageTrust,System.Nullable<System.Guid> NodeId)>> NodeCancelSubjectAsync(System.Guid id, int userId, bool isWorkflow, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job or the workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).isWorkflow'></a>

`isWorkflow` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is a workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeCancelSubjectAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSerialAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeEventSerialAsync\(Guid, int, CancellationToken\) Method

Gets the serial of the events about the machine \(04 §3\): the microseconds since the epoch of the newest event, a number that only grows as events are written, so the tray refetches them when the server's is higher\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<long>> NodeEventSerialAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSerialAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSerialAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSerialAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The serial, 0 when no event was written yet; null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSummaryAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeEventSummaryAsync\(int, int, CancellationToken\) Method

Reads what the bell of an account shows: the events that wait, whether one pins the bell and whether the page should keep asking\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventSummaryResult?> NodeEventSummaryAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSummaryAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSummaryAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeEventSummaryAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventSummaryResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsummaryresult 'DiGi\.Node\.Classes\.NodeEventSummaryResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The summary; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobArtifactFileAsync(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobArtifactFileAsync\(string, Guid, int, CancellationToken\) Method

Gets an input artifact of a job, which is all a job token may download \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeArtifactFile?> NodeJobArtifactFileAsync(string? sha256, System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobArtifactFileAsync(string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobArtifactFileAsync(string,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job of the token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobArtifactFileAsync(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobArtifactFileAsync(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactFile](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactFile 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactFile')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifact, or null when it is no input of the job, whether or not it exists; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobAsync\(Guid, int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Gets the job of the account from `node.job`; an account reads only its own jobs\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJob?> NodeJobAsync(System.Guid jobId, int userId, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that owns the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobAsync(System.Guid,int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob'), or null when there is none, when the account does not own it, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobByDeliveryTokenAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobByDeliveryTokenAsync\(string, int, CancellationToken\) Method

Gets the job a live delivery token belongs to \(the token of D20, 04 §4\.2\)\.

The hash matches the row, the result of the claim the token was issued under would still be taken, and the token has not expired.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJob?> NodeJobByDeliveryTokenAsync(string? deliveryTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobByDeliveryTokenAsync(string,int,System.Threading.CancellationToken).deliveryTokenHash'></a>

`deliveryTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the delivery token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobByDeliveryTokenAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobByDeliveryTokenAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The job the token belongs to, or null when the token is unknown, expired or no longer bound to the claim of the job, when the hash is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobCancellationsAsync(System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobCancellationsAsync\(Guid, IEnumerable\<NodeHeldJob\>, int, CancellationToken\) Method

Gets the jobs the machine must stop \(04 §3, §5\.1\), as `DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync` documents them\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeJobCancellation>?> NodeJobCancellationsAsync(System.Guid nodeId, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeHeldJob>? nodeHeldJobs=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobCancellationsAsync(System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobCancellationsAsync(System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).nodeHeldJobs'></a>

`nodeHeldJobs` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeHeldJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeheldjob 'DiGi\.Node\.Classes\.NodeHeldJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The jobs the machine says it holds, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobCancellationsAsync(System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobCancellationsAsync(System.Guid,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeHeldJob_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJobCancellation](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobcancellation 'DiGi\.Node\.Classes\.NodeJobCancellation')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs to stop with their reasons; an empty list when there is none, or null when the table is missing or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimDetailsAsync(System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobClaimDetailsAsync\(Guid, Guid, int, CancellationToken\) Method

Gets the pieces of the answer to a claim of a job \(04 §4\.1\) that the row of `node.job` does not carry, for the machine that holds the claim\.

They are the package of the job, its execution rules, the limits and the reservation of the job, the job owner as the claiming machine sees it, and the capabilities of the manifest. A piece no row carries is null; the SHA-256 of the manifest and a per-job processor cap are never filled, because no row stores them.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails?> NodeJobClaimDetailsAsync(System.Guid jobId, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimDetailsAsync(System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job the machine claimed\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimDetailsAsync(System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim; its access row gives the owner\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimDetailsAsync(System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimDetailsAsync(System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeJobClaimDetails](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeJobClaimDetails 'DiGi\.Node\.PostgreSQL\.Classes\.NodeJobClaimDetails')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The details of the claim answer, or null when there is no such job, when an identifier is empty, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimNodeIdAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobClaimNodeIdAsync\(Guid, int, CancellationToken\) Method

Gets the machine whose live claim holds a job now \(04 §4\.3\): null for a terminal or unclaimed job, which is a state conflict for the caller instead of someone else's resource\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobClaimNodeIdAsync(System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimNodeIdAsync(System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimNodeIdAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobClaimNodeIdAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine that holds the live claim, or null when the job is terminal or has no claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobIdByRequestIdAsync(int,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobIdByRequestIdAsync\(int, Guid, int, CancellationToken\) Method

Reads the id of the job an account already created with a request id, so a repeated request answers with the job it started instead of starting another one\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobIdByRequestIdAsync(int userId, System.Guid requestId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobIdByRequestIdAsync(int,System.Guid,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that created the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobIdByRequestIdAsync(int,System.Guid,int,System.Threading.CancellationToken).requestId'></a>

`requestId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The request id the account sent\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobIdByRequestIdAsync(int,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobIdByRequestIdAsync(int,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the job, or null when no job of the account carries the request id, when the request id is empty, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobLogLinesAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobLogLinesAsync\(Guid, int, int, CancellationToken\) Method

Reads the last log lines of a job, oldest first\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<string>?> NodeJobLogLinesAsync(System.Guid jobId, int count=200, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobLogLinesAsync(System.Guid,int,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job whose log lines are read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobLogLinesAsync(System.Guid,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of log lines to read, at least 1\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobLogLinesAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobLogLinesAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The log lines, oldest first, or an empty list when the job is empty, when the input is unusable, when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobMeasuresAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobMeasuresAsync\(Guid, int, CancellationToken\) Method

Reads what the last ended claim of a job really used \(25 §1\)\. The caller has checked that the job is the account's own\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeJobMeasures?> NodeJobMeasuresAsync(System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobMeasuresAsync(System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobMeasuresAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobMeasuresAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeJobMeasures](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejobmeasures 'DiGi\.Node\.Classes\.NodeJobMeasures')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The measures, or null when no claim reported one or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobsAsync\(int, int, Nullable\<DateTimeOffset\>, Nullable\<NodeJobStatus\>, bool, int, CancellationToken\) Method

Gets the jobs of one account, newest first, without their input, checkpoint and result\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(int userId, int count=100, System.Nullable<System.DateTimeOffset> graceEndsAt=null, System.Nullable<DiGi.Node.Enums.NodeJobStatus> nodeJobStatus=null, bool isStandalone=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of jobs to read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the grace after a start of the server, before which no claim reads as interrupted, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).nodeJobStatus'></a>

`nodeJobStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeJobStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobstatus 'DiGi\.Node\.Enums\.NodeJobStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The status to keep, as it reads now; null keeps every job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).isStandalone'></a>

`isStandalone` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether only jobs that belong to no workflow are read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobsAsync(int,int,System.Nullable_System.DateTimeOffset_,System.Nullable_DiGi.Node.Enums.NodeJobStatus_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobWorkflowIdAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeJobWorkflowIdAsync\(Guid, int, CancellationToken\) Method

Gets the workflow a job belongs to\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodeJobWorkflowIdAsync(System.Guid jobId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobWorkflowIdAsync(System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobWorkflowIdAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeJobWorkflowIdAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the workflow, or null for a single job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeKeyAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeKeyAsync\(Guid, int, CancellationToken\) Method

Gets the key material of the machine with the given identifier: the key that signs its requests now, and the one that waits for its confirmation\.

The contract [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node') deliberately carries no part of it.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeKeyResult?> NodeKeyAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeKeyAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeKeyAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeKeyAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeKeyResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeKeyResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeKeyResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The key material of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeMachineEventsAsync\(Guid, Nullable\<long\>, int, int, CancellationToken\) Method

Reads the events about one machine as its tray may show them, oldest first, after a cursor\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventsResult?> NodeMachineEventsAsync(System.Guid nodeId, System.Nullable<long> after=null, int take=50, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events at most, up to [DiGi\.Node\.Constants\.Limit\.MaxTake](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.maxtake 'DiGi\.Node\.Constants\.Limit\.MaxTake')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMachineEventsAsync(System.Guid,System.Nullable_long_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The events with the cursor to continue from; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeMapJobsAsync\(Guid, int, long, int, int, CancellationToken\) Method

Numbers the newly finished jobs of a workflow's maps and reads those of a caller above a number\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeMapJobs?> NodeMapJobsAsync(System.Guid workflowId, int userId, long after, int count, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account of the caller\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The number of the last answer; 0 for the first one\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number of jobs to answer\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeMapJobsAsync(System.Guid,int,long,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeMapJobs](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeMapJobs 'DiGi\.Node\.PostgreSQL\.Classes\.NodeMapJobs')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The jobs and what holds for the workflow, or null for a workflow that is not the caller's\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeNotificationPreferencesAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeNotificationPreferencesAsync\(int, int, CancellationToken\) Method

Reads the notification preferences that count for an account: the stored ones over the defaults, with the channels that cannot be muted on\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference>?> NodeNotificationPreferencesAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeNotificationPreferencesAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeNotificationPreferencesAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeNotificationPreferencesAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One preference per category; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeOwnerUserIdsAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeOwnerUserIdsAsync\(Guid, int, CancellationToken\) Method

Gets the accounts that hold an active owner grant on a machine\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> NodeOwnerUserIdsAsync(System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeOwnerUserIdsAsync(System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeOwnerUserIdsAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeOwnerUserIdsAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The account ids, empty when no owner is left; null when it could not be read or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageAsync\(Guid, int, int, CancellationToken\) Method

Reads the package with the given id that the account may see, disabled ones included\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodePackage?> NodePackageAsync(System.Guid packageId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageAsync(System.Guid,int,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that asks for it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The package, or null when the input is empty, when no row matches, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageContentAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageContentAsync\(Guid, int, CancellationToken\) Method

Gets the content of the ZIP of the package\.

```csharp
public System.Threading.Tasks.Task<byte[]?> NodePackageContentAsync(System.Guid packageId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageContentAsync(System.Guid,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageContentAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageContentAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System\.Byte')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The content of the ZIP of the package, or null when it could not be read, when the package is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageForNodeBySha256Async(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageForNodeBySha256Async\(string, Guid, int, CancellationToken\) Method

Gets the package with the given SHA\-256 that a job of this machine needs \(04 §4\): only a package a live lease of the machine references\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodePackage?> NodePackageForNodeBySha256Async(string? sha256, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageForNodeBySha256Async(string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageForNodeBySha256Async(string,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that must hold the lease\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageForNodeBySha256Async(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageForNodeBySha256Async(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The package, or null when no live lease of the machine references it, when the input is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageIdBySha256Async(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageIdBySha256Async\(string, int, CancellationToken\) Method

Reads the id of the package stored for a content address\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodePackageIdBySha256Async(string? sha256, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageIdBySha256Async(string,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the ZIP, lowercase hexadecimal\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageIdBySha256Async(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageIdBySha256Async(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id, or null when no package has that hash, when the input is blank, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageLatestIdAsync(string,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageLatestIdAsync\(string, int, int, CancellationToken\) Method

Reads the id of the newest enabled version of a script that the account may see\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.Guid>> NodePackageLatestIdAsync(string? name, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageLatestIdAsync(string,int,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the script\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageLatestIdAsync(string,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The user whose owned rows count alongside the rows owned by no user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageLatestIdAsync(string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageLatestIdAsync(string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id, or null when no enabled row matches, when the input is blank, when the table is missing, or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageManifestAsync(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackageManifestAsync\(string, Guid, int, CancellationToken\) Method

Gets the signed manifest of a package a machine holds a lease for \(04 §4\): the bytes exactly as they were received and the signature over them\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeSignedManifestResult?> NodePackageManifestAsync(string? sha256, System.Guid nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageManifestAsync(string,System.Guid,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the package ZIP\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageManifestAsync(string,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that asks\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageManifestAsync(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackageManifestAsync(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeSignedManifestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesignedmanifestresult 'DiGi\.Node\.Classes\.NodeSignedManifestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The manifest and its signature, or null without a live lease\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackagesAsync\(int, int, CancellationToken\) Method

Reads the packages an account may run: the enabled system packages next to the ones the account owns\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodePackage>?> NodePackagesAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account whose own packages are included next to the system packages\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages ordered by name, then created\_at descending, then id, or an empty list when the table is missing; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesNewestAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePackagesNewestAsync\(IEnumerable\<string\>, int, int, CancellationToken\) Method

Reads the newest enabled version of each named script\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.Dictionary<(string Name,DiGi.Node.Enums.PackageTrust Trust),DiGi.Node.Classes.NodePackage>?> NodePackagesNewestAsync(System.Collections.Generic.IEnumerable<string>? names, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesNewestAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).names'></a>

`names` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The names of the scripts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesNewestAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesNewestAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePackagesNewestAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Enums\.PackageTrust](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.packagetrust 'DiGi\.Node\.Enums\.PackageTrust')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The versions by name and trust, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByDeviceCodeAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePairingByDeviceCodeAsync\(string, int, CancellationToken\) Method

Gets the pairing request with the given device code from `SELECT * FROM node.pairing`: the SHA\-256 \(hexadecimal\) of the secret device code identifies it\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodePairing?> NodePairingByDeviceCodeAsync(string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByDeviceCodeAsync(string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByDeviceCodeAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByDeviceCodeAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByUserCodeAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePairingByUserCodeAsync\(string, int, CancellationToken\) Method

Gets the pairing request with the given user code from `SELECT * FROM node.pairing`: the eight characters the user typed identify it\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodePairing?> NodePairingByUserCodeAsync(string? userCode, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByUserCodeAsync(string,int,System.Threading.CancellationToken).userCode'></a>

`userCode` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The eight characters shown in the tray and typed by the user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByUserCodeAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePairingByUserCodeAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodePairing](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepairing 'DiGi\.Node\.Classes\.NodePairing')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePendingMailEventsAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodePendingMailEventsAsync\(int, int, CancellationToken\) Method

Reads the events no mail sender has taken yet\. See [NodePendingMailEventsAsync\(this NpgsqlConnection, int, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodePendingMailEventsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Query\.NodePendingMailEventsAsync\(this Npgsql\.NpgsqlConnection, int, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<(DiGi.Node.Classes.NodeUser NodeUser,System.Collections.Generic.List<DiGi.Node.Classes.NodeEvent> NodeEvents)>?> NodePendingMailEventsAsync(int limit=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePendingMailEventsAsync(int,int,System.Threading.CancellationToken).limit'></a>

`limit` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most rows read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePendingMailEventsAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodePendingMailEventsAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeEvent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeevent 'DiGi\.Node\.Classes\.NodeEvent')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeRunMeasuresAsync\(int, string, string, int, CancellationToken\) Method

Reads what the account's own finished jobs of a package and version measured, the newest first \(25 §3\.2\)\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeRunMeasure>?> NodeRunMeasuresAsync(int userId, string? name, string? version, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunMeasuresAsync(int,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunMeasure](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunmeasure 'DiGi\.Node\.Classes\.NodeRunMeasure')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The measures, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeRunPermissionActionAsync\(int, NodeJobTarget, Nullable\<Guid\>, int, CancellationToken\) Method

Says which action a run with this target is\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<DiGi.Node.Enums.NodePermissionAction>> NodeRunPermissionActionAsync(int userId, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The target\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunPermissionActionAsync(int,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodePermissionAction](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionaction 'DiGi\.Node\.Enums\.NodePermissionAction')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunSetupResultsAsync(int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeRunSetupResultsAsync\(int, Nullable\<Guid\>, int, CancellationToken\) Method

Reads the saved setups of an account with their last run\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeRunSetupResult>?> NodeRunSetupResultsAsync(int userId, System.Nullable<System.Guid> id=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunSetupResultsAsync(int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunSetupResultsAsync(int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

One setup, or null for all of them\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunSetupResultsAsync(int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeRunSetupResultsAsync(int,System.Nullable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeRunSetupResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetupresult 'DiGi\.Node\.Classes\.NodeRunSetupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The setups ordered by name, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodesAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodesAsync\(int, int, CancellationToken\) Method

Gets the machines an account may use, that is the nodes whose access grant for the account is accepted and not revoked\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.Node>?> NodesAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodesAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account whose usable machines are asked for\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodesAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodesAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The usable machines ordered by creation and identifier, an empty list when there is none or the table is missing, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeServerStepSourceResultsAsync(System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeServerStepSourceResultsAsync\(Guid, IEnumerable\<string\>, int, CancellationToken\) Method

Reads which job of a workflow produced each of the given artifacts, and which machine computed it\. A result taken from an earlier run keeps the machine of that run\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult>?> NodeServerStepSourceResultsAsync(System.Guid workflowId, System.Collections.Generic.IEnumerable<string>? sha256s, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeServerStepSourceResultsAsync(System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeServerStepSourceResultsAsync(System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).sha256s'></a>

`sha256s` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The artifacts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeServerStepSourceResultsAsync(System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeServerStepSourceResultsAsync(System.Guid,System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeServerStepSourceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One entry for each artifact a finished job of the workflow produced, or null when they could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSessionAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeSessionAsync\(string, int, CancellationToken\) Method

Gets the machine of a live session and the hash of the public key that signed it\.

Deny by default: a session that has expired and a machine that is revoked both resolve to nothing, so the caller answers 401.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult?> NodeSessionAsync(string? tokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSessionAsync(string,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the session token the request carries\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSessionAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSessionAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSessionLookupResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSessionLookupResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machine and the key hash, or null when the session is unknown or expired, the machine is revoked, the table is missing, or without a connection; a caller then refuses the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingResultsAsync(System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeSettingResultsAsync\(Nullable\<int\>, Nullable\<TimeSpan\>, int, CancellationToken\) Method

Gets every setting as it counts now, for an account or for everybody\.

Without a stored value a setting has its default. Where the values of two levels break a pair of settings that depend on each other, the stricter value counts for both (24 §7 rule 3). A stored value outside its range is logged as an error.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>?> NodeSettingResultsAsync(System.Nullable<int> userId, System.Nullable<System.TimeSpan> ahead=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingResultsAsync(System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for the values for everybody\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingResultsAsync(System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).ahead'></a>

`ahead` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How far ahead to look, so that a change that still waits counts, or null for the values in effect now\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingResultsAsync(System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingResultsAsync(System.Nullable_int_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The settings, or null when the stored values could not be read or without a connection; a caller then deletes nothing and adds nothing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingUsagesAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeSettingUsagesAsync\(int, int, CancellationToken\) Method

Gets what an account uses of the limits that are counted in the database: its machines, its queued and running jobs and the jobs it created in the last hour\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingUsage>?> NodeSettingUsagesAsync(int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingUsagesAsync(int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingUsagesAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSettingUsagesAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingusage 'DiGi\.Node\.Classes\.NodeSettingUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One usage per counted limit, or null without a connection or when the counts could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSweepLockAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeSweepLockAsync\(int, CancellationToken\) Method

Takes the lock of a timer pass, so that only one host sweeps at a time \(17 §7\.2\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSweepLock?> NodeSweepLockAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSweepLockAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSweepLockAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSweepLock](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepLock 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepLock')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The lock to dispose when the pass ends, or null when another pass holds it or there is no connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSystemPackagesAsync(System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeSystemPackagesAsync\(IEnumerable\<string\>, int, CancellationToken\) Method

Reads system packages, the disabled ones too\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodePackage>?> NodeSystemPackagesAsync(System.Collections.Generic.IEnumerable<string>? keys, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSystemPackagesAsync(System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).keys'></a>

`keys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The packages, each by its SHA\-256 or as name@version\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSystemPackagesAsync(System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeSystemPackagesAsync(System.Collections.Generic.IEnumerable_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodePackage](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepackage 'DiGi\.Node\.Classes\.NodePackage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The packages found, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeUserEventsAsync\(int, Nullable\<long\>, int, Nullable\<Guid\>, Nullable\<Guid\>, Nullable\<NodeEventCategory\>, bool, string, int, CancellationToken\) Method

Reads the activity feed of an account: its own events, newest first, after a cursor or before one, narrowed by machine, job and category\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeEventsResult?> NodeUserEventsAsync(int userId, System.Nullable<long> after=null, int take=50, System.Nullable<System.Guid> nodeId=null, System.Nullable<System.Guid> jobId=null, System.Nullable<DiGi.Node.Enums.NodeEventCategory> nodeEventCategory=null, bool excludeSecurity=false, string? before=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account that is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).after'></a>

`after` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The serial after which events are read, or null for the newest ones\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).take'></a>

`take` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many events at most, up to [DiGi\.Node\.Constants\.Limit\.MaxTake](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.limit.maxtake 'DiGi\.Node\.Constants\.Limit\.MaxTake')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine the events are about, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job the events are about, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).nodeEventCategory'></a>

`nodeEventCategory` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeEventCategory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventcategory 'DiGi\.Node\.Enums\.NodeEventCategory')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The category of the events, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).excludeSecurity'></a>

`excludeSecurity` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to leave out the events of severity Security, as for a personal access token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).before'></a>

`before` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The `OlderCursor` of a page, to read the events older than it, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserEventsAsync(int,System.Nullable_long_,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,System.Nullable_DiGi.Node.Enums.NodeEventCategory_,bool,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeEventsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeeventsresult 'DiGi\.Node\.Classes\.NodeEventsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The events with the cursor to continue from and the one of the older events; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserMachineResultsAsync(int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeUserMachineResultsAsync\(int, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Reads the machines an account has an accepted grant on, with that grant, the queued jobs that name each and the jobs each holds\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult>?> NodeUserMachineResultsAsync(int userId, System.Nullable<System.DateTimeOffset> graceEndsAt=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserMachineResultsAsync(int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserMachineResultsAsync(int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).graceEndsAt'></a>

`graceEndsAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The end of the startup grace, for the derived status of the held jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserMachineResultsAsync(int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeUserMachineResultsAsync(int,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeUserMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The machines, oldest first; empty when there are none; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingJobResultsAsync(int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWaitingJobResultsAsync\(int, int, CancellationToken\) Method

Reads the queued jobs that may be told they cannot start\. See [NodeWaitingJobResultsAsync\(this NpgsqlConnection, int, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodeWaitingJobResultsAsync(thisNpgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Query\.NodeWaitingJobResultsAsync\(this Npgsql\.NpgsqlConnection, int, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult>?> NodeWaitingJobResultsAsync(int limit=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingJobResultsAsync(int,int,System.Threading.CancellationToken).limit'></a>

`limit` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most rows read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingJobResultsAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingJobResultsAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWaitingJobResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingJobResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingWorkflowResultsAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWaitingWorkflowResultsAsync\(int, CancellationToken\) Method

Reads the running workflows of which no job is on a machine\. See [NodeWaitingWorkflowResultsAsync\(this NpgsqlConnection, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Query.NodeWaitingWorkflowResultsAsync(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Query\.NodeWaitingWorkflowResultsAsync\(this Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult>?> NodeWaitingWorkflowResultsAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingWorkflowResultsAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWaitingWorkflowResultsAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWaitingWorkflowResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingWorkflowResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(System.Guid,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowDetailsResultAsync\(Guid, int, int, CancellationToken\) Method

Reads one workflow of an account with its steps and its result\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Classes.NodeWorkflowDetailsResult?> NodeWorkflowDetailsResultAsync(System.Guid workflowId, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(System.Guid,int,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(System.Guid,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(System.Guid,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(System.Guid,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Classes\.NodeWorkflowDetailsResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowdetailsresult 'DiGi\.Node\.Classes\.NodeWorkflowDetailsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflow, or null when there is none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowIdByRequestIdAsync\(int, Guid, string, string, string, NodeJobTarget, Nullable\<Guid\>, bool, int, CancellationToken\) Method

Looks for the workflow an earlier request with the same id made\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult?> NodeWorkflowIdByRequestIdAsync(int userId, System.Guid requestId, string? name, string? version, string? parametersJson, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, bool isTrial=false, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).requestId'></a>

`requestId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the workflow asked for\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version of the workflow asked for\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run its jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when the target is one machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).isTrial'></a>

`isTrial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when a trial run was asked for\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(int,System.Guid,string,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeWorkflowInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowInsertResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
Repeated or Conflict with the workflow, or null when there was none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowOwnerUserIdAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowOwnerUserIdAsync\(Guid, int, CancellationToken\) Method

Gets the account a workflow belongs to\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<int>> NodeWorkflowOwnerUserIdAsync(System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowOwnerUserIdAsync(System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowOwnerUserIdAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowOwnerUserIdAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The id of the account, or null when there is no such workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowPackageManifestsAsync(System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowPackageManifestsAsync\(Guid, int, CancellationToken\) Method

Reads the manifests of the scripts of a workflow\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.PackageManifest>?> NodeWorkflowPackageManifestsAsync(System.Guid workflowId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowPackageManifestsAsync(System.Guid,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowPackageManifestsAsync(System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowPackageManifestsAsync(System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.PackageManifest](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.packagemanifest 'DiGi\.Node\.Classes\.PackageManifest')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowResultsAsync\(int, int, Nullable\<NodeWorkflowStatus\>, int, CancellationToken\) Method

Reads the workflows of an account, the newest first\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeWorkflowResult>?> NodeWorkflowResultsAsync(int userId, int count, System.Nullable<DiGi.Node.Enums.NodeWorkflowStatus> nodeWorkflowStatus, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken).count'></a>

`count` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The largest number to read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The status to read, or null for all\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowResultsAsync(int,int,System.Nullable_DiGi.Node.Enums.NodeWorkflowStatus_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeWorkflowResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflowresult 'DiGi\.Node\.Classes\.NodeWorkflowResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The workflows, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.NodeWorkflowStepArtifactsAsync\(Guid, string, int, CancellationToken\) Method

Reads the artifacts that the steps of one package made in a workflow, for example everything a server step of the workflow produced\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.HashSet<string>?> NodeWorkflowStepArtifactsAsync(System.Guid workflowId, string? packageName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(System.Guid,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(System.Guid,string,int,System.Threading.CancellationToken).packageName'></a>

`packageName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the package of the steps, of any version\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.NodeWorkflowStepArtifactsAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.HashSet&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1 'System\.Collections\.Generic\.HashSet\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The artifacts, or null when they could not be read\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.PinNodeArtifactAsync\(string, int, bool, int, CancellationToken\) Method

Keeps an artifact of an account until it is released, or releases it \(18 §4\.3\)\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> PinNodeArtifactAsync(string? sha256, int userId, bool pinned, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken).pinned'></a>

`pinned` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether it is kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.PinNodeArtifactAsync(string,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account has the artifact; false when it does not, or its time is over; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.RaiseNodeAlarmAsync\(string, NodeEventSeverity, JsonObject, IEnumerable\<NodeUser\>, int, CancellationToken\) Method

Raises an operator alarm and tells the accounts given, in one transaction; an alarm that is open under the same key is not raised again\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult> RaiseNodeAlarmAsync(string? key, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, System.Text.Json.Nodes.JsonObject? data, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeUser>? nodeUsers=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the alarm is about, one of [DiGi\.Node\.Constants\.AlarmKey](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.alarmkey 'DiGi\.Node\.Constants\.AlarmKey')\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How important the alarm is\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).data'></a>

`data` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

The data of the alarm: `alarm` \(its text\) and the names it is about, never a job's input, result or log\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).nodeUsers'></a>

`nodeUsers` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts that are told, the operators; null or empty for none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RaiseNodeAlarmAsync(string,DiGi.Node.Enums.NodeEventSeverity,System.Text.Json.Nodes.JsonObject,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeUser_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeAlarmRaiseResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeAlarmRaiseResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeAlarmRaiseResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request and the number of events written; [Undefined](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome.Undefined 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome\.Undefined') without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReconcileNodeAccountsAsync(DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ReconcileNodeAccountsAsync\(IUserDirectory, int, CancellationToken\) Method

Brings node\_main in line with the accounts that exist\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeReconcileResult?> ReconcileNodeAccountsAsync(DiGi.Node.Interfaces.IUserDirectory? userDirectory, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReconcileNodeAccountsAsync(DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).userDirectory'></a>

`userDirectory` [DiGi\.Node\.Interfaces\.IUserDirectory](https://learn.microsoft.com/en-us/dotnet/api/digi.node.interfaces.iuserdirectory 'DiGi\.Node\.Interfaces\.IUserDirectory')

The directory of the accounts\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReconcileNodeAccountsAsync(DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReconcileNodeAccountsAsync(DiGi.Node.Interfaces.IUserDirectory,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeReconcileResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeReconcileResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeReconcileResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What changed, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReleaseNodeWorkflowArtifactsAsync(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ReleaseNodeWorkflowArtifactsAsync\(List\<NodeSettingResult\>, int, CancellationToken\) Method

Gives a date to every artifact that no running workflow uses any more\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<int>> ReleaseNodeWorkflowArtifactsAsync(System.Collections.Generic.List<DiGi.Node.Classes.NodeSettingResult>? nodeSettingResults, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReleaseNodeWorkflowArtifactsAsync(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,int,System.Threading.CancellationToken).nodeSettingResults'></a>

`nodeSettingResults` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodesettingresult 'DiGi\.Node\.Classes\.NodeSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The settings, for the time artifacts are kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReleaseNodeWorkflowArtifactsAsync(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ReleaseNodeWorkflowArtifactsAsync(System.Collections.Generic.List_DiGi.Node.Classes.NodeSettingResult_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of artifacts, or null when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.RenewNodeJobTokenAsync\(Guid, Guid, string, int, CancellationToken\) Method

Renews the job token of a running job, for the claim that holds it now\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> RenewNodeJobTokenAsync(System.Guid jobId, System.Guid claimId, string? jobTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that holds it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the new token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RenewNodeJobTokenAsync(System.Guid,System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was renewed, false when the claim is not the job's current one, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ResetNodeSettingAsync\(string, NodeSettingSource, NodeUser, string, int, CancellationToken\) Method

Removes the value of a setting at one level, so the next level or the default counts\. A reset that shortens a retention period waits like any other change that does\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult> ResetNodeSettingAsync(string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeSettingSource'></a>

`nodeSettingSource` [DiGi\.Node\.Enums\.NodeSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesettingsource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level: everybody, one account set by the operator, or the own value of a user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account of an account or user value; null for everybody\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason, required for a change of the operator\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSettingChangeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ResumeNodeJobAsync\(Guid, Guid, Guid, bool, string, int, CancellationToken\) Method

Lets the machine that held a job take it back\.

With a live worker the claim stays and only its lease and token are new. Without one the job gets a new claim, counts an attempt and starts from its last checkpoint; a job that may not run again, or has no attempt left, expires instead. A repeat of the restart with the old claim answers the same new claim as long as it has not started. Nothing is taken back while the service is stopped, after the resume limit, or when another machine holds the job.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> ResumeNodeJobAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, bool workerAlive, string? jobTokenHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that held the job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim it held\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).workerAlive'></a>

`workerAlive` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the worker still exists and can go on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).jobTokenHash'></a>

`jobTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the new job token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeJobAsync(System.Guid,System.Guid,System.Guid,bool,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeServiceAsync(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.ResumeNodeServiceAsync\(string, NodeStartupGrace, int, CancellationToken\) Method

Ends the stop of the whole service\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> ResumeNodeServiceAsync(string? reason, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeServiceAsync(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator turns the service on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeServiceAsync(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace that starts anew, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeServiceAsync(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.ResumeNodeServiceAsync(string,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.RevokeNodeAsync\(Guid, NodeEventType, NodeEventSeverity, NodeEventActor, NodeJobReason, int, CancellationToken\) Method

Removes a machine: it is revoked, its owners are told, every grant on it is revoked, its sessions end and its jobs are cancelled\.

The removal is idempotent and a repeat answers 200 (04 §1): an already revoked machine is answered as revoked. The event for the owners is written before their grants are revoked, so it reaches every one of them.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> RevokeNodeAsync(System.Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventType'></a>

`nodeEventType` [DiGi\.Node\.Enums\.NodeEventType](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventtype 'DiGi\.Node\.Enums\.NodeEventType')

What happened, for the event of the owners\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventSeverity'></a>

`nodeEventSeverity` [DiGi\.Node\.Enums\.NodeEventSeverity](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventseverity 'DiGi\.Node\.Enums\.NodeEventSeverity')

How loudly it is told\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeEventActor'></a>

`nodeEventActor` [DiGi\.Node\.Enums\.NodeEventActor](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeeventactor 'DiGi\.Node\.Enums\.NodeEventActor')

Who caused it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the jobs of the machine end\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeNodeAsync(System.Guid,DiGi.Node.Enums.NodeEventType,DiGi.Node.Enums.NodeEventSeverity,DiGi.Node.Enums.NodeEventActor,DiGi.Node.Enums.NodeJobReason,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine is revoked after this call, false when there is no such machine, or null without a connection or tables\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeUnusedNodeKeysAsync(int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.RevokeUnusedNodeKeysAsync\(int, CancellationToken\) Method

Disconnects every machine that has been unseen for too long \(04 §2\.1 rule 6\): its key is unused, so the machine goes\.

Each machine is removed with its own transaction, which tells its owners and ends its jobs.

```csharp
public System.Threading.Tasks.Task<int> RevokeUnusedNodeKeysAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeUnusedNodeKeysAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.RevokeUnusedNodeKeysAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of machines disconnected, or \-1 without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeAiPauseAsync\(int, bool, bool, bool, int, CancellationToken\) Method

Switches all AI models of an account off or on\.

```csharp
public System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,System.Collections.Generic.List<System.Guid> NodeIds)> SetNodeAiPauseAsync(int userId, bool isPaused, bool isCancelJobs, bool isSessionFresh, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).isPaused'></a>

`isPaused` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to pause\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).isCancelJobs'></a>

`isCancelJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to cancel the jobs of the models\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).isSessionFresh'></a>

`isSessionFresh` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the sign\-in is fresh\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPauseAsync(int,bool,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeAiPermissionAsync\(NodeUser, NodePermissionSubject, Nullable\<Guid\>, string, NodePermissionSettings, bool, bool, int, CancellationToken\) Method

Saves the permissions of one AI subject\.

```csharp
public System.Threading.Tasks.Task<(DiGi.Node.PostgreSQL.Enums.NodeAiOutcome Outcome,string? Error,System.Collections.Generic.List<System.Guid> NodeIds)> SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser nodeUser, DiGi.Node.Enums.NodePermissionSubject nodePermissionSubject, System.Nullable<System.Guid> accessTokenId, string? tokenName, DiGi.Node.Classes.NodePermissionSettings? nodePermissionSettings, bool isSessionFresh, bool isCancelJobs, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodePermissionSubject'></a>

`nodePermissionSubject` [DiGi\.Node\.Enums\.NodePermissionSubject](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodepermissionsubject 'DiGi\.Node\.Enums\.NodePermissionSubject')

The kind of the subject\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).accessTokenId'></a>

`accessTokenId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The access token, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).tokenName'></a>

`tokenName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The name of the token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).nodePermissionSettings'></a>

`nodePermissionSettings` [DiGi\.Node\.Classes\.NodePermissionSettings](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodepermissionsettings 'DiGi\.Node\.Classes\.NodePermissionSettings')

The new permissions\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).isSessionFresh'></a>

`isSessionFresh` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the sign\-in is fresh\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).isCancelJobs'></a>

`isCancelJobs` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether to cancel the jobs of the subject\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeAiPermissionAsync(DiGi.Node.Classes.NodeUser,DiGi.Node.Enums.NodePermissionSubject,System.Nullable_System.Guid_,string,DiGi.Node.Classes.NodePermissionSettings,bool,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[NodeAiOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeAiOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeAiOutcome')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeArtifactPartAsync\(Guid, int, Nullable\<Guid\>, NodeArtifactPart, Action, long, bool, Nullable\<long\>, int, CancellationToken\) Method

Records a received part of an upload, while it stays within the limits\. A part with the same number is replaced, so a part sent twice is kept once\.

The limits are counted again here, under the lock of the account, because several parts may arrive at once.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome> SetNodeArtifactPartAsync(System.Guid uploadId, int userId, System.Nullable<System.Guid> claimId, DiGi.Node.PostgreSQL.Classes.NodeArtifactPart? nodeArtifactPart, System.Action? action_Place, long quotaBytes, bool isReserved=false, System.Nullable<long> outputBytes=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).uploadId'></a>

`uploadId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The upload\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The claim whose output it is, or null for an upload of the user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).nodeArtifactPart'></a>

`nodeArtifactPart` [NodeArtifactPart](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeArtifactPart 'DiGi\.Node\.PostgreSQL\.Classes\.NodeArtifactPart')

The part\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).action_Place'></a>

`action_Place` [System\.Action](https://learn.microsoft.com/en-us/dotnet/api/system.action 'System\.Action')

Puts the received file in its place\. It runs last, while the row is held, so the file and the row belong together; when it throws, nothing is recorded\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).quotaBytes'></a>

`quotaBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

What the account may have stored \(`artifacts.quotaGB`\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).isReserved'></a>

`isReserved` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

The answer whether the workflow of the job reserved the space, so the reservations of the account do not count again\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).outputBytes'></a>

`outputBytes` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The most all outputs of the job may take together, or null for an upload of a user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeArtifactPartAsync(System.Guid,int,System.Nullable_System.Guid_,DiGi.Node.PostgreSQL.Classes.NodeArtifactPart,System.Action,long,bool,System.Nullable_long_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeArtifactOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of it\. Only [Done](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeArtifactOutcome.Done 'DiGi\.Node\.PostgreSQL\.Enums\.NodeArtifactOutcome\.Done') has put the file in its place\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeConsentAsync(System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeConsentAsync\(Guid, NodeConsent, int, CancellationToken\) Method

Stores the signed replacement of the consent of a machine to jobs of other accounts \(04 §2\.6, 15 §3\.1\)\.

The whole approval list is replaced: an approval whose `acceptedAt` is missing or is not the grant's current one is ignored (05 §2).

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeConsentAsync(System.Guid nodeId, DiGi.Node.Classes.NodeConsent? nodeConsent, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeConsentAsync(System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that gives its consent\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeConsentAsync(System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).nodeConsent'></a>

`nodeConsent` [DiGi\.Node\.Classes\.NodeConsent](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeconsent 'DiGi\.Node\.Classes\.NodeConsent')

The consent: the sharing setting and the accounts approved at the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeConsentAsync(System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeConsentAsync(System.Guid,DiGi.Node.Classes.NodeConsent,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the consent was stored, false when the machine is missing or revoked, or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeDefaultAsync\(Guid, int, bool, int, CancellationToken\) Method

Makes one machine the default of an account, or takes that back\.

The account must hold an active grant on the machine. An account has at most one default machine, so giving one takes the badge from another.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeDefaultAsync(System.Guid nodeId, int userId, bool isDefault, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that owns the grant\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to make the machine the default of the account, false to take it back\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDefaultAsync(System.Guid,int,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the change was stored, false when the account holds no active grant on the machine, or null without a connection or tables\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeDisputeAsync\(Guid, Guid, Guid, JsonObject, int, CancellationToken\) Method

Marks a machine as disputed after the server's own check disagreed with its results \(07 §6, D38\)\. The first mark tells the account that started the workflow and the owner of the machine; a further disagreement only adds to the evidence\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeDisputeResult> SetNodeDisputeAsync(System.Guid nodeId, System.Guid jobId, System.Guid workflowId, System.Text.Json.Nodes.JsonObject? jsonObject_Evidence, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job whose results disagreed\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow of that job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).jsonObject_Evidence'></a>

`jsonObject_Evidence` [System\.Text\.Json\.Nodes\.JsonObject](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.nodes.jsonobject 'System\.Text\.Json\.Nodes\.JsonObject')

What differed: added to the items of the stored evidence, of which the latest twenty are kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeDisputeAsync(System.Guid,System.Guid,System.Guid,System.Text.Json.Nodes.JsonObject,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeDisputeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeDisputeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeDisputeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What was done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeEventsEmailedAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeEventsEmailedAsync\(IEnumerable\<Guid\>, int, CancellationToken\) Method

Records the events the mail sender took\. See [SetNodeEventsEmailedAsync\(this NpgsqlConnection, IEnumerable&lt;Guid&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.SetNodeEventsEmailedAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.SetNodeEventsEmailedAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> SetNodeEventsEmailedAsync(System.Collections.Generic.IEnumerable<System.Guid>? ids, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeEventsEmailedAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The events the sender took\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeEventsEmailedAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeEventsEmailedAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeJobDeliveryTokenAsync\(Guid, Guid, Guid, string, Nullable\<DateTimeOffset\>, int, CancellationToken\) Method

Stores the delivery token of one claim of a job \(the token of D20, 04 §4\.2\) on the row of `node.job`, so the upload of the outputs of that claim can be authenticated after its lease is gone\.

The token is stored exactly when a `complete` of that claim by this machine would be taken and the creator has active access to the machine; a new token replaces the old one. The expiry of the token and the claim it was issued under are stored beside its hash.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeJobDeliveryTokenAsync(System.Guid jobId, System.Guid nodeId, System.Guid claimId, string? deliveryTokenHash, System.Nullable<System.DateTimeOffset> expiresAt, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that asks; it must have made the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim that asked for the token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).deliveryTokenHash'></a>

`deliveryTokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the delivery token\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).expiresAt'></a>

`expiresAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time the token expires, or null when no expiry is stored\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(System.Guid,System.Guid,System.Guid,string,System.Nullable_System.DateTimeOffset_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the token was stored; false when a result of that claim would not be taken, the creator has no access, or the job is gone; null when the input is invalid, without a connection, or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeNotificationPreferencesAsync\(int, IEnumerable\<NodeNotificationPreference\>, int, CancellationToken\) Method

Stores the notification preferences of an account for the categories given and reads back what counts for it afterwards\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.Node.Classes.NodeNotificationPreference>?> SetNodeNotificationPreferencesAsync(int userId, System.Collections.Generic.IEnumerable<DiGi.Node.Classes.NodeNotificationPreference>? nodeNotificationPreferences, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The identifier of the account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).nodeNotificationPreferences'></a>

`nodeNotificationPreferences` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The preferences to store, one per category\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(int,System.Collections.Generic.IEnumerable_DiGi.Node.Classes.NodeNotificationPreference_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeNotificationPreference](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodenotificationpreference 'DiGi\.Node\.Classes\.NodeNotificationPreference')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One preference per category after the change; null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePairingTokenIssuedAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodePairingTokenIssuedAsync\(string, int, CancellationToken\) Method

Marks a pairing as answered: the tray received its answer for the first time\. Only the first answer counts\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodePairingTokenIssuedAsync(string? deviceCodeHash, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePairingTokenIssuedAsync(string,int,System.Threading.CancellationToken).deviceCodeHash'></a>

`deviceCodeHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 \(hexadecimal\) of the secret device code; the identifier of the pairing row\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePairingTokenIssuedAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePairingTokenIssuedAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the first answer was marked, false when the row is missing or was already marked, or null without a connection or when the tables are missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodePendingKeyAsync\(Guid, string, NodeKeyKind, string, int, CancellationToken\) Method

Registers the new key of a machine as pending, ready for its confirmation \(04 §2\.1 rule 6\)\.

A repeat with the same key keeps its `pending_since` until it lapses, after which the waiting starts again; a different key replaces the pending one. A key that is already another machine's is refused.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodePendingKeyAsync(System.Guid nodeId, string? newPublicKey, DiGi.Node.Enums.NodeKeyKind newKeyKind, string? publicKey=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that rotates its key\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).newPublicKey'></a>

`newPublicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The public part of the new key, SPKI Base64\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).newKeyKind'></a>

`newKeyKind` [DiGi\.Node\.Enums\.NodeKeyKind](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodekeykind 'DiGi\.Node\.Enums\.NodeKeyKind')

Where the new key is kept\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).publicKey'></a>

`publicKey` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The current key the rotation was signed with; when it is no longer the machine's key nothing is stored\. Null does not compare\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodePendingKeyAsync(System.Guid,string,DiGi.Node.Enums.NodeKeyKind,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the pending key was stored, false when the machine is missing or revoked, its current key has changed or the new key is taken, or null without a connection or tables, or on invalid input\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeRunSetupRunAsync\(Guid, int, Nullable\<Guid\>, Nullable\<Guid\>, string, bool, int, CancellationToken\) Method

Records the run the user started from a saved setup\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> SetNodeRunSetupRunAsync(System.Guid id, int userId, System.Nullable<System.Guid> jobId, System.Nullable<System.Guid> workflowId, string version, bool sharedDataWriter, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The setup\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The job, or null for a workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The workflow, or null for a job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).version'></a>

`version` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The version that was run\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).sharedDataWriter'></a>

`sharedDataWriter` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the account could write shared data\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeRunSetupRunAsync(System.Guid,int,System.Nullable_System.Guid_,System.Nullable_System.Guid_,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when it was recorded, false when the account has no such setup, null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeSettingAsync\(string, NodeSettingSource, NodeUser, Nullable\<long\>, string, int, CancellationToken\) Method

Sets or resets the value of a setting at one level, with the rules of 24 §7\.

A value outside the range is refused; a user can only tighten a limit; a pair of settings that depend on each other stays in order. A change that shortens a retention period starts after [DiGi\.Node\.Constants\.Duration\.RetentionDelay](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.retentiondelay 'DiGi\.Node\.Constants\.Duration\.RetentionDelay') and can be taken back until then. The change is logged, and the accounts it concerns are told.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult> SetNodeSettingAsync(string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, System.Nullable<long> value, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key of the setting\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).nodeSettingSource'></a>

`nodeSettingSource` [DiGi\.Node\.Enums\.NodeSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodesettingsource 'DiGi\.Node\.Enums\.NodeSettingSource')

The level: everybody, one account set by the operator, or the own value of a user\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account of an account or user value; null for everybody\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).value'></a>

`value` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The value, or null to reset the level\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The reason, required for a change of the operator\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeSettingAsync(string,DiGi.Node.Enums.NodeSettingSource,DiGi.Node.Classes.NodeUser,System.Nullable_long_,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSettingChangeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeStuckWorkflowsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SetNodeStuckWorkflowsAsync\(IEnumerable\<Guid\>, int, CancellationToken\) Method

Stores which workflows cannot go on now and tells about those that are stuck\. See [SetNodeStuckWorkflowsAsync\(this NpgsqlConnection, IEnumerable&lt;Guid&gt;, int, CancellationToken\)](DiGi.Node.PostgreSQL.md#DiGi.Node.PostgreSQL.Modify.SetNodeStuckWorkflowsAsync(thisNpgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken) 'DiGi\.Node\.PostgreSQL\.Modify\.SetNodeStuckWorkflowsAsync\(this Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<System\.Guid\>, int, System\.Threading\.CancellationToken\)')\.

```csharp
public System.Threading.Tasks.Task<int> SetNodeStuckWorkflowsAsync(System.Collections.Generic.IEnumerable<System.Guid>? workflowIds, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeStuckWorkflowsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).workflowIds'></a>

`workflowIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Every workflow that cannot go on now\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeStuckWorkflowsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SetNodeStuckWorkflowsAsync(System.Collections.Generic.IEnumerable_System.Guid_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The answer of the database operation, or its answer without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.StartNodeJobAsync\(Guid, Guid, Guid, int, CancellationToken\) Method

Marks a claimed job as running, once its worker started, and renews its lease\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> StartNodeJobAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeJobAsync(System.Guid,System.Guid,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeServerStepAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.StartNodeServerStepAsync\(Guid, string, int, CancellationToken\) Method

Marks a step of a workflow that the server runs as running, and reads what it works on \(18 §7\)\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult?> StartNodeServerStepAsync(System.Guid workflowId, string stepId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeServerStepAsync(System.Guid,string,int,System.Threading.CancellationToken).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeServerStepAsync(System.Guid,string,int,System.Threading.CancellationToken).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeServerStepAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StartNodeServerStepAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeServerStepStartResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepStartResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The step, or null when it must not run now or without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.StopNodePackageAsync\(Guid, string, int, CancellationToken\) Method

"Stop now" of one package: withdraws it and ends each of its jobs that is not finished\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> StopNodePackageAsync(System.Guid packageId, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The package\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator stops it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodePackageAsync(System.Guid,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodeServiceAsync(string,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.StopNodeServiceAsync\(string, int, CancellationToken\) Method

"Stop now, everything": stores the stop and ends every job a machine holds or may take back\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeStopResult> StopNodeServiceAsync(string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodeServiceAsync(string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why the operator stops the service\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodeServiceAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.StopNodeServiceAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the request, and the number of jobs it ended\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SweepNodeAiAsync\(IEnumerable\<int\>, IReadOnlyList\<NodeAccessToken\>, int, int, CancellationToken\) Method

The minute\\u2019s work of the AI permissions\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<(int ExpiredCount,int NoticeCount)>> SweepNodeAiAsync(System.Collections.Generic.IEnumerable<int>? userIds, System.Collections.Generic.IReadOnlyList<DiGi.Node.Classes.NodeAccessToken>? nodeAccessTokens, int batchSize, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

Only these accounts, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).nodeAccessTokens'></a>

`nodeAccessTokens` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[DiGi\.Node\.Classes\.NodeAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeaccesstoken 'DiGi\.Node\.Classes\.NodeAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The active tokens, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most one call handles\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeAiAsync(System.Collections.Generic.IEnumerable_int_,System.Collections.Generic.IReadOnlyList_DiGi.Node.Classes.NodeAccessToken_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the database function returns\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.SweepNodeJobsAsync\(IEnumerable\<int\>, NodeStartupGrace, int, int, CancellationToken\) Method

Ends what time has ended: claims whose lease ran out, resume windows, unanswered requests, jobs that cannot run and jobs that waited too long\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeSweepResult?> SweepNodeJobsAsync(System.Collections.Generic.IEnumerable<int>? userIds, DiGi.Node.PostgreSQL.Classes.NodeStartupGrace? nodeStartupGrace, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).userIds'></a>

`userIds` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The accounts whose jobs are swept, or null for all\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).nodeStartupGrace'></a>

`nodeStartupGrace` [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace')

The grace after a start of the server, or null for none\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most rows one step takes\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.SweepNodeJobsAsync(System.Collections.Generic.IEnumerable_int_,DiGi.Node.PostgreSQL.Classes.NodeStartupGrace,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeSweepResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What the pass changed, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.UpdateNodeHeartbeatAsync\(Node, int, CancellationToken\) Method

Stores what a heartbeat of a machine reports\.

The columns the claim filters on are taken from the specification; a heartbeat without one keeps the stored values, as it does for the budget and the versions. The consent to shared jobs can only be withdrawn here, never given.

```csharp
public System.Threading.Tasks.Task<bool> UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node? node, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine as it reports itself\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine was found and is not revoked\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.UpdateNodeJobProgressAsync\(Guid, Guid, Guid, int, Nullable\<long\>, Nullable\<long\>, string, IEnumerable\<string\>, string, int, Nullable\<TimeSpan\>, Nullable\<TimeSpan\>, int, CancellationToken\) Method

Stores what a machine reports about a running job and renews its lease\.

A report that is not newer than the stored one changes neither the progress nor the log, and an older checkpoint is ignored. The answer says when the worker must stop: a cancel or a hand-back waits, the operator stopped the job, or another machine finished it first.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Classes.NodeTransitionResult> UpdateNodeJobProgressAsync(System.Guid nodeId, System.Guid jobId, System.Guid claimId, int seq, System.Nullable<long> progressCurrent, System.Nullable<long> progressTotal, string? progressMessage, System.Collections.Generic.IEnumerable<string>? logLines, string? checkpointJson, int checkpointSeq, System.Nullable<System.TimeSpan> progressInterval=null, System.Nullable<System.TimeSpan> checkpointInterval=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine that holds the claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).claimId'></a>

`claimId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The claim of the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).seq'></a>

`seq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of this report within the claim, growing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressCurrent'></a>

`progressCurrent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much is done, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressTotal'></a>

`progressTotal` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How much there is, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressMessage'></a>

`progressMessage` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A short text, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).logLines'></a>

`logLines` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The new lines of the log, at most 20 of 500 characters are kept, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointJson'></a>

`checkpointJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

A checkpoint of at most 256 KiB, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointSeq'></a>

`checkpointSeq` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of the checkpoint, growing over the whole job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).progressInterval'></a>

`progressInterval` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The shortest time between two reports of a claimed or running job, or null for no limit\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).checkpointInterval'></a>

`checkpointInterval` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The shortest time between two stored checkpoints of a claimed or running job, or null for no limit\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeJobProgressAsync(System.Guid,System.Guid,System.Guid,int,System.Nullable_long_,System.Nullable_long_,string,System.Collections.Generic.IEnumerable_string_,string,int,System.Nullable_System.TimeSpan_,System.Nullable_System.TimeSpan_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What became of the change, and the job after it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.UpdateNodeLiveLoadAsync\(Guid, Nullable\<int\>, Nullable\<int\>, int, CancellationToken\) Method

Stores the live load a machine reports on its progress posts and marks it as seen again\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<bool>> UpdateNodeLiveLoadAsync(System.Guid nodeId, System.Nullable<int> cpuPercent, System.Nullable<int> availableMemoryMiB, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).nodeId'></a>

`nodeId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).cpuPercent'></a>

`cpuPercent` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The processor use in percent, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).availableMemoryMiB'></a>

`availableMemoryMiB` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The free physical memory in MiB, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of a command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeLiveLoadAsync(System.Guid,System.Nullable_int_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the machine was found and is not revoked, or null without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken)'></a>

## NodePostgreSQLConverter\.UpdateNodeRunSetupAsync\(NodeRunSetup, int, int, CancellationToken\) Method

Writes a changed saved setup of an account\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome> UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup nodeRunSetup, int userId, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).nodeRunSetup'></a>

`nodeRunSetup` [DiGi\.Node\.Classes\.NodeRunSetup](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunsetup 'DiGi\.Node\.Classes\.NodeRunSetup')

The setup as it shall be\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout of the command in seconds\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverter.UpdateNodeRunSetupAsync(DiGi.Node.Classes.NodeRunSetup,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
What happened; [Unavailable](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome\.Unavailable') without a connection\.

<a name='DiGi.Node.PostgreSQL.Classes.NodePostgreSQLConverterManager'></a>

## NodePostgreSQLConverterManager Class

Holds the converters of the database `node_main`\.

```csharp
public class NodePostgreSQLConverterManager : DiGi.PostgreSQL.Classes.PostgreSQLConverterManager<DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1')[INodePostgreSQLConverter](DiGi.Node.PostgreSQL.Interfaces.md#DiGi.Node.PostgreSQL.Interfaces.INodePostgreSQLConverter 'DiGi\.Node\.PostgreSQL\.Interfaces\.INodePostgreSQLConverter')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1') → NodePostgreSQLConverterManager

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult'></a>

## NodeReconcileResult Class

What one reconciliation of the accounts changed\.

```csharp
public class NodeReconcileResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeReconcileResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.NodeReconcileResult(int,int,int,int)'></a>

## NodeReconcileResult\(int, int, int, int\) Constructor

Initializes a new instance of the [NodeReconcileResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeReconcileResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeReconcileResult') class\.

```csharp
public NodeReconcileResult(int missingCount, int restoredCount, int releasedCount, int deletedCount);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.NodeReconcileResult(int,int,int,int).missingCount'></a>

`missingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The accounts newly found missing\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.NodeReconcileResult(int,int,int,int).restoredCount'></a>

`restoredCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The missing accounts that are back\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.NodeReconcileResult(int,int,int,int).releasedCount'></a>

`releasedCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The accounts whose machines, grants and unfinished jobs were ended after the grace\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.NodeReconcileResult(int,int,int,int).deletedCount'></a>

`deletedCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The accounts whose remaining data was deleted\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.DeletedCount'></a>

## NodeReconcileResult\.DeletedCount Property

Gets the accounts whose remaining data was deleted\.

```csharp
public int DeletedCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.MissingCount'></a>

## NodeReconcileResult\.MissingCount Property

Gets the accounts newly found missing\.

```csharp
public int MissingCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.ReleasedCount'></a>

## NodeReconcileResult\.ReleasedCount Property

Gets the accounts whose machines, grants and unfinished jobs were ended after the grace\.

```csharp
public int ReleasedCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeReconcileResult.RestoredCount'></a>

## NodeReconcileResult\.RestoredCount Property

Gets the missing accounts that are back\.

```csharp
public int RestoredCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult'></a>

## NodeRetentionResult Class

What one pass of the retention clean\-up deleted\.

```csharp
public class NodeRetentionResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeRetentionResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int)'></a>

## NodeRetentionResult\(int, int, int, int, int, int, int, int, int, int\) Constructor

Initializes a new instance of the [NodeRetentionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeRetentionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeRetentionResult') class\.

```csharp
public NodeRetentionResult(int jobCount, int noticeCount, int eventCount, int nodeCount, int accessCount, int packageCount, int sessionCount, int pairingCount, int alarmCount, int workflowCount);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The finished jobs outside workflows deleted, with their logs and claim history\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).noticeCount'></a>

`noticeCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The jobs whose creators were told that they will be deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).eventCount'></a>

`eventCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The events deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).nodeCount'></a>

`nodeCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The revoked machines deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).accessCount'></a>

`accessCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The ended grants and invitations deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).packageCount'></a>

`packageCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The withdrawn scripts of users deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).sessionCount'></a>

`sessionCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The expired sessions deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).pairingCount'></a>

`pairingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The finished pairings deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).alarmCount'></a>

`alarmCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The operator alarms deleted\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeRetentionResult(int,int,int,int,int,int,int,int,int,int).workflowCount'></a>

`workflowCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The finished workflows deleted, with their jobs\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.AccessCount'></a>

## NodeRetentionResult\.AccessCount Property

Gets the ended grants and invitations deleted\.

```csharp
public int AccessCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.AlarmCount'></a>

## NodeRetentionResult\.AlarmCount Property

Gets the operator alarms deleted\.

```csharp
public int AlarmCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.EventCount'></a>

## NodeRetentionResult\.EventCount Property

Gets the events deleted\.

```csharp
public int EventCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.JobCount'></a>

## NodeRetentionResult\.JobCount Property

Gets the finished jobs outside workflows deleted, with their logs and claim history\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NodeCount'></a>

## NodeRetentionResult\.NodeCount Property

Gets the revoked machines deleted\.

```csharp
public int NodeCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.NoticeCount'></a>

## NodeRetentionResult\.NoticeCount Property

Gets the jobs whose creators were told that they will be deleted\.

```csharp
public int NoticeCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.PackageCount'></a>

## NodeRetentionResult\.PackageCount Property

Gets the withdrawn scripts of users deleted\.

```csharp
public int PackageCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.PairingCount'></a>

## NodeRetentionResult\.PairingCount Property

Gets the finished pairings deleted\.

```csharp
public int PairingCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.SessionCount'></a>

## NodeRetentionResult\.SessionCount Property

Gets the expired sessions deleted\.

```csharp
public int SessionCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeRetentionResult.WorkflowCount'></a>

## NodeRetentionResult\.WorkflowCount Property

Gets the finished workflows deleted, with their jobs\.

```csharp
public int WorkflowCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult'></a>

## NodeServerStepSourceResult Class

The job of a workflow that produced an artifact a server step was given: which machine ran it, with which values and from which inputs\. A sink trusts this and never what the artifact says about itself \(07 §6\)\.

```csharp
public class NodeServerStepSourceResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepSourceResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string)'></a>

## NodeServerStepSourceResult\(string, Guid, Nullable\<Guid\>, string, IReadOnlyList\<string\>, Nullable\<int\>, string\) Constructor

Initializes a new instance of the [NodeServerStepSourceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepSourceResult') class\.

```csharp
public NodeServerStepSourceResult(string sha256, System.Guid jobId, System.Nullable<System.Guid> nodeId, string inputJson, System.Collections.Generic.IReadOnlyList<string> sha256s_Input, System.Nullable<int> solverVersion, string email);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The produced artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job of the workflow that holds it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine that computed it, or null when it is not known\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).inputJson'></a>

`inputJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

What the job was given, as stored\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).sha256s_Input'></a>

`sha256s_Input` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The artifacts the job took\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).solverVersion'></a>

`solverVersion` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The solver version the script of the job declares, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeServerStepSourceResult(string,System.Guid,System.Nullable_System.Guid_,string,System.Collections.Generic.IReadOnlyList_string_,System.Nullable_int_,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail of the account that started the workflow\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.Email'></a>

## NodeServerStepSourceResult\.Email Property

Gets the e\-mail of the account that started the workflow\.

```csharp
public string Email { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.InputJson'></a>

## NodeServerStepSourceResult\.InputJson Property

Gets what the job was given, as stored: a `NodeStepRequest`\.

```csharp
public string InputJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.JobId'></a>

## NodeServerStepSourceResult\.JobId Property

Gets the job of the workflow that holds the artifact\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.NodeId'></a>

## NodeServerStepSourceResult\.NodeId Property

Gets the machine that computed the artifact\. For a result taken from an earlier run it is the machine of that run; null when that run is no longer known\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.Sha256'></a>

## NodeServerStepSourceResult\.Sha256 Property

Gets the produced artifact\.

```csharp
public string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.Sha256s_Input'></a>

## NodeServerStepSourceResult\.Sha256s\_Input Property

Gets the artifacts the job took\.

```csharp
public System.Collections.Generic.IReadOnlyList<string> Sha256s_Input { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepSourceResult.SolverVersion'></a>

## NodeServerStepSourceResult\.SolverVersion Property

Gets the solver version the script of the job declares, or null when it declares none\.

```csharp
public System.Nullable<int> SolverVersion { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult'></a>

## NodeServerStepStartResult Class

A step of a workflow that the server runs now, with what it works on\.

```csharp
public class NodeServerStepStartResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeServerStepStartResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool)'></a>

## NodeServerStepStartResult\(int, NodeJobReason, string, IReadOnlyDictionary\<string,List\<string\>\>, bool\) Constructor

Initializes a new instance of the [NodeServerStepStartResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeServerStepStartResult') class\.

```csharp
public NodeServerStepStartResult(int userId, DiGi.Node.Enums.NodeJobReason nodeJobReason, string parametersJson, System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>> inputs, bool isTrial=false);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that owns the workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the step cannot run, or Undefined\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters of the step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool).inputs'></a>

`inputs` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The ids of the artifacts of each input, in their order\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.NodeServerStepStartResult(int,DiGi.Node.Enums.NodeJobReason,string,System.Collections.Generic.IReadOnlyDictionary_string,System.Collections.Generic.List_string__,bool).isTrial'></a>

`isTrial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the workflow is a trial run\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.Inputs'></a>

## NodeServerStepStartResult\.Inputs Property

Gets the ids of the artifacts of each input, in their order\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,System.Collections.Generic.List<string>> Inputs { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.ParametersJson'></a>

## NodeServerStepStartResult\.ParametersJson Property

Gets the parameters of the step\.

```csharp
public string ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.Reason'></a>

## NodeServerStepStartResult\.Reason Property

Gets why the step cannot run, or Undefined\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.PostgreSQL.Classes.NodeServerStepStartResult.UserId'></a>

## NodeServerStepStartResult\.UserId Property

Gets the account that owns the workflow\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult'></a>

## NodeSessionLookupResult Class

The answer to a lookup of a session token: the machine of the live session and the hash of the public key that signed it\.

```csharp
public class NodeSessionLookupResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSessionLookupResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult.NodeSessionLookupResult(DiGi.Node.Classes.Node,string)'></a>

## NodeSessionLookupResult\(Node, string\) Constructor

Initializes a new instance of the [NodeSessionLookupResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSessionLookupResult') class\.

```csharp
public NodeSessionLookupResult(DiGi.Node.Classes.Node node, string? keyPublicHash);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult.NodeSessionLookupResult(DiGi.Node.Classes.Node,string).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine the session belongs to\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult.NodeSessionLookupResult(DiGi.Node.Classes.Node,string).keyPublicHash'></a>

`keyPublicHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The hash of the public key that signed the session, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult.KeyPublicHash'></a>

## NodeSessionLookupResult\.KeyPublicHash Property

Gets the identity of the public key that signed the session: the SHA\-256 \(hexadecimal\) of the key text, as `DiGi.Node.Query.KeyPublicHash` computes it, or null\.

```csharp
public string? KeyPublicHash { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult.Node'></a>

## NodeSessionLookupResult\.Node Property

Gets the machine the session belongs to\.

```csharp
public DiGi.Node.Classes.Node Node { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult'></a>

## NodeSettingChangeResult Class

The answer to a change of a setting\.

```csharp
public class NodeSettingChangeResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSettingChangeResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.NodeSettingChangeResult(DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome,System.Collections.Generic.IEnumerable_string_,System.Nullable_System.DateTimeOffset_)'></a>

## NodeSettingChangeResult\(NodeSettingChangeOutcome, IEnumerable\<string\>, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeSettingChangeResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSettingChangeResult') class\.

```csharp
public NodeSettingChangeResult(DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome outcome, System.Collections.Generic.IEnumerable<string>? conflictKeys=null, System.Nullable<System.DateTimeOffset> effectiveAt=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.NodeSettingChangeResult(DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome,System.Collections.Generic.IEnumerable_string_,System.Nullable_System.DateTimeOffset_).outcome'></a>

`outcome` [NodeSettingChangeOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeSettingChangeOutcome')

What became of the change\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.NodeSettingChangeResult(DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome,System.Collections.Generic.IEnumerable_string_,System.Nullable_System.DateTimeOffset_).conflictKeys'></a>

`conflictKeys` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The two keys of the pair the value would break, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.NodeSettingChangeResult(DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome,System.Collections.Generic.IEnumerable_string_,System.Nullable_System.DateTimeOffset_).effectiveAt'></a>

`effectiveAt` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time from which a delayed value counts, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.ConflictKeys'></a>

## NodeSettingChangeResult\.ConflictKeys Property

Gets the two keys of the pair the value would break, the one that must not be above the other first, or null\.

```csharp
public System.Collections.Generic.List<string>? ConflictKeys { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.EffectiveAt'></a>

## NodeSettingChangeResult\.EffectiveAt Property

Gets the time from which a delayed value counts, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> EffectiveAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSettingChangeResult.Outcome'></a>

## NodeSettingChangeResult\.Outcome Property

Gets what became of the change\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome Outcome { get; }
```

#### Property Value
[NodeSettingChangeOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeSettingChangeOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace'></a>

## NodeStartupGrace Class

The time after a start of the server, or after the service is turned on again, in which a silent machine is not yet taken as gone \(16 §7\.1\)\.

It is measured on the process's stopwatch, so a change of the machine's clock does not move it.

```csharp
public class NodeStartupGrace
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStartupGrace
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace.NodeStartupGrace(System.Nullable_System.TimeSpan_)'></a>

## NodeStartupGrace\(Nullable\<TimeSpan\>\) Constructor

Initializes a new instance of the [NodeStartupGrace](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStartupGrace 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStartupGrace') class\. The grace starts now\.

```csharp
public NodeStartupGrace(System.Nullable<System.TimeSpan> duration=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace.NodeStartupGrace(System.Nullable_System.TimeSpan_).duration'></a>

`duration` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

How long it lasts, or null for [DiGi\.Node\.Constants\.Duration\.StartGrace](https://learn.microsoft.com/en-us/dotnet/api/digi.node.constants.duration.startgrace 'DiGi\.Node\.Constants\.Duration\.StartGrace')\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace.EndsAt'></a>

## NodeStartupGrace\.EndsAt Property

Gets the time at which the grace ends, or null when it has ended\.

```csharp
public System.Nullable<System.DateTimeOffset> EndsAt { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace.IsActive'></a>

## NodeStartupGrace\.IsActive Property

Gets the answer whether the grace still runs\.

```csharp
public bool IsActive { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')
### Methods

<a name='DiGi.Node.PostgreSQL.Classes.NodeStartupGrace.Restart()'></a>

## NodeStartupGrace\.Restart\(\) Method

Starts the grace again, when the service is turned on again\.

```csharp
public void Restart();
```

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult'></a>

## NodeStopResult Class

The answer to a stop of the service or of one package, or to the end of a stop\.

```csharp
public class NodeStopResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeStopResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult.NodeStopResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int)'></a>

## NodeStopResult\(NodeTransitionOutcome, int\) Constructor

Initializes a new instance of the [NodeStopResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeStopResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeStopResult') class\.

```csharp
public NodeStopResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome outcome, int jobCount=0);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult.NodeStopResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int).outcome'></a>

`outcome` [NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

What became of the request\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult.NodeStopResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,int).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs it ended\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult.JobCount'></a>

## NodeStopResult\.JobCount Property

Gets the number of jobs the stop ended\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeStopResult.Outcome'></a>

## NodeStopResult\.Outcome Property

Gets what became of the request\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome { get; }
```

#### Property Value
[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepLock'></a>

## NodeSweepLock Class

The lock of one timer pass: an open transaction that holds the advisory lock\. Disposing it ends the transaction, which releases the lock; a lost connection releases it too\.

```csharp
public sealed class NodeSweepLock : System.IAsyncDisposable
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSweepLock

Implements [System\.IAsyncDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.iasyncdisposable 'System\.IAsyncDisposable')
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepLock.NodeSweepLock(Npgsql.NpgsqlConnection,Npgsql.NpgsqlTransaction)'></a>

## NodeSweepLock\(NpgsqlConnection, NpgsqlTransaction\) Constructor

Initializes a new instance of the [NodeSweepLock](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepLock 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepLock') class\.

```csharp
public NodeSweepLock(Npgsql.NpgsqlConnection npgsqlConnection, Npgsql.NpgsqlTransaction npgsqlTransaction);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepLock.NodeSweepLock(Npgsql.NpgsqlConnection,Npgsql.NpgsqlTransaction).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection that holds the lock\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepLock.NodeSweepLock(Npgsql.NpgsqlConnection,Npgsql.NpgsqlTransaction).npgsqlTransaction'></a>

`npgsqlTransaction` [Npgsql\.NpgsqlTransaction](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqltransaction 'Npgsql\.NpgsqlTransaction')

The transaction that holds the lock\.
### Methods

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepLock.DisposeAsync()'></a>

## NodeSweepLock\.DisposeAsync\(\) Method

Releases the lock and closes its connection\.

```csharp
public System.Threading.Tasks.ValueTask DisposeAsync();
```

Implements [DisposeAsync\(\)](https://learn.microsoft.com/en-us/dotnet/api/system.iasyncdisposable.disposeasync 'System\.IAsyncDisposable\.DisposeAsync')

#### Returns
[System\.Threading\.Tasks\.ValueTask](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.valuetask 'System\.Threading\.Tasks\.ValueTask')  
A task that completes when the lock is released\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult'></a>

## NodeSweepResult Class

What one pass of the sweep changed\.

```csharp
public class NodeSweepResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeSweepResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool)'></a>

## NodeSweepResult\(int, int, int, int, int, bool\) Constructor

Initializes a new instance of the [NodeSweepResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeSweepResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeSweepResult') class\.

```csharp
public NodeSweepResult(int leaseCount, int windowCount, int approvalCount, int unrunnableCount, int waitingCount, bool hasMore);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).leaseCount'></a>

`leaseCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The jobs whose lease ran out\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).windowCount'></a>

`windowCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The interrupted jobs returned to the queue or expired after their window\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).approvalCount'></a>

`approvalCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The requests nobody answered in time\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).unrunnableCount'></a>

`unrunnableCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The waiting jobs whose package or machine is gone\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).waitingCount'></a>

`waitingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The jobs that waited too long for a machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.NodeSweepResult(int,int,int,int,int,bool).hasMore'></a>

`hasMore` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when a batch was full, so another pass may find more\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.ApprovalCount'></a>

## NodeSweepResult\.ApprovalCount Property

Gets the requests nobody answered in time\.

```csharp
public int ApprovalCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.HasMore'></a>

## NodeSweepResult\.HasMore Property

Gets the answer whether a batch was full, so another pass may find more\.

```csharp
public bool HasMore { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.LeaseCount'></a>

## NodeSweepResult\.LeaseCount Property

Gets the jobs whose lease ran out\.

```csharp
public int LeaseCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.UnrunnableCount'></a>

## NodeSweepResult\.UnrunnableCount Property

Gets the waiting jobs whose package or machine is gone\.

```csharp
public int UnrunnableCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.WaitingCount'></a>

## NodeSweepResult\.WaitingCount Property

Gets the jobs that waited too long for a machine\.

```csharp
public int WaitingCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeSweepResult.WindowCount'></a>

## NodeSweepResult\.WindowCount Property

Gets the interrupted jobs returned to the queue or expired after their window\.

```csharp
public int WindowCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult'></a>

## NodeTransitionResult Class

The answer to a change of the state of a job\.

```csharp
public class NodeTransitionResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeTransitionResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,DiGi.Node.Classes.NodeJob,bool,DiGi.Node.Enums.NodeJobReason)'></a>

## NodeTransitionResult\(NodeTransitionOutcome, NodeJob, bool, NodeJobReason\) Constructor

Initializes a new instance of the [NodeTransitionResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeTransitionResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeTransitionResult') class\.

```csharp
public NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome outcome, DiGi.Node.Classes.NodeJob? nodeJob=null, bool cancel=false, DiGi.Node.Enums.NodeJobReason nodeJobReason=DiGi.Node.Enums.NodeJobReason.Undefined);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,DiGi.Node.Classes.NodeJob,bool,DiGi.Node.Enums.NodeJobReason).outcome'></a>

`outcome` [NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

What became of the change\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,DiGi.Node.Classes.NodeJob,bool,DiGi.Node.Enums.NodeJobReason).nodeJob'></a>

`nodeJob` [DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

The job after the change, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,DiGi.Node.Classes.NodeJob,bool,DiGi.Node.Enums.NodeJobReason).cancel'></a>

`cancel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the machine must stop the worker of this claim\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeTransitionResult(DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome,DiGi.Node.Classes.NodeJob,bool,DiGi.Node.Enums.NodeJobReason).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the machine must stop it\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.Cancel'></a>

## NodeTransitionResult\.Cancel Property

Gets the answer whether the machine must stop the worker of this claim\.

```csharp
public bool Cancel { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeJob'></a>

## NodeTransitionResult\.NodeJob Property

Gets the job after the change, or null\.

```csharp
public DiGi.Node.Classes.NodeJob? NodeJob { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.NodeJobReason'></a>

## NodeTransitionResult\.NodeJobReason Property

Gets why the machine must stop the worker\.

```csharp
public DiGi.Node.Enums.NodeJobReason NodeJobReason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.PostgreSQL.Classes.NodeTransitionResult.Outcome'></a>

## NodeTransitionResult\.Outcome Property

Gets what became of the change\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome Outcome { get; }
```

#### Property Value
[NodeTransitionOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeTransitionOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeTransitionOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult'></a>

## NodeUserMachineResult Class

One machine an account may use, with the account's own grant on it and what the machine holds now: the input of the machine list, the fit routes and the head start \(04 §3\.4, §6\)\.

```csharp
public class NodeUserMachineResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeUserMachineResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int)'></a>

## NodeUserMachineResult\(Node, NodeAccessRole, bool, bool, bool, int, List\<NodeJob\>, int, int\) Constructor

Initializes a new instance of the [NodeUserMachineResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeUserMachineResult') class\.

```csharp
public NodeUserMachineResult(DiGi.Node.Classes.Node node, DiGi.Node.Enums.NodeAccessRole role, bool isDefault, bool allowUserPackages, bool allowWrite, int queuedJobs, System.Collections.Generic.List<DiGi.Node.Classes.NodeJob>? nodeJobs, int reservedThreads, int reservedMemoryMiB);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).node'></a>

`node` [DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

The machine as the server holds it, with everything its owner may see\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).role'></a>

`role` [DiGi\.Node\.Enums\.NodeAccessRole](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeaccessrole 'DiGi\.Node\.Enums\.NodeAccessRole')

The role of the account on the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether it is the account's default machine \(D58\)\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).allowUserPackages'></a>

`allowUserPackages` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the account's own scripts may run on it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).allowWrite'></a>

`allowWrite` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether the account allowed a script to write on it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).queuedJobs'></a>

`queuedJobs` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The queued jobs that name the machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).nodeJobs'></a>

`nodeJobs` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The jobs the machine holds, interrupted ones included\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).reservedThreads'></a>

`reservedThreads` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The threads of the budget the running jobs hold\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeUserMachineResult(DiGi.Node.Classes.Node,DiGi.Node.Enums.NodeAccessRole,bool,bool,bool,int,System.Collections.Generic.List_DiGi.Node.Classes.NodeJob_,int,int).reservedMemoryMiB'></a>

`reservedMemoryMiB` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The memory of the budget the running jobs hold in MiB\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.AllowUserPackages'></a>

## NodeUserMachineResult\.AllowUserPackages Property

Gets the answer whether the account's own scripts may run on the machine\.

```csharp
public bool AllowUserPackages { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.AllowWrite'></a>

## NodeUserMachineResult\.AllowWrite Property

Gets the answer whether the account allowed a script to write on the machine\.

```csharp
public bool AllowWrite { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.IsDefault'></a>

## NodeUserMachineResult\.IsDefault Property

Gets the answer whether it is the account's default machine\.

```csharp
public bool IsDefault { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.Node'></a>

## NodeUserMachineResult\.Node Property

Gets the machine as the server holds it, with everything its owner may see\.

```csharp
public DiGi.Node.Classes.Node Node { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.Node](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.node 'DiGi\.Node\.Classes\.Node')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.NodeJobs'></a>

## NodeUserMachineResult\.NodeJobs Property

Gets the jobs the machine holds, interrupted ones included\.

```csharp
public System.Collections.Generic.List<DiGi.Node.Classes.NodeJob> NodeJobs { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.Node\.Classes\.NodeJob](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodejob 'DiGi\.Node\.Classes\.NodeJob')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.QueuedJobs'></a>

## NodeUserMachineResult\.QueuedJobs Property

Gets the number of queued jobs that name the machine\.

```csharp
public int QueuedJobs { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.ReservedMemoryMiB'></a>

## NodeUserMachineResult\.ReservedMemoryMiB Property

Gets the memory of the budget the running jobs hold in MiB\.

```csharp
public int ReservedMemoryMiB { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.ReservedThreads'></a>

## NodeUserMachineResult\.ReservedThreads Property

Gets the threads of the budget the running jobs hold\.

```csharp
public int ReservedThreads { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.Role'></a>

## NodeUserMachineResult\.Role Property

Gets the role of the account on the machine\.

```csharp
public DiGi.Node.Enums.NodeAccessRole Role { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeAccessRole](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeaccessrole 'DiGi\.Node\.Enums\.NodeAccessRole')

<a name='DiGi.Node.PostgreSQL.Classes.NodeUserMachineResult.RunningJobCount'></a>

## NodeUserMachineResult\.RunningJobCount Property

Gets the number of jobs the machine runs now: claimed, running or waiting for a cancellation\.

```csharp
public int RunningJobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult'></a>

## NodeWaitingJobResult Class

A queued job that has waited long enough to be checked for a machine that can start it\.

```csharp
public class NodeWaitingJobResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWaitingJobResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset)'></a>

## NodeWaitingJobResult\(Guid, int, Guid, NodeJobTarget, Nullable\<Guid\>, List\<Guid\>, DateTimeOffset\) Constructor

Initializes a new instance of the [NodeWaitingJobResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingJobResult') class\.

```csharp
public NodeWaitingJobResult(System.Guid jobId, int userId, System.Guid packageId, DiGi.Node.Enums.NodeJobTarget target, System.Nullable<System.Guid> nodeId, System.Collections.Generic.List<System.Guid>? allowedNodeIds, System.DateTimeOffset waitingSince);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).jobId'></a>

`jobId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The job\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that created it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).packageId'></a>

`packageId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The script it runs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).target'></a>

`target` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The choice of machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The named machine, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).allowedNodeIds'></a>

`allowedNodeIds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The machines it may run on, or null for any\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeWaitingJobResult(System.Guid,int,System.Guid,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_,System.DateTimeOffset).waitingSince'></a>

`waitingSince` [System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

When it last began to wait\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.AllowedNodeIds'></a>

## NodeWaitingJobResult\.AllowedNodeIds Property

Gets the machines the job may run on, or null for any\.

```csharp
public System.Collections.Generic.List<System.Guid>? AllowedNodeIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.JobId'></a>

## NodeWaitingJobResult\.JobId Property

Gets the job\.

```csharp
public System.Guid JobId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.NodeId'></a>

## NodeWaitingJobResult\.NodeId Property

Gets the named machine, or null\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.PackageId'></a>

## NodeWaitingJobResult\.PackageId Property

Gets the script the job runs\.

```csharp
public System.Guid PackageId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.Target'></a>

## NodeWaitingJobResult\.Target Property

Gets the choice of machine\.

```csharp
public DiGi.Node.Enums.NodeJobTarget Target { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.UserId'></a>

## NodeWaitingJobResult\.UserId Property

Gets the account that created the job\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingJobResult.WaitingSince'></a>

## NodeWaitingJobResult\.WaitingSince Property

Gets the time the job last began to wait\.

```csharp
public System.DateTimeOffset WaitingSince { get; }
```

#### Property Value
[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult'></a>

## NodeWaitingWorkflowResult Class

A running workflow that has jobs left and none on a machine, to be checked for a machine that can start one\.

```csharp
public class NodeWaitingWorkflowResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWaitingWorkflowResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_)'></a>

## NodeWaitingWorkflowResult\(Guid, int, List\<Guid\>, NodeJobTarget, Nullable\<Guid\>, List\<Guid\>\) Constructor

Initializes a new instance of the [NodeWaitingWorkflowResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWaitingWorkflowResult') class\.

```csharp
public NodeWaitingWorkflowResult(System.Guid workflowId, int userId, System.Collections.Generic.List<System.Guid> packageIds, DiGi.Node.Enums.NodeJobTarget target, System.Nullable<System.Guid> nodeId, System.Collections.Generic.List<System.Guid>? allowedNodeIds);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).workflowId'></a>

`workflowId` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).userId'></a>

`userId` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The account that owns it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).packageIds'></a>

`packageIds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The scripts of its queued jobs, each once; empty when every job left waits for its own machine to come back\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).target'></a>

`target` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

The choice of machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The named machine, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeWaitingWorkflowResult(System.Guid,int,System.Collections.Generic.List_System.Guid_,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,System.Collections.Generic.List_System.Guid_).allowedNodeIds'></a>

`allowedNodeIds` [System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

The machines it may run on, or null for any\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.AllowedNodeIds'></a>

## NodeWaitingWorkflowResult\.AllowedNodeIds Property

Gets the machines the workflow may run on, or null for any\.

```csharp
public System.Collections.Generic.List<System.Guid>? AllowedNodeIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.NodeId'></a>

## NodeWaitingWorkflowResult\.NodeId Property

Gets the named machine, or null\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.PackageIds'></a>

## NodeWaitingWorkflowResult\.PackageIds Property

Gets the scripts of the queued jobs, each once\. It is empty when every job left waits for its own machine to come back\.

```csharp
public System.Collections.Generic.List<System.Guid> PackageIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.Target'></a>

## NodeWaitingWorkflowResult\.Target Property

Gets the choice of machine\.

```csharp
public DiGi.Node.Enums.NodeJobTarget Target { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.UserId'></a>

## NodeWaitingWorkflowResult\.UserId Property

Gets the account that owns the workflow\.

```csharp
public int UserId { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWaitingWorkflowResult.WorkflowId'></a>

## NodeWaitingWorkflowResult\.WorkflowId Property

Gets the workflow\.

```csharp
public System.Guid WorkflowId { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult'></a>

## NodeWorkflowAdvanceResult Class

What a look at a workflow changed\.

```csharp
public class NodeWorkflowAdvanceResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowAdvanceResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_)'></a>

## NodeWorkflowAdvanceResult\(NodeWorkflowStatus, NodeJobReason, int, IReadOnlyList\<Guid\>, string, bool, IReadOnlyDictionary\<string,string\>\) Constructor

Initializes a new instance of the [NodeWorkflowAdvanceResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowAdvanceResult') class\.

```csharp
public NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus nodeWorkflowStatus, DiGi.Node.Enums.NodeJobReason nodeJobReason=DiGi.Node.Enums.NodeJobReason.Undefined, int jobCount=0, System.Collections.Generic.IReadOnlyList<System.Guid>? nodeIds=null, string? collectionSha256=null, bool hasHeadStart=false, System.Collections.Generic.IReadOnlyDictionary<string,string>? serverSteps=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).nodeWorkflowStatus'></a>

`nodeWorkflowStatus` [DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')

The status of the workflow, or Undefined when nothing could be done\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why it ended\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs that now wait for a machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).nodeIds'></a>

`nodeIds` [System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

The machines whose jobs were cancelled\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).collectionSha256'></a>

`collectionSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The collection to take apart before the next look, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).hasHeadStart'></a>

`hasHeadStart` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when one machine may take the new job before the others\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeWorkflowAdvanceResult(DiGi.Node.Enums.NodeWorkflowStatus,DiGi.Node.Enums.NodeJobReason,int,System.Collections.Generic.IReadOnlyList_System.Guid_,string,bool,System.Collections.Generic.IReadOnlyDictionary_string,string_).serverSteps'></a>

`serverSteps` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The steps the server itself runs that are ready: their names and versions by the ids of the steps\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.CollectionSha256'></a>

## NodeWorkflowAdvanceResult\.CollectionSha256 Property

Gets the collection to take apart before the next look, or null\.

```csharp
public string? CollectionSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.HasHeadStart'></a>

## NodeWorkflowAdvanceResult\.HasHeadStart Property

Gets the answer whether one machine may take the new job before the others\.

```csharp
public bool HasHeadStart { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.JobCount'></a>

## NodeWorkflowAdvanceResult\.JobCount Property

Gets the number of jobs that now wait for a machine\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.NodeIds'></a>

## NodeWorkflowAdvanceResult\.NodeIds Property

Gets the machines whose jobs were cancelled\.

```csharp
public System.Collections.Generic.IReadOnlyList<System.Guid> NodeIds { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyList&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1 'System\.Collections\.Generic\.IReadOnlyList\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.Reason'></a>

## NodeWorkflowAdvanceResult\.Reason Property

Gets why it ended\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.ServerSteps'></a>

## NodeWorkflowAdvanceResult\.ServerSteps Property

Gets the steps the server itself runs that are ready: their names and versions by the ids of the steps\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,string> ServerSteps { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowAdvanceResult.Status'></a>

## NodeWorkflowAdvanceResult\.Status Property

Gets the status of the workflow, or Undefined when nothing could be done\.

```csharp
public DiGi.Node.Enums.NodeWorkflowStatus Status { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeWorkflowStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstatus 'DiGi\.Node\.Enums\.NodeWorkflowStatus')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement'></a>

## NodeWorkflowElement Class

One element of a collection as an artifact of its own, made when a step runs over the collection \(18 §5\.2\)\.

```csharp
public class NodeWorkflowElement
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowElement
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string)'></a>

## NodeWorkflowElement\(string, string, string, long, long, string\) Constructor

Initializes a new instance of the [NodeWorkflowElement](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement') class\.

```csharp
public NodeWorkflowElement(string sha256, string typeName, string storedSha256, long storedBytes, long contentBytes, string path);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).sha256'></a>

`sha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the artifact\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).typeName'></a>

`typeName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The type of the element, without the name of its assembly\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).storedSha256'></a>

`storedSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the compressed file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).storedBytes'></a>

`storedBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the compressed file\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).contentBytes'></a>

`contentBytes` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The size of the content\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.NodeWorkflowElement(string,string,string,long,long,string).path'></a>

`path` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The place of the file until the step expands\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.ContentBytes'></a>

## NodeWorkflowElement\.ContentBytes Property

Gets the size of the content\.

```csharp
public long ContentBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.Path'></a>

## NodeWorkflowElement\.Path Property

Gets the place of the file until the step expands\.

```csharp
public string Path { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.Sha256'></a>

## NodeWorkflowElement\.Sha256 Property

Gets the id of the artifact\.

```csharp
public string Sha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.StoredBytes'></a>

## NodeWorkflowElement\.StoredBytes Property

Gets the size of the compressed file\.

```csharp
public long StoredBytes { get; }
```

#### Property Value
[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.StoredSha256'></a>

## NodeWorkflowElement\.StoredSha256 Property

Gets the SHA\-256 of the compressed file\.

```csharp
public string StoredSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement.TypeName'></a>

## NodeWorkflowElement\.TypeName Property

Gets the type of the element, without the name of its assembly\.

```csharp
public string TypeName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult'></a>

## NodeWorkflowExpandResult Class

What became of the expansion of one step\.

```csharp
public class NodeWorkflowExpandResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowExpandResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_)'></a>

## NodeWorkflowExpandResult\(NodeJobReason, int, string, bool, Nullable\<long\>\) Constructor

Initializes a new instance of the [NodeWorkflowExpandResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowExpandResult') class\.

```csharp
public NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason nodeJobReason, int jobCount=0, string? collectionSha256=null, bool hasHeadStart=false, System.Nullable<long> refusedJobCount=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_).nodeJobReason'></a>

`nodeJobReason` [DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

Why the workflow must fail, or Undefined\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_).jobCount'></a>

`jobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of jobs that now wait for a machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_).collectionSha256'></a>

`collectionSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The collection to take apart first, or null\. Nothing was stored then\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_).hasHeadStart'></a>

`hasHeadStart` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when one machine may take the new job before the others\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.NodeWorkflowExpandResult(DiGi.Node.Enums.NodeJobReason,int,string,bool,System.Nullable_long_).refusedJobCount'></a>

`refusedJobCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of jobs the step would have made when that was too many, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.CollectionSha256'></a>

## NodeWorkflowExpandResult\.CollectionSha256 Property

Gets the collection to take apart first, or null\. Nothing was stored then\.

```csharp
public string? CollectionSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.HasHeadStart'></a>

## NodeWorkflowExpandResult\.HasHeadStart Property

Gets the answer whether one machine may take the new job before the others\.

```csharp
public bool HasHeadStart { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.JobCount'></a>

## NodeWorkflowExpandResult\.JobCount Property

Gets the number of jobs that now wait for a machine\.

```csharp
public int JobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.Reason'></a>

## NodeWorkflowExpandResult\.Reason Property

Gets why the workflow must fail, or Undefined\.

```csharp
public DiGi.Node.Enums.NodeJobReason Reason { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobReason](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobreason 'DiGi\.Node\.Enums\.NodeJobReason')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowExpandResult.RefusedJobCount'></a>

## NodeWorkflowExpandResult\.RefusedJobCount Property

Gets the number of jobs the step would have made when that was too many, or null\.

```csharp
public System.Nullable<long> RefusedJobCount { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles'></a>

## NodeWorkflowFiles Class

The files of the artifacts as the database part of a workflow needs them: it never opens one itself\.

```csharp
public class NodeWorkflowFiles
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowFiles
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.NodeWorkflowFiles(System.Func_string,bool_,System.Func_DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement,bool,bool_)'></a>

## NodeWorkflowFiles\(Func\<string,bool\>, Func\<NodeWorkflowElement,bool,bool\>\) Constructor

Initializes a new instance of the [NodeWorkflowFiles](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowFiles') class\.

```csharp
public NodeWorkflowFiles(System.Func<string,bool> func_Exists, System.Func<DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement,bool,bool> func_Place);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.NodeWorkflowFiles(System.Func_string,bool_,System.Func_DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement,bool,bool_).func_Exists'></a>

`func_Exists` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Tells whether the file of an artifact is there\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.NodeWorkflowFiles(System.Func_string,bool_,System.Func_DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement,bool,bool_).func_Place'></a>

`func_Place` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[NodeWorkflowElement](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

Puts the file of an element at its place, given whether the element has a row already\. It answers false when the file was there\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.Elements'></a>

## NodeWorkflowFiles\.Elements Property

Gets the collections taken apart so far: the elements by the id of the collection, or null for one whose file is gone\.

```csharp
public System.Collections.Generic.Dictionary<string,System.Collections.Generic.List<DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement>?> Elements { get; }
```

#### Property Value
[System\.Collections\.Generic\.Dictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[NodeWorkflowElement](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2 'System\.Collections\.Generic\.Dictionary\`2')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.Exists'></a>

## NodeWorkflowFiles\.Exists Property

Gets the function that tells whether the file of an artifact is there\.

```csharp
public System.Func<string,bool> Exists { get; }
```

#### Property Value
[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowFiles.Place'></a>

## NodeWorkflowFiles\.Place Property

Gets the function that puts the file of an element at its place\.

```csharp
public System.Func<DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement,bool,bool> Place { get; }
```

#### Property Value
[System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[NodeWorkflowElement](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowElement 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowElement')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-3 'System\.Func\`3')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult'></a>

## NodeWorkflowInsertResult Class

What became of the start of a workflow\.

```csharp
public class NodeWorkflowInsertResult
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowInsertResult
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult.NodeWorkflowInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_)'></a>

## NodeWorkflowInsertResult\(NodeInsertOutcome, Nullable\<Guid\>\) Constructor

Initializes a new instance of the [NodeWorkflowInsertResult](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowInsertResult') class\.

```csharp
public NodeWorkflowInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome outcome, System.Nullable<System.Guid> workflowId=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult.NodeWorkflowInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_).outcome'></a>

`outcome` [NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')

What happened\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult.NodeWorkflowInsertResult(DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome,System.Nullable_System.Guid_).workflowId'></a>

`workflowId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the workflow, the first one for a repeated request, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult.Outcome'></a>

## NodeWorkflowInsertResult\.Outcome Property

Gets what happened\.

```csharp
public DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome Outcome { get; }
```

#### Property Value
[NodeInsertOutcome](DiGi.Node.PostgreSQL.Enums.md#DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome 'DiGi\.Node\.PostgreSQL\.Enums\.NodeInsertOutcome')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowInsertResult.WorkflowId'></a>

## NodeWorkflowInsertResult\.WorkflowId Property

Gets the id of the workflow, the first one for a repeated request, or null\.

```csharp
public System.Nullable<System.Guid> WorkflowId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun'></a>

## NodeWorkflowRun Class

A run of a workflow, as it is stored: who started it, its definition and its parameters\.

```csharp
public class NodeWorkflowRun
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowRun
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate)'></a>

## NodeWorkflowRun\(Guid, NodeUser, Nullable\<Guid\>, NodeWorkflow, string, string, NodeJobTarget, Nullable\<Guid\>, NodeJobCreator, IReadOnlyDictionary\<string,string\>, bool, NodeRunEstimate\) Constructor

Initializes a new instance of the [NodeWorkflowRun](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowRun') class\.

```csharp
public NodeWorkflowRun(System.Guid id, DiGi.Node.Classes.NodeUser nodeUser, System.Nullable<System.Guid> requestId, DiGi.Node.Classes.NodeWorkflow nodeWorkflow, string definitionSha256, string parametersJson, DiGi.Node.Enums.NodeJobTarget nodeJobTarget, System.Nullable<System.Guid> nodeId, DiGi.Node.Enums.NodeJobCreator nodeJobCreator, System.Collections.Generic.IReadOnlyDictionary<string,string>? packageSha256s=null, bool isTrial=false, DiGi.Node.Classes.NodeRunEstimate? nodeRunEstimate=null);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The id of the workflow\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeUser'></a>

`nodeUser` [DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

The account that started it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).requestId'></a>

`requestId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The id of the request, or null\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeWorkflow'></a>

`nodeWorkflow` [DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

The definition\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).definitionSha256'></a>

`definitionSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 of the signed definition\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The values of the parameters as a JSON object\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeJobTarget'></a>

`nodeJobTarget` [DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

Which machines may run its jobs\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeId'></a>

`nodeId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The machine, when the target is one machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeJobCreator'></a>

`nodeJobCreator` [DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

Who started it\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).packageSha256s'></a>

`packageSha256s` [System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

The package of each step, by the id of the step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).isTrial'></a>

`isTrial` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a trial run\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflowRun(System.Guid,DiGi.Node.Classes.NodeUser,System.Nullable_System.Guid_,DiGi.Node.Classes.NodeWorkflow,string,string,DiGi.Node.Enums.NodeJobTarget,System.Nullable_System.Guid_,DiGi.Node.Enums.NodeJobCreator,System.Collections.Generic.IReadOnlyDictionary_string,string_,bool,DiGi.Node.Classes.NodeRunEstimate).nodeRunEstimate'></a>

`nodeRunEstimate` [DiGi\.Node\.Classes\.NodeRunEstimate](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.noderunestimate 'DiGi\.Node\.Classes\.NodeRunEstimate')

What was estimated before the start, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.CreatedBy'></a>

## NodeWorkflowRun\.CreatedBy Property

Gets who started it\.

```csharp
public DiGi.Node.Enums.NodeJobCreator CreatedBy { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobCreator](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobcreator 'DiGi\.Node\.Enums\.NodeJobCreator')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.DefinitionSha256'></a>

## NodeWorkflowRun\.DefinitionSha256 Property

Gets the SHA\-256 of the signed definition\.

```csharp
public string DefinitionSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.Id'></a>

## NodeWorkflowRun\.Id Property

Gets the id of the workflow\.

```csharp
public System.Guid Id { get; }
```

#### Property Value
[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeId'></a>

## NodeWorkflowRun\.NodeId Property

Gets the machine, when the target is one machine\.

```csharp
public System.Nullable<System.Guid> NodeId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeUser'></a>

## NodeWorkflowRun\.NodeUser Property

Gets the account that started it\.

```csharp
public DiGi.Node.Classes.NodeUser NodeUser { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeUser](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeuser 'DiGi\.Node\.Classes\.NodeUser')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.NodeWorkflow'></a>

## NodeWorkflowRun\.NodeWorkflow Property

Gets the definition\.

```csharp
public DiGi.Node.Classes.NodeWorkflow NodeWorkflow { get; }
```

#### Property Value
[DiGi\.Node\.Classes\.NodeWorkflow](https://learn.microsoft.com/en-us/dotnet/api/digi.node.classes.nodeworkflow 'DiGi\.Node\.Classes\.NodeWorkflow')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.PackageSha256s'></a>

## NodeWorkflowRun\.PackageSha256s Property

Gets the package of each step, by the id of the step\.

```csharp
public System.Collections.Generic.IReadOnlyDictionary<string,string> PackageSha256s { get; }
```

#### Property Value
[System\.Collections\.Generic\.IReadOnlyDictionary&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlydictionary-2 'System\.Collections\.Generic\.IReadOnlyDictionary\`2')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.ParametersJson'></a>

## NodeWorkflowRun\.ParametersJson Property

Gets the values of the parameters as a JSON object\.

```csharp
public string ParametersJson { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.RequestId'></a>

## NodeWorkflowRun\.RequestId Property

Gets the id of the request, or null\.

```csharp
public System.Nullable<System.Guid> RequestId { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowRun.Target'></a>

## NodeWorkflowRun\.Target Property

Gets which machines may run its jobs\.

```csharp
public DiGi.Node.Enums.NodeJobTarget Target { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeJobTarget](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodejobtarget 'DiGi\.Node\.Enums\.NodeJobTarget')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState'></a>

## NodeWorkflowStepState Class

The stored state of one step of a workflow, with the counts over its jobs\. The counts are elements, not jobs, except [ActiveJobCount](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.ActiveJobCount 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowStepState\.ActiveJobCount')\.

```csharp
public class NodeWorkflowStepState
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → NodeWorkflowStepState
### Constructors

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_)'></a>

## NodeWorkflowStepState\(string, string, NodeWorkflowStepStatus, Nullable\<int\>, int, int, int, int, int, int, Nullable\<DateTimeOffset\>\) Constructor

Initializes a new instance of the [NodeWorkflowStepState](DiGi.Node.PostgreSQL.Classes.md#DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState 'DiGi\.Node\.PostgreSQL\.Classes\.NodeWorkflowStepState') class\.

```csharp
public NodeWorkflowStepState(string stepId, string? packageSha256, DiGi.Node.Enums.NodeWorkflowStepStatus nodeWorkflowStepStatus, System.Nullable<int> totalCount, int activeJobCount, int waitingCount, int runningCount, int succeededCount, int failedCount, int reusedCount, System.Nullable<System.DateTimeOffset> reusedFrom);
```
#### Parameters

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).stepId'></a>

`stepId` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The id of the step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).packageSha256'></a>

`packageSha256` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The package of the step\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).nodeWorkflowStepStatus'></a>

`nodeWorkflowStepStatus` [DiGi\.Node\.Enums\.NodeWorkflowStepStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstepstatus 'DiGi\.Node\.Enums\.NodeWorkflowStepStatus')

The status\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).totalCount'></a>

`totalCount` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The number of its elements, or null before it is known\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).activeJobCount'></a>

`activeJobCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of its jobs that did not end\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).waitingCount'></a>

`waitingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements that wait for a machine\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).runningCount'></a>

`runningCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements a machine works on\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).succeededCount'></a>

`succeededCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements that succeeded\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).failedCount'></a>

`failedCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements that did not succeed\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).reusedCount'></a>

`reusedCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The elements with a result of an earlier run\.

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.NodeWorkflowStepState(string,string,DiGi.Node.Enums.NodeWorkflowStepStatus,System.Nullable_int_,int,int,int,int,int,int,System.Nullable_System.DateTimeOffset_).reusedFrom'></a>

`reusedFrom` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

When the oldest reused result was made, or null\.
### Properties

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.ActiveJobCount'></a>

## NodeWorkflowStepState\.ActiveJobCount Property

Gets the number of its jobs that did not end\.

```csharp
public int ActiveJobCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.FailedCount'></a>

## NodeWorkflowStepState\.FailedCount Property

Gets the elements that did not succeed\.

```csharp
public int FailedCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.PackageSha256'></a>

## NodeWorkflowStepState\.PackageSha256 Property

Gets the package of the step\.

```csharp
public string? PackageSha256 { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.ReusedCount'></a>

## NodeWorkflowStepState\.ReusedCount Property

Gets the elements with a result of an earlier run\.

```csharp
public int ReusedCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.ReusedFrom'></a>

## NodeWorkflowStepState\.ReusedFrom Property

Gets when the oldest reused result was made, or null\.

```csharp
public System.Nullable<System.DateTimeOffset> ReusedFrom { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.RunningCount'></a>

## NodeWorkflowStepState\.RunningCount Property

Gets the elements a machine works on\.

```csharp
public int RunningCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.Status'></a>

## NodeWorkflowStepState\.Status Property

Gets the status\.

```csharp
public DiGi.Node.Enums.NodeWorkflowStepStatus Status { get; }
```

#### Property Value
[DiGi\.Node\.Enums\.NodeWorkflowStepStatus](https://learn.microsoft.com/en-us/dotnet/api/digi.node.enums.nodeworkflowstepstatus 'DiGi\.Node\.Enums\.NodeWorkflowStepStatus')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.StepId'></a>

## NodeWorkflowStepState\.StepId Property

Gets the id of the step\.

```csharp
public string StepId { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.SucceededCount'></a>

## NodeWorkflowStepState\.SucceededCount Property

Gets the elements that succeeded\.

```csharp
public int SucceededCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.TotalCount'></a>

## NodeWorkflowStepState\.TotalCount Property

Gets the number of its elements, or null before it is known\.

```csharp
public System.Nullable<int> TotalCount { get; }
```

#### Property Value
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

<a name='DiGi.Node.PostgreSQL.Classes.NodeWorkflowStepState.WaitingCount'></a>

## NodeWorkflowStepState\.WaitingCount Property

Gets the elements that wait for a machine\.

```csharp
public int WaitingCount { get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')