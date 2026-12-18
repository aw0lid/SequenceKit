## Overview

SequenceKit is a C# library of sequence-processing operations for in-memory `IEnumerable<T>` data. Its extension methods provide familiar LINQ-inspired operations for filtering, projection, ordering, grouping, joining, and aggregation.

## Public API

The extension methods are defined in `SequenceKit.EnumerableExtensions`.

### Filtering and projection

- `Where`
- `Select`
- `SelectMany`

### Sequence inspection and element retrieval

- `Any`
- `All`
- `Count`
- `Contains`
- `SequenceEqual`
- `First`, `FirstOrDefault`
- `Last`, `LastOrDefault`
- `Single`, `SingleOrDefault`
- `ElementAt`, `ElementAtOrDefault`
- `DefaultIfEmpty`

### Ordering

- `Order`
- `OrderBy`, `OrderByDescending`
- `ThenBy`, `ThenByDescending`

The ordering methods return `SequenceKit.IOrderedEnumerable<T>`, which supports adding ordering levels through `CreateOrderedEnumerable`.

### Partitioning and pagination

- `Skip`, `SkipWhile`, `SkipLast`
- `Take`, `TakeWhile`, `TakeLast`
- `Chunk`
- `Paginate`

### Set and combination operations

- `Distinct`, `DistinctBy`
- `Except`, `ExceptBy`
- `Intersect`, `IntersectBy`
- `Union`, `UnionBy`
- `Concat`
- `Zip`

### Grouping and joins

- `GroupBy`
- `ToLookup`
- `Join`
- `LeftJoin`

### Aggregation

- `Aggregate`
- `Min`, `MinBy`
- `Max`, `MaxBy`
- `Sum`
- `Average`

### Conversion and materialization

- `AsEnumerable`
- `Cast`
- `OfType`
- `ToList`
- `ToArray`
- `ToHashSet`
- `ToDictionary`

### Utilities

- `Random` selects one element matching a predicate.
- `Print` writes a titled sequence to the console.
- `Range` generates a sequence of integers.
- `Repeat` generates a sequence containing repeated values.

`Range` and `Repeat` are static methods on `EnumerableExtensions`; the other listed operations are extension methods.

## Execution behavior

Most sequence-returning operations defer source enumeration until the result is enumerated. Streaming operations such as `Where`, `Select`, `Skip`, `Take`, `Distinct`, `Concat`, and `Zip` produce values as they traverse their sources. Some operations buffer input: `Chunk` buffers one chunk at a time; `TakeLast` reads the whole source before yielding; `OrderBy` buffers and sorts the source; and `GroupBy` builds all groups before yielding the first group. `Join` and `LeftJoin` build a lookup from the inner source before traversing the outer source. `Except` and `Intersect` build a set from their second source before traversing their first.

Methods returning a single value or a materialized collection, including `Count`, `First`, `Aggregate`, `Random`, `ToList`, and `ToDictionary`, consume their source when called. `Print` also enumerates its source when called and writes to the console.

Ordering is stable for equal keys. `ThenBy` and `ThenByDescending` append ordering levels to an existing ordered sequence. Each ordering enumeration buffers its source and computes the key values for its ordering levels.

## Usage

```csharp
using SequenceKit;

var employees = new[]
{
    (DepartmentId: 1, Salary: 52_000m, LastName: "Chen"),
    (DepartmentId: 2, Salary: 61_000m, LastName: "Patel"),
    (DepartmentId: 1, Salary: 68_000m, LastName: "Garcia")
};

var result = employees
    .Where(employee => employee.DepartmentId == 1)
    .OrderBy(employee => employee.Salary)
    .ThenByDescending(employee => employee.LastName)
    .Take(5)
    .Select(employee => $"{employee.LastName}: {employee.Salary:C}")
    .ToList();
```

## Project structure

- `SequenceKit.csproj` builds the library implementation in `src/`.
- `samples/SequenceKit.Demo/` contains the console demonstration and sample data.
- `SequenceKit.sln` includes the library and demo projects.

## Scope and limitations

SequenceKit operates on in-memory sequences. It does not implement query providers, expression trees, or deferred database queries, and it does not provide every overload available in `System.Linq.Enumerable`. Its supported overloads and custom operations, including `Paginate`, `LeftJoin`, `Random`, and `Print`, define SequenceKit's own API.

