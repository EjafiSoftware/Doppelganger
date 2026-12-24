using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Ejafi.Lookalike.AutoFill;

namespace Ejafi.Lookalike;

/// <summary>Defines once how a test builds an object, with rules for the members it cares about and name-aware values for the rest.</summary>
public sealed class Fake<T>
{
    private Rule[] _rules = [];
    private TypeRule[] _typeRules = [];
    private string[] _excluded = [];
    private Func<Fake, T>? _factory;
    private Action<Fake, T>? _then;
    private bool _isStrict;
    private RecipePlan? _plan;

    /// <summary>Sets a member from a value that <paramref name="generate"/> draws from the generator.</summary>
    public Fake<T> With<TProp>(Expression<Func<T, TProp>> member, Func<Fake, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(CreateRule(member, (fake, _) => generate(fake)));
    }

    /// <summary>Sets a member from a value that depends on other members, after every member whose rule doesn't read the object. Rules that read the object run in the order they were added, and replacing one keeps its place.</summary>
    public Fake<T> With<TProp>(Expression<Func<T, TProp>> member, Func<Fake, T, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        return AddRule(CreateRule(member, (fake, instance) => generate(fake, instance)) with { ReadsObject = true });
    }

    /// <summary>Sets a member to the same value on every object.</summary>
    [OverloadResolutionPriority(1)]
    public Fake<T> With<TProp>(Expression<Func<T, TProp>> member, TProp value)
    {
        object? boxed = value;
        return boxed switch
        {
            Func<Fake, TProp> generate => With(member, generate),
            Func<Fake, T, TProp> generate => With(member, generate),
            _ => AddRule(CreateRule(member, (_, _) => boxed)),
        };
    }

    /// <summary>Sets every settable member of type <typeparamref name="TProp"/> that doesn't have its own rule.</summary>
    public Fake<T> WithType<TProp>(Func<Fake, TProp> generate)
    {
        ArgumentNullException.ThrowIfNull(generate);
        var copy = Copy();
        copy._typeRules =
        [
            .. _typeRules.Where(rule => rule.Type != typeof(TProp)),
            new TypeRule(typeof(TProp), fake => generate(fake)),
        ];
        return copy;
    }

    /// <summary>Keeps the value the constructor gave a member.</summary>
    public Fake<T> Without<TProp>(Expression<Func<T, TProp>> member)
    {
        var info = MemberAccessor.GetMember(member);
        var copy = Copy();
        copy._excluded = [.. _excluded, info.Name];
        copy._rules = Array.FindAll(_rules, rule => rule.Name != info.Name);
        return copy;
    }

    /// <summary>Builds each object with <paramref name="factory"/> and keeps its values for members without a rule, for a type that Lookalike can't construct or that needs specific constructor arguments.</summary>
    public Fake<T> CreateWith(Func<Fake, T> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var copy = Copy();
        copy._factory = factory;
        return copy;
    }

    /// <summary>Requires a rule or a <see cref="Without{TProp}"/> for every settable member and every get-only member the constructor sets, so a member added to the type later fails the test instead of getting a value nobody chose.</summary>
    public Fake<T> Strict()
    {
        var copy = Copy();
        copy._isStrict = true;
        return copy;
    }

    /// <summary>Adjusts each finished object after every rule has run, such as to link members to one another.</summary>
    public Fake<T> Then(Action<Fake, T> finish)
    {
        ArgumentNullException.ThrowIfNull(finish);
        var copy = Copy();
        copy._then += finish;
        return copy;
    }

    /// <summary>Builds an object with the seed, clock, and settings of the test's <paramref name="fake"/>.</summary>
    /// <exception cref="UnruledMembersException">The recipe is strict and a member it covers doesn't have a rule or a <see cref="Without{TProp}"/>.</exception>
    /// <exception cref="NoUsableConstructorException">The recipe doesn't have a factory and Lookalike can't construct the type.</exception>
    /// <exception cref="LookalikeException">A constructor or setter rejected its value, or a member has a type that Lookalike can't fill.</exception>
    public T Make(Fake fake)
    {
        ArgumentNullException.ThrowIfNull(fake);
        var plan = _plan ??= CreatePlan();
        var outerIndex = fake.Index;
        fake.Index = fake.TakeNextIndex(typeof(T));
        try
        {
            return Build(fake, plan);
        }
        catch (LookalikeException exception)
        {
            exception.CompletePath(typeof(T));
            throw;
        }
        finally
        {
            fake.Index = outerIndex;
        }
    }

