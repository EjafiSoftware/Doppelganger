using System.Linq.Expressions;
using Ejafi.Lookalike.AutoFill;

namespace Ejafi.Lookalike;

/// <summary>Defines once how a test builds an object, with rules for the members it cares about and name-aware values for the rest.</summary>
public sealed class Recipe<T>
{
    private Rule[] _rules = [];
    private TypeRule[] _typeRules = [];
    private string[] _excluded = [];
    private Func<Generator, T>? _factory;
    private Action<Generator, T>? _then;
    private bool _isStrict;
    private RecipePlan? _plan;

    /// <summary>Sets a member from a value that <paramref name="generate"/> draws from the generator.</summary>
    public Recipe<T> With<TProp>(Expression<Func<T, TProp>> member, Func<Generator, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(member, (generator, _) => generate(generator));
    }

    /// <summary>Sets a member from a value that depends on members whose rules were added earlier.</summary>
    public Recipe<T> With<TProp>(Expression<Func<T, TProp>> member, Func<Generator, T, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(member, (generator, instance) => generate(generator, instance));
    }

    /// <summary>Sets a member to the same value on every object.</summary>
    public Recipe<T> With<TProp>(Expression<Func<T, TProp>> member, TProp value)
    {
        object? boxed = value;
        return AddRule(member, (_, _) => boxed);
    }

    /// <summary>Sets every settable member of type <typeparamref name="TProp"/> that doesn't have its own rule.</summary>
    public Recipe<T> WithType<TProp>(Func<Generator, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        var copy = Copy();
        copy._typeRules =
        [
            .. _typeRules.Where(rule => rule.Type != typeof(TProp)),
            new TypeRule(typeof(TProp), generator => generate(generator)),
        ];
        return copy;
    }

    /// <summary>Keeps the value the constructor gave a member.</summary>
    public Recipe<T> Without<TProp>(Expression<Func<T, TProp>> member)
    {
        var info = MemberAccessor.GetMember(member);
        var copy = Copy();
        copy._excluded = [.. _excluded, info.Name];
        copy._rules = Array.FindAll(_rules, rule => rule.Name != info.Name);
        return copy;
    }

    /// <summary>Builds each object with <paramref name="factory"/> and keeps its values for members without a rule, for a type that Lookalike can't construct or that needs specific constructor arguments.</summary>
    public Recipe<T> CreateWith(Func<Generator, T> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var copy = Copy();
        copy._factory = factory;
        return copy;
    }

    /// <summary>Requires a rule or a <see cref="Without{TProp}"/> for every settable member and every get-only member the constructor sets, so a member added to the type later fails the test instead of getting a value nobody chose.</summary>
    public Recipe<T> Strict()
    {
        var copy = Copy();
        copy._isStrict = true;
        return copy;
    }

    /// <summary>Adjusts each finished object after every rule has run, such as to link members to one another.</summary>
    public Recipe<T> Then(Action<Generator, T> finish)
    {
        ArgumentNullException.ThrowIfNull(finish);
        var copy = Copy();
        copy._then += finish;
        return copy;
    }

