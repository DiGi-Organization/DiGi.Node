#### [DiGi\.Node\.WebAPI](DiGi.Node.WebAPI.Overview.md 'DiGi\.Node\.WebAPI\.Overview')

## DiGi\.Node\.WebAPI\.Enums Namespace
### Enums

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity'></a>

## NodeSolarQuantity Enum

The quantities of a solar result that have their own limits in the server's check \(07 §6\.2, D100\)\.

```csharp
public enum NodeSolarQuantity
```
### Fields

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.Undefined'></a>

`Undefined` 0

No quantity\.

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.ShadingFactor'></a>

`ShadingFactor` 1

The hourly shading factors of a surface, compared as they are stored: in steps of 1/255\.

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.Visibility'></a>

`Visibility` 2

The sky and ground visibility of a surface, 0 to 1\.

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.SurfaceValue'></a>

`SurfaceValue` 3

The irradiation, energy and area of a surface\.

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.BuildingEnergy'></a>

`BuildingEnergy` 4

The energy of a building: the sum over its surfaces\.

<a name='DiGi.Node.WebAPI.Enums.NodeSolarQuantity.SurfaceSet'></a>

`SurfaceSet` 5

Which surfaces there are and how many hours each has; they have to be exactly equal\.