    /// <summary>Builds <paramref name="count"/> objects with the test's <paramref name="fake"/>.</summary>
    public List<T> Make(Fake fake, int count) => Batch.Make(count, () => Make(fake));

    /// <summary>Builds objects with the test's <paramref name="fake"/> for as long as the caller enumerates, so a query can stop with <c>Take</c> or <c>First</c>.</summary>
    public IEnumerable<T> Stream(Fake fake)
    {
        while (true)
        {
            yield return Make(fake);
        }
    }

    private T Build(Fake fake, RecipePlan plan)
    {
        var root = FillSite.CreateRoot(fake.Random.NextStreamSeed());
        var instance = CreateInstance(fake, root);
        foreach (var member in plan.AutoFilledMembers)
        {
            member.Fill(instance, fake, root);
        }

        foreach (var rule in plan.Rules)
        {
            using var stream = fake.Random.EnterStream(root.Descend(rule.NameHash).StreamSeed);
            rule.Set(instance, rule.Generate(fake, (T)instance));
        }

        var result = (T)instance;
        if (_then is not null)
        {
            using var stream = fake.Random.EnterStream(root.FinishStreamSeed);
            _then(fake, result);
        }

        return result;
    }

    private object CreateInstance(Fake fake, FillSite root)
    {
        if (_factory is null)
        {
            return ObjectFiller.For(typeof(T)).Construct(fake, root);
        }

        using var stream = fake.Random.EnterStream(root.FactoryStreamSeed);
        object? instance = _factory(fake);
        return instance ?? throw new LookalikeException($"The factory for {typeof(T).Name} returned null.");
    }

    private Fake<T> Copy()
    {
        var copy = (Fake<T>)MemberwiseClone();
        copy._plan = null;
        return copy;
    }

    private static Rule CreateRule<TProp>(Expression<Func<T, TProp>> member, Func<Fake, T, object?> generate)
    {
        ArgumentNullException.ThrowIfNull(member);
        var info = MemberAccessor.GetMember(member);
        return new Rule(info.Name, MemberAccessor.CreateSetter(typeof(T), info), generate);
    }

    private Fake<T> AddRule(Rule rule)
    {
        var copy = Copy();
        copy._rules = Array.Exists(_rules, candidate => candidate.ReadsObject && candidate.Name == rule.Name)
            ? Array.ConvertAll(_rules, candidate => candidate.Name == rule.Name ? rule : candidate)
            : [.. _rules.Where(candidate => candidate.Name != rule.Name), rule];
        copy._excluded = Array.FindAll(_excluded, name => name != rule.Name);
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
                rules.Add(new Rule(member.Name, set, (fake, _) => typeRule.Generate(fake)));
            }
            else if (!_isStrict && _factory is null && !filler.IsSetByConstructor(member))
            {
                autoFilledMembers.Add(member);
            }
        }

        rules.AddRange(_rules.Where(rule => !rule.ReadsObject));
        rules.AddRange(_rules.Where(rule => rule.ReadsObject));
        return new RecipePlan([.. autoFilledMembers], [.. rules]);
    }

    private void EnsureAllMembersCovered()
    {
        var filler = ObjectFiller.For(typeof(T));
        var settable = filler.Members
            .Where(member => member.Set is not null && FindTypeRule(member) is null)
            .Select(member => member.Name);
        var readOnly = _factory is null ? filler.FindReadOnlyMembersSetByConstructor() : [];
        var missing = settable
            .Concat(readOnly)
            .Where(name => !IsCoveredByMemberRule(name))
            .ToList();

        if (missing.Count > 0)
        {
            throw new UnruledMembersException(typeof(T), missing);
        }
    }

    private bool IsCoveredByMemberRule(string name) =>
        _excluded.Contains(name) || Array.Exists(_rules, rule => rule.Name == name);

    private TypeRule? FindTypeRule(MemberFiller member) => Array.Find(_typeRules, rule => rule.Type == member.Type);

    private sealed record Rule(string Name, Action<object, object?> Set, Func<Fake, T, object?> Generate)
    {
        public bool ReadsObject { get; init; }

        public ulong NameHash { get; } = BitMixer.HashIgnoringCase(Name);
    }

    private sealed record TypeRule(Type Type, Func<Fake, object?> Generate);

    private sealed record RecipePlan(MemberFiller[] AutoFilledMembers, Rule[] Rules);
}
