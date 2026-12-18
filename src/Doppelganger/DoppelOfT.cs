using System.Linq.Expressions;
using System.Reflection;
using Doppelganger.Internal;

namespace Doppelganger;

/// <summary>
/// A reusable recipe for fake <typeparamref name="T"/> instances. Describe how each member is
/// generated with <see cref="RuleFor{TProp}(Expression{Func{T, TProp}}, Func{Doppel, TProp})"/>,
/// then call <see cref="Generate()"/>.
/// </summary>
/// <example>
/// <code>
/// var customers = new Doppel&lt;Customer&gt;(seed: 7)
///     .RuleFor(c =&gt; c.Id, d =&gt; d.Index + 1)
///     .RuleFor(c =&gt; c.Name, d =&gt; d.Name.Full())
///     .RuleFor(c =&gt; c.Email, (d, c) =&gt; d.Internet.Email(c.Name))
///     .Generate(10);
/// </code>
/// </example>
/// <typeparam name="T">The type to generate.</typeparam>
public sealed class Doppel<T>
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    private readonly List<Rule> _rules = [];
    private readonly List<TypeRule> _typeRules = [];
    private readonly HashSet<string> _ignored = new(StringComparer.Ordinal);
    private Func<Doppel, T>? _factory;
    private Action<Doppel, T>? _finishWith;
    private Action<Doppel>? _configure;
    private int? _seed;
    private DateTime? _referenceDate;
    private bool _autoFill;
    private bool _strict;
    private Doppel? _doppel;
    private int _nextIndex;

    /// <summary>Creates a recipe.</summary>
    /// <param name="seed">Seed for reproducible output. Omit for different values on every run.</param>
    /// <param name="referenceDate">The "now" that relative dates are measured from.</param>
    public Doppel(int? seed = null, DateTime? referenceDate = null)
    {
        _seed = seed;
        _referenceDate = referenceDate;
    }

    /// <summary>The <see cref="Doppel"/> used by this recipe, created on first use.</summary>
    public Doppel Engine => _doppel ??= CreateDoppel();

    /// <summary>Sets the seed and restarts the sequence, so the next values match a fresh recipe.</summary>
    public Doppel<T> UseSeed(int seed)
    {
        _seed = seed;
        return Reset();
    }

    /// <summary>Sets the "now" for date generators and restarts the sequence.</summary>
    public Doppel<T> UseReferenceDate(DateTime referenceDate)
    {
        _referenceDate = referenceDate;
        return Reset();
    }

    /// <summary>Adjusts the underlying <see cref="Doppelganger.Doppel"/> (e.g. collection sizes or depth).</summary>
    public Doppel<T> Configure(Action<Doppel> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        _configure += configure;
        if (_doppel is not null)
        {
            configure(_doppel);
        }

        return this;
    }

    /// <summary>Restarts the sequence: <see cref="Doppel.Index"/> goes back to 0 and the seed is reapplied.</summary>
    public Doppel<T> Reset()
    {
        _doppel = null;
        _nextIndex = 0;
        return this;
    }

    /// <summary>Generates a member's value from the <see cref="Doppelganger.Doppel"/>.</summary>
    public Doppel<T> RuleFor<TProp>(Expression<Func<T, TProp>> member, Func<Doppel, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(member, (d, _) => generate(d));
    }

    /// <summary>
    /// Generates a member's value from the <see cref="Doppelganger.Doppel"/> and the object built so far.
    /// Rules run in the order they were added, so earlier members are available.
    /// </summary>
    public Doppel<T> RuleFor<TProp>(Expression<Func<T, TProp>> member, Func<Doppel, T, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(member, (d, instance) => generate(d, instance));
    }

    /// <summary>Always assigns the same value to a member.</summary>
    public Doppel<T> RuleFor<TProp>(Expression<Func<T, TProp>> member, TProp value) =>
        AddRule(member, (_, _) => value);

    /// <summary>
    /// Generates every settable member of type <typeparamref name="TProp"/> that has no
    /// member-specific rule.
    /// </summary>
    public Doppel<T> RuleForType<TProp>(Func<Doppel, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        _typeRules.RemoveAll(r => r.Type == typeof(TProp));
        _typeRules.Add(new TypeRule(typeof(TProp), d => generate(d)));
        return this;
    }

    /// <summary>Leaves a member alone: it keeps whatever the constructor gave it.</summary>
    public Doppel<T> Ignore<TProp>(Expression<Func<T, TProp>> member)
    {
        var info = MemberAccessor.GetMember(member);
        _ignored.Add(info.Name);
        _rules.RemoveAll(r => r.Member.Name == info.Name);
        return this;
    }

    /// <summary>Supplies the instance, for types without a usable constructor or that need specific arguments.</summary>
    public Doppel<T> CreateWith(Func<Doppel, T> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        return this;
    }

    /// <summary>
    /// Fills every member without a rule using name-aware defaults (the same logic as
    /// <see cref="Doppel.Make{T}"/>). Rules still win.
    /// </summary>
    public Doppel<T> AutoFill(bool enabled = true)
    {
        _autoFill = enabled;
        return this;
    }

    /// <summary>
    /// Requires every public settable member to have a rule or be ignored. Generation throws
    /// a <see cref="DoppelgangerException"/> naming the missing members, so new properties are not
    /// silently left at their defaults.
    /// </summary>
    public Doppel<T> Strict(bool enabled = true)
    {
        _strict = enabled;
        return this;
    }

    /// <summary>Runs after all rules, e.g. to fix up relationships between members.</summary>
    public Doppel<T> FinishWith(Action<Doppel, T> finish)
    {
        ArgumentNullException.ThrowIfNull(finish);
        _finishWith += finish;
        return this;
    }

    /// <summary>Generates one instance.</summary>
    public T Generate()
    {
        var doppel = Engine;
        if (_strict && !_autoFill)
        {
            EnsureAllMembersCovered();
        }

        doppel.Index = _nextIndex++;
        object instance = (_factory is not null ? _factory(doppel) : AutoFiller.Construct(typeof(T), doppel, depth: 0))
            ?? throw new DoppelgangerException($"The factory for {typeof(T).Name} returned null.");

        if (_autoFill)
        {
            var skip = new HashSet<string>(_ignored, StringComparer.Ordinal);
            skip.UnionWith(_rules.Select(r => r.Member.Name));
            AutoFiller.Populate(instance, doppel, depth: 0, skip);
        }

        ApplyTypeRules(instance, doppel);

        foreach (var rule in _rules)
        {
            MemberAccessor.SetValue(instance, rule.Member, rule.Generate(doppel, (T)instance));
        }

        var result = (T)instance;
        _finishWith?.Invoke(doppel, result);
        return result;
    }

    /// <summary>Generates <paramref name="count"/> instances.</summary>
    public List<T> Generate(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var items = new List<T>(count);
        for (var i = 0; i < count; i++)
        {
            items.Add(Generate());
        }

        return items;
    }

    /// <summary>Generates instances lazily, without end. Combine with <c>Take</c>.</summary>
    public IEnumerable<T> Stream()
    {
        while (true)
        {
            yield return Generate();
        }
    }

    /// <summary>Generates one instance.</summary>
    public static implicit operator T(Doppel<T> recipe)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        return recipe.Generate();
    }

    private Doppel<T> AddRule<TProp>(Expression<Func<T, TProp>> member, Func<Doppel, T, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(member);
        var info = MemberAccessor.GetMember(member);
        var rule = new Rule(info, (d, instance) => generate(d, instance));
        var existing = _rules.FindIndex(r => r.Member.Name == info.Name);
        if (existing >= 0)
        {
            _rules[existing] = rule;
        }
        else
        {
            _rules.Add(rule);
        }

        _ignored.Remove(info.Name);
        return this;
    }

    private void ApplyTypeRules(object instance, Doppel doppel)
    {
        if (_typeRules.Count == 0)
        {
            return;
        }

        foreach (var member in SettableMembers())
        {
            if (_ignored.Contains(member.Name) || _rules.Any(r => r.Member.Name == member.Name))
            {
                continue;
            }

            var memberType = member is PropertyInfo p ? p.PropertyType : ((FieldInfo)member).FieldType;
            var typeRule = _typeRules.FirstOrDefault(r => r.Type == memberType);
            if (typeRule is not null)
            {
                MemberAccessor.SetValue(instance, member, typeRule.Generate(doppel));
            }
        }
    }

    private void EnsureAllMembersCovered()
    {
        var typeRuleTypes = _typeRules.Select(r => r.Type).ToHashSet();
        var missing = SettableMembers()
            .Where(m => !_ignored.Contains(m.Name) && _rules.All(r => r.Member.Name != m.Name))
            .Where(m => !typeRuleTypes.Contains(m is PropertyInfo p ? p.PropertyType : ((FieldInfo)m).FieldType))
            .Select(m => m.Name)
            .ToList();

        if (missing.Count > 0)
        {
            throw new DoppelgangerException(
                $"Strict mode: {typeof(T).Name} has members without a rule: {string.Join(", ", missing)}. " +
                "Add a RuleFor or Ignore for each, or turn on AutoFill.");
        }
    }

    private static IEnumerable<MemberInfo> SettableMembers() =>
        typeof(T).GetProperties(PublicInstance)
            .Where(p => p.SetMethod is { IsPublic: true } && p.GetIndexParameters().Length == 0)
            .Cast<MemberInfo>()
            .Concat(typeof(T).GetFields(PublicInstance).Where(f => !f.IsInitOnly && !f.IsLiteral));

    private Doppel CreateDoppel()
    {
        var doppel = new Doppel(_seed, _referenceDate);
        _configure?.Invoke(doppel);
        return doppel;
    }

    private sealed record Rule(MemberInfo Member, Func<Doppel, T, object?> Generate);

    private sealed record TypeRule(Type Type, Func<Doppel, object?> Generate);
}
