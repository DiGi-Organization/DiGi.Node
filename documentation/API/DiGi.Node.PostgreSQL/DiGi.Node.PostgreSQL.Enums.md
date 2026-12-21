#### [DiGi\.Node\.PostgreSQL](DiGi.Node.PostgreSQL.Overview.md 'DiGi\.Node\.PostgreSQL\.Overview')

## DiGi\.Node\.PostgreSQL\.Enums Namespace
### Enums

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome'></a>

## NodeInsertOutcome Enum

What became of a request to add something\.

```csharp
public enum NodeInsertOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Inserted'></a>

`Inserted` 1

It was added\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Repeated'></a>

`Repeated` 2

The same request was answered before; nothing was added\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Conflict'></a>

`Conflict` 3

Something else already holds the key, the name or the request id\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.LimitReached'></a>

`LimitReached` 4

A limit of the account is reached\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Unavailable'></a>

`Unavailable` 5

The service is stopped or its settings could not be read; try again later\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.NotFound'></a>

`NotFound` 6

The machine or the package does not exist for this account\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeInsertOutcome.Invalid'></a>

`Invalid` 7

The request is not complete or not allowed\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome'></a>

## NodeSettingChangeOutcome Enum

What became of a change of a setting\.

```csharp
public enum NodeSettingChangeOutcome
```
### Fields

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Undefined'></a>

`Undefined` 0

Nothing was tried: there is no connection\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Stored'></a>

`Stored` 1

The value counts now\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Delayed'></a>

`Delayed` 2

The value shortens a retention period and counts after the delay\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.NotAllowed'></a>

`NotAllowed` 3

The setting or the level does not exist, or a user asked for a looser limit\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Invalid'></a>

`Invalid` 4

An account or a reason is missing\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.OutOfRange'></a>

`OutOfRange` 5

The value is outside the range of the setting\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Conflict'></a>

`Conflict` 6

The value would break a pair of settings that depend on each other\.

<a name='DiGi.Node.PostgreSQL.Enums.NodeSettingChangeOutcome.Unavailable'></a>

`Unavailable` 7

The stored values could not be read\.