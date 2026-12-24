using System.Reflection;

namespace Ejafi.Lookalike.AutoFill;

internal sealed class ConstructorFiller
{
    private readonly ConstructorInfo _constructor;
    private readonly ulong[] _nameHashes;
    private readonly ValueFiller[] _fillArguments;

    private ConstructorFiller(ConstructorInfo constructor)
    {
        var parameters = constructor.GetParameters();
        _constructor = constructor;
        _nameHashes = Array.ConvertAll(parameters, parameter => BitMixer.HashIgnoringCase(parameter.Name ?? string.Empty));
        _fillArguments = Array.ConvertAll(
            parameters,
            parameter => ValueFillers.Create(parameter.ParameterType, parameter.Name ?? string.Empty));
    }

    public static ConstructorFiller? FindFor(Type type)
    {
        if (type.GetConstructor(Type.EmptyTypes) is not null)
        {
            return null;
        }

        if (type.IsValueType)
        {
            return FindForStruct(type);
        }

        var constructor = type.GetConstructors()
            .Where(candidate => !IsCopyConstructor(candidate))
            .MaxBy(candidate => candidate.GetParameters().Length);
        return constructor is null ? throw new NoUsableConstructorException(type) : new ConstructorFiller(constructor);
    }

    public bool HasParameterFor(PublicMember member) => Array.Exists(_constructor.GetParameters(), member.IsSetBy);

    public object Invoke(Generator generator, FillSite site)
    {
        var arguments = new object?[_fillArguments.Length];
        for (var i = 0; i < arguments.Length; i++)
        {
            arguments[i] = _fillArguments[i](generator, site.Descend(_nameHashes[i]));
        }

        return _constructor.Invoke(arguments);
    }

    private static ConstructorFiller? FindForStruct(Type type)
    {
        var members = PublicMember.FindAll(type);
        var constructor = type.GetConstructors()
            .Where(candidate => IsNeededToSet(members, candidate.GetParameters()))
            .MaxBy(candidate => candidate.GetParameters().Length);
        return constructor is null ? null : new ConstructorFiller(constructor);
    }

    private static bool IsNeededToSet(PublicMember[] members, ParameterInfo[] parameters) =>
        Array.TrueForAll(parameters, parameter => Array.Exists(members, member => member.IsSetBy(parameter))) &&
        Array.Exists(members, member => member.IsReadOnly && Array.Exists(parameters, member.IsSetBy));

    private static bool IsCopyConstructor(ConstructorInfo constructor) =>
        constructor.GetParameters() is [var parameter] && parameter.ParameterType == constructor.DeclaringType;
}
