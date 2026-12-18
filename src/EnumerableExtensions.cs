using System.Collections;
using System.Numerics;

namespace SequenceKit;

public static class EnumerableExtensions
{
    public static bool Any<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        return e.MoveNext();
    }

    public static bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        foreach (var item in source)
            if (predicate(item)) return true;
        return false;
    }

    public static bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        foreach (var item in source)
            if (!predicate(item)) return false;
        return true;
    }

    public static int Count<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source is ICollection<TSource> collection) return collection.Count;
        if (source is ICollection nonGeneric) return nonGeneric.Count;
        checked
        {
            var count = 0;
            using var e = source.GetEnumerator();
            while (e.MoveNext()) count++;
            return count;
        }
    }

    public static int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        checked
        {
            var count = 0;
            foreach (var item in source)
                if (predicate(item)) count++;
            return count;
        }
    }

    public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value) =>
        Contains(source, value, null);

    public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        comparer ??= EqualityComparer<TSource>.Default;
        foreach (var item in source)
            if (comparer.Equals(item, value)) return true;
        return false;
    }

    public static TSource First<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (e.MoveNext()) return e.Current;
        throw new InvalidOperationException("Sequence contains no elements.");
    }

    public static TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        foreach (var item in source)
            if (predicate(item)) return item;
        throw new InvalidOperationException("Sequence contains no matching element.");
    }

    public static TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        return e.MoveNext() ? e.Current : default;
    }

    public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        return e.MoveNext() ? e.Current : defaultValue;
    }

    public static TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        foreach (var item in source)
            if (predicate(item)) return item;
        return default;
    }

    public static TSource FirstOrDefault<TSource>(
        this IEnumerable<TSource> source, Func<TSource, bool> predicate, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        foreach (var item in source)
            if (predicate(item)) return item;
        return defaultValue;
    }

    public static TSource Last<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) throw new InvalidOperationException("Sequence contains no elements.");
        var result = e.Current;
        while (e.MoveNext()) result = e.Current;
        return result;
    }

    public static TSource Last<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var found = false;
        var result = default(TSource)!;
        foreach (var item in source)
            if (predicate(item)) { result = item; found = true; }
        return found ? result : throw new InvalidOperationException("Sequence contains no matching element.");
    }

    public static TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var result = default(TSource);
        foreach (var item in source) result = item;
        return result;
    }

    public static TSource LastOrDefault<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        var found = false;
        var result = defaultValue;
        foreach (var item in source) { result = item; found = true; }
        return found ? result : defaultValue;
    }

    public static TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var result = default(TSource);
        foreach (var item in source)
            if (predicate(item)) result = item;
        return result;
    }

    public static TSource LastOrDefault<TSource>(
        this IEnumerable<TSource> source, Func<TSource, bool> predicate, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var found = false;
        var result = defaultValue;
        foreach (var item in source)
            if (predicate(item)) { result = item; found = true; }
        return found ? result : defaultValue;
    }

    public static TSource Single<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) throw new InvalidOperationException("Sequence contains no elements.");
        var result = e.Current;
        if (e.MoveNext()) throw new InvalidOperationException("Sequence contains more than one element.");
        return result;
    }

    public static TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var found = false;
        var result = default(TSource)!;
        foreach (var item in source)
        {
            if (!predicate(item)) continue;
            if (found) throw new InvalidOperationException("Sequence contains more than one matching element.");
            result = item;
            found = true;
        }
        return found ? result : throw new InvalidOperationException("Sequence contains no matching element.");
    }

    public static TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) return default;
        var result = e.Current;
        if (e.MoveNext()) throw new InvalidOperationException("Sequence contains more than one element.");
        return result;
    }

    public static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) return defaultValue;
        var result = e.Current;
        if (e.MoveNext()) throw new InvalidOperationException("Sequence contains more than one element.");
        return result;
    }

    public static TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var found = false;
        var result = default(TSource);
        foreach (var item in source)
        {
            if (!predicate(item)) continue;
            if (found) throw new InvalidOperationException("Sequence contains more than one matching element.");
            result = item;
            found = true;
        }
        return result;
    }

    public static TSource SingleOrDefault<TSource>(
        this IEnumerable<TSource> source, Func<TSource, bool> predicate, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var found = false;
        var result = defaultValue;
        foreach (var item in source)
        {
            if (!predicate(item)) continue;
            if (found) throw new InvalidOperationException("Sequence contains more than one matching element.");
            result = item;
            found = true;
        }
        return result;
    }

    public static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));
        if (source is IList<TSource> list)
        {
            if (index < list.Count) return list[index];
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        using var e = source.GetEnumerator();
        while (e.MoveNext())
            if (index-- == 0) return e.Current;
        throw new ArgumentOutOfRangeException(nameof(index));
    }

    public static TSource? ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (index < 0) return default;
        if (source is IList<TSource> list)
            return index < list.Count ? list[index] : default;
        using var e = source.GetEnumerator();
        while (e.MoveNext())
            if (index-- == 0) return e.Current;
        return default;
    }

    public static TSource ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (index < 0) return defaultValue;
        if (source is IList<TSource> list)
            return index < list.Count ? list[index] : defaultValue;
        using var e = source.GetEnumerator();
        while (e.MoveNext())
            if (index-- == 0) return e.Current;
        return defaultValue;
    }

    public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return WhereIterator(source, predicate);
    }

    public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return WhereIndexedIterator(source, predicate);
    }

    private static IEnumerable<TSource> WhereIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        foreach (var item in source) if (predicate(item)) yield return item;
    }

    private static IEnumerable<TSource> WhereIndexedIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        var index = -1;
        foreach (var item in source)
        {
            checked { index++; }
            if (predicate(item, index)) yield return item;
        }
    }

    public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        return SelectIterator(source, selector);
    }

    public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        return SelectIndexedIterator(source, selector);
    }

    private static IEnumerable<TResult> SelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> selector)
    {
        foreach (var item in source) yield return selector(item);
    }

    private static IEnumerable<TResult> SelectIndexedIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
    {
        var index = -1;
        foreach (var item in source)
        {
            checked { index++; }
            yield return selector(item, index);
        }
    }

    public static IEnumerable<TResult> SelectMany<TSource, TResult>(
        this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        return SelectManyIterator(source, selector);
    }

    public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(
        this IEnumerable<TSource> source,
        Func<TSource, IEnumerable<TCollection>> collectionSelector,
        Func<TSource, TCollection, TResult> resultSelector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(collectionSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return SelectManyIterator(source, collectionSelector, resultSelector);
    }

    private static IEnumerable<TResult> SelectManyIterator<TSource, TResult>(
        IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
    {
        foreach (var item in source)
            foreach (var result in selector(item) ?? throw new InvalidOperationException("The collection selector returned null."))
                yield return result;
    }

    private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(
        IEnumerable<TSource> source,
        Func<TSource, IEnumerable<TCollection>> collectionSelector,
        Func<TSource, TCollection, TResult> resultSelector)
    {
        foreach (var item in source)
            foreach (var collectionItem in collectionSelector(item) ?? throw new InvalidOperationException("The collection selector returned null."))
                yield return resultSelector(item, collectionItem);
    }

    public static IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(
        this IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return ZipIterator(first, second, resultSelector);
    }

    public static IEnumerable<(TFirst First, TSecond Second)> Zip<TFirst, TSecond>(
        this IEnumerable<TFirst> first, IEnumerable<TSecond> second) =>
        Zip(first, second, static (x, y) => (x, y));

    private static IEnumerable<TResult> ZipIterator<TFirst, TSecond, TResult>(
        IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> selector)
    {
        using var left = first.GetEnumerator();
        using var right = second.GetEnumerator();
        while (left.MoveNext() && right.MoveNext())
            yield return selector(left.Current, right.Current);
    }

    public static IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count)
    {
        ArgumentNullException.ThrowIfNull(source);
        return SkipIterator(source, count);
    }

    private static IEnumerable<TSource> SkipIterator<TSource>(IEnumerable<TSource> source, int count)
    {
        using var e = source.GetEnumerator();
        while (count > 0 && e.MoveNext()) count--;
        while (e.MoveNext()) yield return e.Current;
    }

    public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return SkipWhileIterator(source, predicate);
    }

    public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return SkipWhileIndexedIterator(source, predicate);
    }

    private static IEnumerable<TSource> SkipWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        var skipping = true;
        foreach (var item in source)
        {
            if (skipping && predicate(item)) continue;
            skipping = false;
            yield return item;
        }
    }

    private static IEnumerable<TSource> SkipWhileIndexedIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        var skipping = true;
        var index = -1;
        foreach (var item in source)
        {
            checked { index++; }
            if (skipping && predicate(item, index)) continue;
            skipping = false;
            yield return item;
        }
    }

    public static IEnumerable<TSource> SkipLast<TSource>(this IEnumerable<TSource> source, int count)
    {
        ArgumentNullException.ThrowIfNull(source);
        return SkipLastIterator(source, count);
    }

    private static IEnumerable<TSource> SkipLastIterator<TSource>(IEnumerable<TSource> source, int count)
    {
        if (count <= 0)
        {
            foreach (var item in source) yield return item;
            yield break;
        }
        var queue = new Queue<TSource>();
        foreach (var item in source)
        {
            queue.Enqueue(item);
            if (queue.Count > count) yield return queue.Dequeue();
        }
    }

    public static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
    {
        ArgumentNullException.ThrowIfNull(source);
        return TakeIterator(source, count);
    }

    private static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count)
    {
        if (count <= 0) yield break;
        using var e = source.GetEnumerator();
        while (count-- > 0 && e.MoveNext()) yield return e.Current;
    }

    public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return TakeWhileIterator(source, predicate);
    }

    public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return TakeWhileIndexedIterator(source, predicate);
    }

    private static IEnumerable<TSource> TakeWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        foreach (var item in source)
        {
            if (!predicate(item)) yield break;
            yield return item;
        }
    }

    private static IEnumerable<TSource> TakeWhileIndexedIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    {
        var index = -1;
        foreach (var item in source)
        {
            checked { index++; }
            if (!predicate(item, index)) yield break;
            yield return item;
        }
    }

    public static IEnumerable<TSource> TakeLast<TSource>(this IEnumerable<TSource> source, int count)
    {
        ArgumentNullException.ThrowIfNull(source);
        return TakeLastIterator(source, count);
    }

    private static IEnumerable<TSource> TakeLastIterator<TSource>(IEnumerable<TSource> source, int count)
    {
        if (count <= 0) yield break;
        var queue = new Queue<TSource>();
        foreach (var item in source)
        {
            queue.Enqueue(item);
            if (queue.Count > count) queue.Dequeue();
        }
        foreach (var item in queue) yield return item;
    }

    public static IEnumerable<TSource[]> Chunk<TSource>(this IEnumerable<TSource> source, int size)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (size <= 0) throw new ArgumentOutOfRangeException(nameof(size));
        return ChunkIterator(source, size);
    }

    private static IEnumerable<TSource[]> ChunkIterator<TSource>(IEnumerable<TSource> source, int size)
    {
        using var e = source.GetEnumerator();
        while (e.MoveNext())
        {
            var chunk = new TSource[size];
            var count = 0;
            do
            {
                chunk[count++] = e.Current;
            } while (count < size && e.MoveNext());
            if (count == size) yield return chunk;
            else
            {
                Array.Resize(ref chunk, count);
                yield return chunk;
                yield break;
            }
        }
    }

    public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector) =>
        GroupBy(source, keySelector, EqualityComparer<TKey>.Default);

    public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return GroupByIterator(source, keySelector, comparer);
    }

    public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        return GroupByElementsIterator(source, keySelector, elementSelector, comparer);
    }

    public static IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector,
        Func<TKey, IEnumerable<TSource>, TResult> resultSelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return GroupByResultIterator<TSource, TKey, TSource, TResult>(
            source, keySelector, static x => x, resultSelector, comparer);
    }

    public static IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector,
        Func<TSource, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return GroupByResultIterator(source, keySelector, elementSelector, resultSelector, comparer);
    }

    private static IEnumerable<IGrouping<TKey, TSource>> GroupByIterator<TSource, TKey>(
        IEnumerable<TSource> source, Func<TSource, TKey> selector, IEqualityComparer<TKey>? comparer)
    {
        var lookup = new Lookup<TKey, TSource>(comparer);
        foreach (var item in source) lookup.Add(selector(item), item);
        foreach (var group in lookup) yield return group;
    }

    private static IEnumerable<IGrouping<TKey, TElement>> GroupByElementsIterator<TSource, TKey, TElement>(
        IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector,
        IEqualityComparer<TKey>? comparer)
    {
        var lookup = new Lookup<TKey, TElement>(comparer);
        foreach (var item in source) lookup.Add(keySelector(item), elementSelector(item));
        foreach (var group in lookup) yield return group;
    }

    private static IEnumerable<TResult> GroupByResultIterator<TSource, TKey, TElement, TResult>(
        IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector,
        Func<TKey, IEnumerable<TElement>, TResult> resultSelector, IEqualityComparer<TKey>? comparer)
    {
        var lookup = new Lookup<TKey, TElement>(comparer);
        foreach (var item in source) lookup.Add(keySelector(item), elementSelector(item));
        foreach (var group in lookup) yield return resultSelector(group.Key, group);
    }

    public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        var lookup = new Lookup<TKey, TSource>(comparer);
        foreach (var item in source) lookup.Add(keySelector(item), item);
        return lookup;
    }

    public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector,
        Func<TSource, TElement> elementSelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        var lookup = new Lookup<TKey, TElement>(comparer);
        foreach (var item in source) lookup.Add(keySelector(item), elementSelector(item));
        return lookup;
    }

    public static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(
        this IEnumerable<TOuter> outer, IEnumerable<TInner> inner,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(outer);
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(outerKeySelector);
        ArgumentNullException.ThrowIfNull(innerKeySelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return JoinIterator(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    private static IEnumerable<TResult> JoinIterator<TOuter, TInner, TKey, TResult>(
        IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer)
    {
        var lookup = new Lookup<TKey, TInner>(comparer);
        foreach (var item in inner)
        {
            var key = innerKeySelector(item);
            lookup.Add(key, item);
        }
        foreach (var item in outer)
        {
            var key = outerKeySelector(item);
            foreach (var match in lookup[key]) yield return resultSelector(item, match);
        }
    }

    public static IEnumerable<TResult> LeftJoin<TOuter, TInner, TKey, TResult>(
        this IEnumerable<TOuter> outer, IEnumerable<TInner> inner,
        Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector,
        Func<TOuter, TInner?, TResult> resultSelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(outer);
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(outerKeySelector);
        ArgumentNullException.ThrowIfNull(innerKeySelector);
        ArgumentNullException.ThrowIfNull(resultSelector);
        return LeftJoinIterator(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);
    }

    private static IEnumerable<TResult> LeftJoinIterator<TOuter, TInner, TKey, TResult>(
        IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector,
        Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner?, TResult> resultSelector,
        IEqualityComparer<TKey>? comparer)
    {
        var lookup = new Lookup<TKey, TInner>(comparer);
        foreach (var item in inner)
        {
            var key = innerKeySelector(item);
            lookup.Add(key, item);
        }
        foreach (var item in outer)
        {
            var key = outerKeySelector(item);
            if (key is not null && lookup.Contains(key))
            {
                foreach (var match in lookup[key]) yield return resultSelector(item, match);
            }
            else yield return resultSelector(item, default);
        }
    }

    public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source) =>
        DefaultIfEmpty(source, default!);

    public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DefaultIfEmptyIterator(source, defaultValue);
    }

    private static IEnumerable<TSource> DefaultIfEmptyIterator<TSource>(IEnumerable<TSource> source, TSource defaultValue)
    {
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) { yield return defaultValue; yield break; }
        do { yield return e.Current; } while (e.MoveNext());
    }

    public static IEnumerable<int> Range(int start, int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        if ((long)start + count - 1 > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(count));
        return RangeIterator(start, count);
    }

    private static IEnumerable<int> RangeIterator(int start, int count)
    {
        for (var i = 0; i < count; i++) yield return start + i;
    }

    public static IEnumerable<TSource> Repeat<TSource>(TSource element, int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        return RepeatIterator(element, count);
    }

    private static IEnumerable<TSource> RepeatIterator<TSource>(TSource element, int count)
    {
        for (var i = 0; i < count; i++) yield return element;
    }

    public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second) =>
        SequenceEqual(first, second, null);

    public static bool SequenceEqual<TSource>(
        this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        comparer ??= EqualityComparer<TSource>.Default;
        using var left = first.GetEnumerator();
        using var right = second.GetEnumerator();
        while (left.MoveNext())
        {
            if (!right.MoveNext() || !comparer.Equals(left.Current, right.Current)) return false;
        }
        return !right.MoveNext();
    }

    public static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source) =>
        Distinct(source, null);

    public static IEnumerable<TSource> Distinct<TSource>(
        this IEnumerable<TSource> source, IEqualityComparer<TSource>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        return DistinctIterator(source, comparer);
    }

    private static IEnumerable<TSource> DistinctIterator<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource>? comparer)
    {
        var set = new HashSet<TSource>(comparer);
        foreach (var item in source) if (set.Add(item)) yield return item;
    }

    public static IEnumerable<TSource> DistinctBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return DistinctByIterator(source, keySelector, comparer);
    }

    private static IEnumerable<TSource> DistinctByIterator<TSource, TKey>(
        IEnumerable<TSource> source, Func<TSource, TKey> selector, IEqualityComparer<TKey>? comparer)
    {
        var keys = new HashSet<TKey>(comparer);
        foreach (var item in source) if (keys.Add(selector(item))) yield return item;
    }

    public static IEnumerable<TSource> Except<TSource>(
        this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return ExceptIterator(first, second, comparer);
    }

    private static IEnumerable<TSource> ExceptIterator<TSource>(
        IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    {
        var set = new HashSet<TSource>(second, comparer);
        foreach (var item in first) if (set.Add(item)) yield return item;
    }

    public static IEnumerable<TSource> ExceptBy<TSource, TKey>(
        this IEnumerable<TSource> first, IEnumerable<TKey> second, Func<TSource, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        return ExceptByIterator(first, second, keySelector, comparer);
    }

    private static IEnumerable<TSource> ExceptByIterator<TSource, TKey>(
        IEnumerable<TSource> first, IEnumerable<TKey> second, Func<TSource, TKey> selector, IEqualityComparer<TKey>? comparer)
    {
        var set = new HashSet<TKey>(second, comparer);
        foreach (var item in first) if (set.Add(selector(item))) yield return item;
    }

    public static IEnumerable<TSource> Intersect<TSource>(
        this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return IntersectIterator(first, second, comparer);
    }

    private static IEnumerable<TSource> IntersectIterator<TSource>(
        IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    {
        var set = new HashSet<TSource>(second, comparer);
        foreach (var item in first) if (set.Remove(item)) yield return item;
    }

    public static IEnumerable<TSource> IntersectBy<TSource, TKey>(
        this IEnumerable<TSource> first, IEnumerable<TKey> second, Func<TSource, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        return IntersectByIterator(first, second, keySelector, comparer);
    }

    private static IEnumerable<TSource> IntersectByIterator<TSource, TKey>(
        IEnumerable<TSource> first, IEnumerable<TKey> second, Func<TSource, TKey> selector, IEqualityComparer<TKey>? comparer)
    {
        var set = new HashSet<TKey>(second, comparer);
        foreach (var item in first) if (set.Remove(selector(item))) yield return item;
    }

    public static IEnumerable<TSource> Union<TSource>(
        this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return UnionIterator(first, second, comparer);
    }

    private static IEnumerable<TSource> UnionIterator<TSource>(
        IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    {
        var set = new HashSet<TSource>(comparer);
        foreach (var item in first) if (set.Add(item)) yield return item;
        foreach (var item in second) if (set.Add(item)) yield return item;
    }

    public static IEnumerable<TSource> UnionBy<TSource, TKey>(
        this IEnumerable<TSource> first, IEnumerable<TSource> second, Func<TSource, TKey> keySelector,
        IEqualityComparer<TKey>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(keySelector);
        return UnionByIterator(first, second, keySelector, comparer);
    }

    private static IEnumerable<TSource> UnionByIterator<TSource, TKey>(
        IEnumerable<TSource> first, IEnumerable<TSource> second, Func<TSource, TKey> selector, IEqualityComparer<TKey>? comparer)
    {
        var set = new HashSet<TKey>(comparer);
        foreach (var item in first) if (set.Add(selector(item))) yield return item;
        foreach (var item in second) if (set.Add(selector(item))) yield return item;
    }

    public static TAccumulate Aggregate<TSource, TAccumulate>(
        this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(func);
        foreach (var item in source) seed = func(seed, item);
        return seed;
    }

    public static TSource Aggregate<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, TSource> func)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(func);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) throw new InvalidOperationException("Sequence contains no elements.");
        var result = e.Current;
        while (e.MoveNext()) result = func(result, e.Current);
        return result;
    }

    public static TResult Aggregate<TSource, TAccumulate, TResult>(
        this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func,
        Func<TAccumulate, TResult> resultSelector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(func);
        ArgumentNullException.ThrowIfNull(resultSelector);
        foreach (var item in source) seed = func(seed, item);
        return resultSelector(seed);
    }

    public static TSource? Max<TSource>(this IEnumerable<TSource> source) =>
        Extremum(source, Comparer<TSource>.Default, true);

    public static TSource? Min<TSource>(this IEnumerable<TSource> source) =>
        Extremum(source, Comparer<TSource>.Default, false);

    public static TResult? Max<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector) =>
        ExtremumSelector(source, selector, Comparer<TResult>.Default, true);

    public static TResult? Min<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector) =>
        ExtremumSelector(source, selector, Comparer<TResult>.Default, false);

    private static TResult? ExtremumSelector<TSource, TResult>(
        IEnumerable<TSource> source, Func<TSource, TResult> selector, IComparer<TResult> comparer, bool maximum)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        using var e = source.GetEnumerator();
        if (!e.MoveNext())
        {
            if (default(TResult) is null) return default;
            throw new InvalidOperationException("Sequence contains no elements.");
        }
        var result = selector(e.Current);
        while (e.MoveNext())
        {
            var candidate = selector(e.Current);
            var comparison = comparer.Compare(candidate, result);
            if (maximum ? comparison > 0 : comparison < 0) result = candidate;
        }
        return result;
    }

    private static TSource? Extremum<TSource>(IEnumerable<TSource> source, IComparer<TSource> comparer, bool maximum)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var e = source.GetEnumerator();
        if (!e.MoveNext())
        {
            if (default(TSource) is null) return default;
            throw new InvalidOperationException("Sequence contains no elements.");
        }
        var result = e.Current;
        while (e.MoveNext())
        {
            var comparison = comparer.Compare(e.Current, result);
            if (maximum ? comparison > 0 : comparison < 0) result = e.Current;
        }
        return result;
    }

    public static TSource? MaxBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer = null) =>
        ExtremumBy(source, keySelector, comparer ?? Comparer<TKey>.Default, true);

    public static TSource? MinBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer = null) =>
        ExtremumBy(source, keySelector, comparer ?? Comparer<TKey>.Default, false);

    private static TSource? ExtremumBy<TSource, TKey>(
        IEnumerable<TSource> source, Func<TSource, TKey> selector, IComparer<TKey> comparer, bool maximum)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        using var e = source.GetEnumerator();
        if (!e.MoveNext()) return default;
        var result = e.Current;
        var key = selector(result);
        while (e.MoveNext())
        {
            var candidateKey = selector(e.Current);
            var comparison = comparer.Compare(candidateKey, key);
            if (maximum ? comparison > 0 : comparison < 0)
            {
                result = e.Current;
                key = candidateKey;
            }
        }
        return result;
    }

    public static int Sum(this IEnumerable<int> source) => SumCore(source, static x => x);
    public static long Sum(this IEnumerable<long> source) => SumCore(source, static x => x);
    public static float Sum(this IEnumerable<float> source) => SumCore(source, static x => x);
    public static double Sum(this IEnumerable<double> source) => SumCore(source, static x => x);
    public static decimal Sum(this IEnumerable<decimal> source) => SumCore(source, static x => x);
    public static int Sum(this IEnumerable<int?> source) => SumNullableCore(source);
    public static long Sum(this IEnumerable<long?> source) => SumNullableCore(source);
    public static float Sum(this IEnumerable<float?> source) => SumNullableCore(source);
    public static double Sum(this IEnumerable<double?> source) => SumNullableCore(source);
    public static decimal Sum(this IEnumerable<decimal?> source) => SumNullableCore(source);
    public static int Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector) => SumCore(source, selector);
    public static long Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector) => SumCore(source, selector);
    public static float Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector) => SumCore(source, selector);
    public static double Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector) => SumCore(source, selector);
    public static decimal Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector) => SumCore(source, selector);

    private static TNumber SumCore<TSource, TNumber>(IEnumerable<TSource> source, Func<TSource, TNumber> selector)
        where TNumber : INumber<TNumber>
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        var total = TNumber.Zero;
        foreach (var item in source)
        {
            if (typeof(TNumber) == typeof(int) || typeof(TNumber) == typeof(long))
            {
                checked { total += selector(item); }
            }
            else total += selector(item);
        }
        return total;
    }

    private static TNumber SumNullableCore<TNumber>(IEnumerable<TNumber?> source)
        where TNumber : struct, INumber<TNumber>
    {
        ArgumentNullException.ThrowIfNull(source);
        var total = TNumber.Zero;
        foreach (var value in source)
        {
            if (!value.HasValue) continue;
            if (typeof(TNumber) == typeof(int) || typeof(TNumber) == typeof(long))
            {
                checked { total += value.Value; }
            }
            else total += value.Value;
        }
        return total;
    }

    public static double Average(this IEnumerable<int> source) => AverageCore(source, static x => (double)x);
    public static double Average(this IEnumerable<long> source) => AverageCore(source, static x => (double)x);
    public static float Average(this IEnumerable<float> source) => (float)AverageCore(source, static x => (double)x);
    public static double Average(this IEnumerable<double> source) => AverageCore(source, static x => x);
    public static decimal Average(this IEnumerable<decimal> source) => AverageDecimal(source, static x => x);
    public static double? Average(this IEnumerable<int?> source) => AverageNullable(source, static x => (double)x);
    public static double? Average(this IEnumerable<long?> source) => AverageNullable(source, static x => (double)x);
    public static float? Average(this IEnumerable<float?> source) => (float?)AverageNullable(source, static x => (double)x);
    public static double? Average(this IEnumerable<double?> source) => AverageNullable(source, static x => x);
    public static decimal? Average(this IEnumerable<decimal?> source) => AverageDecimalNullable(source, static x => x);
    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        return AverageCore(source, x => (double)selector(x));
    }

    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        return AverageCore(source, x => (double)selector(x));
    }

    public static float Average<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        return (float)AverageCore(source, x => (double)selector(x));
    }
    public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector) => AverageCore(source, selector);
    public static decimal Average<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector) => AverageDecimal(source, selector);

    private static double AverageCore<TSource>(IEnumerable<TSource> source, Func<TSource, double> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        double sum = 0;
        long count = 0;
        foreach (var item in source) { sum += selector(item); checked { count++; } }
        return count == 0 ? throw new InvalidOperationException("Sequence contains no elements.") : sum / count;
    }

    private static decimal AverageDecimal<TSource>(IEnumerable<TSource> source, Func<TSource, decimal> selector)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        decimal sum = 0;
        long count = 0;
        foreach (var item in source) { sum += selector(item); checked { count++; } }
        return count == 0 ? throw new InvalidOperationException("Sequence contains no elements.") : sum / count;
    }

    private static double? AverageNullable<TNumber>(IEnumerable<TNumber?> source, Func<TNumber, double> selector)
        where TNumber : struct
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        double sum = 0;
        long count = 0;
        foreach (var value in source)
            if (value.HasValue) { sum += selector(value.Value); checked { count++; } }
        return count == 0 ? null : sum / count;
    }

    private static decimal? AverageDecimalNullable<TNumber>(
        IEnumerable<TNumber?> source, Func<TNumber, decimal> selector) where TNumber : struct
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selector);
        decimal sum = 0;
        long count = 0;
        foreach (var value in source)
            if (value.HasValue) { sum += selector(value.Value); checked { count++; } }
        return count == 0 ? null : sum / count;
    }

    public static IEnumerable<TSource> AsEnumerable<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source;
    }

    public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return CastIterator<TResult>(source);
    }

    private static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source)
    {
        foreach (var item in source) yield return (TResult)item!;
    }

    public static IEnumerable<TResult> OfType<TResult>(this IEnumerable source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return OfTypeIterator<TResult>(source);
    }

    private static IEnumerable<TResult> OfTypeIterator<TResult>(IEnumerable source)
    {
        foreach (var item in source) if (item is TResult result) yield return result;
    }

    public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new List<TSource>(source);
    }

    public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return source.ToList().ToArray();
    }

    public static HashSet<TSource> ToHashSet<TSource>(
        this IEnumerable<TSource> source, IEqualityComparer<TSource>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new HashSet<TSource>(source, comparer);
    }

    public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        var result = new Dictionary<TKey, TSource>(comparer);
        foreach (var item in source) result.Add(keySelector(item), item);
        return result;
    }

    public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector,
        Func<TSource, TElement> elementSelector, IEqualityComparer<TKey>? comparer = null)
        where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        ArgumentNullException.ThrowIfNull(elementSelector);
        var result = new Dictionary<TKey, TElement>(comparer);
        foreach (var item in source) result.Add(keySelector(item), elementSelector(item));
        return result;
    }

    public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return ConcatIterator(first, second);
    }

    private static IEnumerable<TSource> ConcatIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    {
        foreach (var item in first) yield return item;
        foreach (var item in second) yield return item;
    }

    public static IEnumerable<TSource> Paginate<TSource>(this IEnumerable<TSource> source, int? page, int? size)
    {
        ArgumentNullException.ThrowIfNull(source);
        var actualPage = page.GetValueOrDefault(1);
        var actualSize = size.GetValueOrDefault(10);
        if (actualPage <= 0) actualPage = 1;
        if (actualSize <= 0) actualSize = 10;
        var offset = ((long)actualPage - 1) * actualSize;
        return PaginateIterator(source, offset, actualSize);
    }

    public static IEnumerable<TSource> Paginate<TSource>(
        this IEnumerable<TSource> source, int? page, int? size, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        return source.Where(predicate).Paginate(page, size);
    }

    private static IEnumerable<TSource> PaginateIterator<TSource>(IEnumerable<TSource> source, long offset, int size)
    {
        using var e = source.GetEnumerator();
        while (offset > 0 && e.MoveNext()) offset--;
        for (var i = 0; i < size && e.MoveNext(); i++) yield return e.Current;
    }

    public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector) =>
        OrderBy(source, keySelector, null);

    public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return new OrderedEnumerable<TSource>(source, new OrderLevel<TSource, TKey>(keySelector, comparer, false));
    }

    public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector) =>
        OrderByDescending(source, keySelector, null);

    public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(
        this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return new OrderedEnumerable<TSource>(source, new OrderLevel<TSource, TKey>(keySelector, comparer, true));
    }

    public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(
        this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) =>
        ThenBy(source, keySelector, null);

    public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(
        this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return source.CreateOrderedEnumerable(keySelector, comparer, false);
    }

    public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(
        this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) =>
        ThenByDescending(source, keySelector, null);

    public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(
        this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey>? comparer)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(keySelector);
        return source.CreateOrderedEnumerable(keySelector, comparer, true);
    }

    public static IOrderedEnumerable<TSource> Order<TSource>(this IEnumerable<TSource> source, IComparer<TSource>? comparer = null) =>
        OrderBy(source, static x => x, comparer);

    public static TSource Random<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);
        var matches = source.Where(predicate).ToList();
        if (matches.Count == 0) throw new InvalidOperationException("Sequence contains no matching element.");
        return matches[System.Random.Shared.Next(matches.Count)];
    }

    public static void Print<TSource>(this IEnumerable<TSource> source, string title)
    {
        ArgumentNullException.ThrowIfNull(source);
        Console.WriteLine();
        Console.WriteLine("┌───────────────────────────────────────────────────────┐");
        Console.WriteLine($"│   {title.PadRight(52, ' ')}│");
        Console.WriteLine("└───────────────────────────────────────────────────────┘");
        Console.WriteLine();
        foreach (var item in source) Console.WriteLine(item?.ToString());
    }
}
