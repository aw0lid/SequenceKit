using System.Collections;

namespace SequenceKit;

public interface IOrderedEnumerable<out TSource> : IEnumerable<TSource>
{
    IOrderedEnumerable<TSource> CreateOrderedEnumerable<TKey>(
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer,
        bool descending);
}

internal sealed class Lookup<TKey, TElement> : ILookup<TKey, TElement>
{
    private readonly Dictionary<KeyBox<TKey>, List<TElement>> _groups;
    private readonly List<KeyValuePair<TKey, List<TElement>>> _orderedGroups = new();

    internal Lookup(IEqualityComparer<TKey>? comparer)
    {
        _groups = new Dictionary<KeyBox<TKey>, List<TElement>>(new KeyBoxComparer<TKey>(comparer));
    }

    internal void Add(TKey key, TElement element)
    {
        var boxedKey = new KeyBox<TKey>(key);
        if (!_groups.TryGetValue(boxedKey, out var elements))
        {
            elements = new List<TElement>();
            _groups.Add(boxedKey, elements);
            _orderedGroups.Add(new KeyValuePair<TKey, List<TElement>>(key, elements));
        }

        elements.Add(element);
    }

    public IEnumerable<TElement> this[TKey key] =>
        _groups.TryGetValue(new KeyBox<TKey>(key), out var elements)
            ? elements
            : Array.Empty<TElement>();

    public int Count => _groups.Count;
    public bool Contains(TKey key) => _groups.ContainsKey(new KeyBox<TKey>(key));

    public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
    {
        foreach (var group in _orderedGroups)
            yield return new Grouping<TKey, TElement>(group.Key, group.Value);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

internal readonly struct KeyBox<TKey>
{
    internal KeyBox(TKey value) => Value = value;
    internal TKey Value { get; }
}

internal sealed class KeyBoxComparer<TKey> : IEqualityComparer<KeyBox<TKey>>
{
    private readonly IEqualityComparer<TKey> _comparer;

    internal KeyBoxComparer(IEqualityComparer<TKey>? comparer) =>
        _comparer = comparer ?? EqualityComparer<TKey>.Default;

    public bool Equals(KeyBox<TKey> x, KeyBox<TKey> y) => _comparer.Equals(x.Value, y.Value);
    public int GetHashCode(KeyBox<TKey> obj) =>
        obj.Value is null ? 0 : _comparer.GetHashCode(obj.Value);
}

internal sealed class Grouping<TKey, TElement> : IGrouping<TKey, TElement>
{
    private readonly IEnumerable<TElement> _elements;

    internal Grouping(TKey key, IEnumerable<TElement> elements)
    {
        Key = key;
        _elements = elements;
    }

    public TKey Key { get; }
    public IEnumerator<TElement> GetEnumerator() => _elements.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

internal interface IOrderLevel<TSource>
{
    void ComputeKeys(IReadOnlyList<TSource> source);
    int Compare(int leftIndex, int rightIndex);
}

internal sealed class OrderLevel<TSource, TKey> : IOrderLevel<TSource>
{
    private readonly Func<TSource, TKey> _selector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _descending;
    private TKey[] _keys = Array.Empty<TKey>();

    internal OrderLevel(Func<TSource, TKey> selector, IComparer<TKey>? comparer, bool descending)
    {
        _selector = selector;
        _comparer = comparer ?? Comparer<TKey>.Default;
        _descending = descending;
    }

    public void ComputeKeys(IReadOnlyList<TSource> source)
    {
        _keys = new TKey[source.Count];
        for (var i = 0; i < source.Count; i++)
            _keys[i] = _selector(source[i]);
    }

    public int Compare(int leftIndex, int rightIndex)
    {
        var result = _comparer.Compare(_keys[leftIndex], _keys[rightIndex]);
        if (!_descending || result == 0) return result;
        return result < 0 ? 1 : -1;
    }
}

internal sealed class OrderedEnumerable<TSource> : IOrderedEnumerable<TSource>
{
    private readonly IEnumerable<TSource> _source;
    private readonly IReadOnlyList<IOrderLevel<TSource>> _levels;

    internal OrderedEnumerable(IEnumerable<TSource> source, IOrderLevel<TSource> firstLevel)
    {
        _source = source;
        _levels = new[] { firstLevel };
    }

    private OrderedEnumerable(IEnumerable<TSource> source, IReadOnlyList<IOrderLevel<TSource>> levels)
    {
        _source = source;
        _levels = levels;
    }

    public IOrderedEnumerable<TSource> CreateOrderedEnumerable<TKey>(
        Func<TSource, TKey> keySelector,
        IComparer<TKey>? comparer,
        bool descending)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        var levels = new List<IOrderLevel<TSource>>(_levels)
        {
            new OrderLevel<TSource, TKey>(keySelector, comparer, descending)
        };
        return new OrderedEnumerable<TSource>(_source, levels);
    }

    public IEnumerator<TSource> GetEnumerator()
    {
        var items = new List<TSource>(_source);
        foreach (var level in _levels)
            level.ComputeKeys(items);

        var indexes = new int[items.Count];
        for (var i = 0; i < indexes.Length; i++)
            indexes[i] = i;
        Array.Sort(indexes, (left, right) =>
        {
            foreach (var level in _levels)
            {
                var result = level.Compare(left, right);
                if (result != 0)
                    return result;
            }

            return left.CompareTo(right);
        });

        foreach (var index in indexes)
            yield return items[index];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
