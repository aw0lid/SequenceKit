## Overview

SequenceKit is a C# library of sequence-processing operations built around `IEnumerable<T>`. Inspired by LINQ, it aims to explore the concepts and implementation techniques behind sequence processing in C#.

It provides implementations of familiar operations for filtering, transforming, ordering, grouping, and aggregating in-memory sequences.

### Filtering and projection

- `Where`
- `Select`
- `SelectMany`

### Cardinality and element access

- `Any`
- `All`
- `Count`
- `Contains`
- `First`
- `FirstOrDefault`
- `Last`
- `LastOrDefault`
- `Single`
- `SingleOrDefault`
- `ElementAt`
- `ElementAtOrDefault`

### Ordering

- `Order`
- `OrderBy`
- `OrderByDescending`
- `ThenBy`
- `ThenByDescending`

### Partitioning and pagination

- `Skip`
- `SkipWhile`
- `SkipLast`
- `Take`
- `TakeWhile`
- `TakeLast`
- `Chunk`
- `Paginate`

### Set and sequence operations

- `Distinct`
- `DistinctBy`
- `Except`
- `ExceptBy`
- `Intersect`
- `IntersectBy`
- `Union`
- `UnionBy`
- `Concat`
- `SequenceEqual`
- `Zip`

### Grouping, lookup, and joining

- `GroupBy`
- `ToLookup`
- `Join`
- `LeftJoin`

### Aggregation and conversion

- `Aggregate`
- `Min`
- `MinBy`
- `Max`
- `MaxBy`
- `Sum`
- `Average`
- `ToList`
- `ToArray`
- `ToHashSet`
- `ToDictionary`
- `AsEnumerable`
- `Cast`
- `OfType`

## Deferred and immediate execution

Sequence-returning methods, such as `Where`, `Select`, `Chunk`, and `OrderBy`, defer source enumeration until the returned sequence is enumerated. Their execution strategies differ: `Where` processes elements as they are requested, while `OrderBy` buffers the source and computes key values when the ordered sequence is enumerated.

Ordering is stable for equal keys. `ThenBy` and `ThenByDescending` add ordering levels to an existing `OrderBy` or `OrderByDescending` sequence.

Methods that return a single value or materialized collection, such as `Count`, `First`, `Aggregate`, `ToList`, and `ToDictionary`, execute when called and consume the source as needed.

## Usage

```csharp
using SequenceKit;
using SequenceKit.Demo;

var employees = Repository.LoadEmployees();

var result = employees
    .Where(employee => employee.DepartmentId == 1)
    .OrderBy(employee => employee.Salary)
    .ThenByDescending(employee => employee.LastName)
    .Select(employee => employee.FullName)
    .ToList();
```

## Project structure

- `src/` contains the reusable implementation compiled by `SequenceKit.csproj`.
- `samples/SequenceKit.Demo/` contains the console demonstration and sample data.
- `SequenceKit.sln` builds the library and demonstration application.

## Scope and limitations

SequenceKit targets in-memory sequences and does not implement query providers, expression trees, deferred database queries, or every overload from `System.Linq.Enumerable`. Its public API follows common LINQ naming, but custom operations such as `Paginate` and `LeftJoin`, as well as supported overloads, are part of SequenceKit's implementation contract rather than direct guarantees of `System.Linq.Enumerable`.
