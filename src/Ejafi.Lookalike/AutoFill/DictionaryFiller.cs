namespace Ejafi.Lookalike.AutoFill;

internal sealed class DictionaryFiller<TKey, TValue>(Type dictionaryType, string name)
    : ItemFiller<KeyValuePair<TKey, TValue>>(dictionaryType, name)
    where TKey : notnull
{
    protected override bool CanAdd(ICollection<KeyValuePair<TKey, TValue>> items, KeyValuePair<TKey, TValue> item) =>
        item is { Key: not null, Value: not null } && !((IDictionary<TKey, TValue>)items).ContainsKey(item.Key);
}
