# ErasableUnions

C# 15 unions that keep their type when boxed to `object`.

## Installation

https://www.nuget.org/packages/ErasableUnions

```
dotnet add package ErasableUnions
```

If you need bigger unions:

https://www.nuget.org/packages/ErasableUnions.Extra32  
https://www.nuget.org/packages/ErasableUnions.Extra64

```
dotnet add package ErasableUnions.Extra32
dotnet add package ErasableUnions.Extra64
```

## Usage

```csharp
using ErasableUnions;

Union<int, double, string> value = 123;

object boxed = value;

// Getting the type either directly or
// from the boxed variable returns the
// real type.

var realType1 = value.GetType(); //typeof(int)
var realType2 = boxed.GetType(); //typeof(int)
```

## Remarks

The functionality is achieved via `Unsafe.As()`. `ErasableUnions.Union<...>`
never gets instantiated.
