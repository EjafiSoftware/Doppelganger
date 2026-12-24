using System.Collections.Concurrent;
using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

internal sealed class ObjectFiller
{
    private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;

    private static readonly ConcurrentDictionary<Type, ObjectFiller> _fillers = new();

    private readonly Type _type;
    private readonly Lazy<ConstructorFiller?> _constructor;
    private readonly Lazy<MemberFiller[]> _members;
    private readonly Lazy<MemberFiller[]> _membersAfterConstruction;

    private ObjectFiller(Type type)
    {
        _type = type;
        _constructor = new Lazy<ConstructorFiller?>(() => ConstructorFiller.FindFor(type), LazyThreadSafetyMode.PublicationOnly);
        _members = new Lazy<MemberFiller[]>(FindMembers);
        _membersAfterConstruction = new Lazy<MemberFiller[]>(
            () => Array.FindAll(_members.Value, member => !IsSetByConstructor(member)),
            LazyThreadSafetyMode.PublicationOnly);
    }

    public IReadOnlyList<MemberFiller> Members => _members.Value;

    public static ObjectFiller For(Type type) => _fillers.GetOrAdd(type, static type => new ObjectFiller(type));

    public object Make(Fake fake, FillSite site)
    {
        var instance = Construct(fake, site);
        foreach (var member in _membersAfterConstruction.Value)
        {
            member.Fill(instance, fake, site);
        }

        return instance;
    }

    public bool IsSetByConstructor(MemberFiller member) =>
        _constructor.Value?.HasParameterFor(new PublicMember(member.Name, member.Type, member.Set is null)) ?? false;

    public IEnumerable<string> FindReadOnlyMembersSetByConstructor() =>
        _constructor.Value is { } constructor
            ? PublicMember.FindAll(_type)
                .Where(member => member.IsReadOnly && constructor.HasParameterFor(member))
                .Select(member => member.Name)
            : [];

    public object Construct(Fake fake, FillSite site)
    {
        var constructor = _constructor.Value;
        try
        {
            return constructor?.Invoke(fake, site) ?? Activator.CreateInstance(_type) ?? throw new NoUsableConstructorException(_type);
        }
        catch (TargetInvocationException exception)
        {
            throw LookalikeException.CreateForConstructor(_type, exception);
        }
    }

    private MemberFiller[] FindMembers()
    {
        var properties = _type.GetProperties(PublicInstance)
            .Where(property => property.GetIndexParameters().Length == 0)
            .Select(MemberFiller.FindFor)
            .OfType<MemberFiller>();
        var fields = _type.GetFields(PublicInstance)
            .Where(field => field is { IsInitOnly: false, IsLiteral: false })
            .Select(MemberFiller.For);
        return [.. properties, .. fields];
    }
}