    /// <summary>Builds an object with the seed, clock, and settings of the test's <paramref name="generator"/>.</summary>
    /// <exception cref="UnruledMembersException">The recipe is strict and a member it covers doesn't have a rule or a <see cref="Without{TProp}"/>.</exception>
    /// <exception cref="NoUsableConstructorException">The recipe doesn't have a factory and Lookalike can't construct the type.</exception>
    public T Make(Generator generator)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var plan = _plan ??= CreatePlan();
        var outerIndex = generator.Index;
        generator.Index = generator.TakeNextIndex(typeof(T));
        try
        {
            return Build(generator, plan);
        }
        finally
        {
            generator.Index = outerIndex;
        }
    }

    /// <summary>Builds <paramref name="count"/> objects with the test's <paramref name="generator"/>.</summary>
    public List<T> Make(Generator generator, int count) => Batch.Make(count, () => Make(generator));

    /// <summary>Builds objects with the test's <paramref name="generator"/> for as long as the caller enumerates, so a query can stop with <c>Take</c> or <c>First</c>.</summary>
    public IEnumerable<T> Stream(Generator generator)
    {
        while (true)
        {
            yield return Make(generator);
        }
    }

    private T Build(Generator generator, RecipePlan plan)
    {
        var root = FillSite.CreateRoot(generator.Random.NextStreamSeed());
        var instance = CreateInstance(generator, root);
        foreach (var member in plan.AutoFilledMembers)
        {
            member.Fill(instance, generator, root);
        }

        foreach (var rule in plan.Rules)
        {
            using var stream = generator.Random.EnterStream(root.Descend(rule.NameHash).StreamSeed);
            rule.Set(instance, rule.Generate(generator, (T)instance));
        }

        var result = (T)instance;
        if (_then is not null)
        {
            using var stream = generator.Random.EnterStream(root.FinishStreamSeed);
            _then(generator, result);
        }

        return result;
    }

    private object CreateInstance(Generator generator, FillSite root)
    {
        if (_factory is null)
        {
            return ObjectFiller.For(typeof(T)).Construct(generator, root);
        }

        using var stream = generator.Random.EnterStream(root.FactoryStreamSeed);
        object? instance = _factory(generator);
        return instance ?? throw new LookalikeException($"The factory for {typeof(T).Name} returned null.");
    }

    private Recipe<T> Copy()
    {
        var copy = (Recipe<T>)MemberwiseClone();
        copy._plan = null;
        return copy;
    }

    private Recipe<T> AddRule<TProp>(Expression<Func<T, TProp>> member, Func<Generator, T, object?> generate)
    {
        ArgumentNullException.ThrowIfNull(member);
        var info = MemberAccessor.GetMember(member);
        var rule = new Rule(info.Name, MemberAccessor.CreateSetter(typeof(T), info), generate);
        var copy = Copy();
        var existing = Array.FindIndex(_rules, candidate => candidate.Name == info.Name);
        copy._rules = existing < 0 ? [.. _rules, rule] : [.. _rules[..existing], rule, .. _rules[(existing + 1)..]];
        copy._excluded = Array.FindAll(_excluded, name => name != info.Name);
        return copy;
    }

    private RecipePlan CreatePlan()
    {
        if (_isStrict)
        {
            EnsureAllMembersCovered();
        }

        var filler = ObjectFiller.For(typeof(T));
        var autoFilledMembers = new List<MemberFiller>();
        var rules = new List<Rule>();
        foreach (var member in filler.Members)
        {
            if (IsCoveredByMemberRule(member.Name))
            {
                continue;
            }

            if (member.Set is { } set && FindTypeRule(member) is { } typeRule)
            {
                rules.Add(new Rule(member.Name, set, (generator, _) => typeRule.Generate(generator)));
            }
            else if (!_isStrict && _factory is null && !filler.IsSetByConstructor(member))
            {
                autoFilledMembers.Add(member);
            }
        }

        rules.AddRange(_rules);
        return new RecipePlan([.. autoFilledMembers], [.. rules]);
    }

    private void EnsureAllMembersCovered()
    {
        var filler = ObjectFiller.For(typeof(T));
        var settable = filler.Members
            .Where(member => member.Set is not null && FindTypeRule(member) is null)
            .Select(member => member.Name);
        var readOnly = _factory is null ? filler.FindReadOnlyMembersSetByConstructor() : [];
        var missing = settable.Concat(readOnly).Where(name => !IsCoveredByMemberRule(name)).ToList();

        if (missing.Count > 0)
        {
            throw new UnruledMembersException(typeof(T), missing);
        }
    }

    private bool IsCoveredByMemberRule(string name) =>
        _excluded.Contains(name) || Array.Exists(_rules, rule => rule.Name == name);

    private TypeRule? FindTypeRule(MemberFiller member) => Array.Find(_typeRules, rule => rule.Type == member.Type);

    private sealed record Rule(string Name, Action<object, object?> Set, Func<Generator, T, object?> Generate)
    {
        public ulong NameHash { get; } = BitMixer.HashIgnoringCase(Name);
    }

    private sealed record TypeRule(Type Type, Func<Generator, object?> Generate);

    private sealed record RecipePlan(MemberFiller[] AutoFilledMembers, Rule[] Rules);
}
