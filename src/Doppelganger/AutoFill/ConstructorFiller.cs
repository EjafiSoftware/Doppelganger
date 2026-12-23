using System.Reflection;

namespace Doppelganger.AutoFill;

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
        if (type.IsValueType || type.GetConstructor(Type.EmptyTypes) is not null)
        {
            return null;
        }

        var constructor = type.GetConstructors()
            .Where(candidate => candidate.GetParameters().All(parameter => parameter.ParameterType != type))
            .MaxBy(candidate => candidate.GetParameters().Length);
        return constructor is null ? throw new NoUsableConstructorException(type) : new ConstructorFiller(constructor);
    }

    public bool HasParameterFor(MemberFiller member) =>
        Array.Exists(
            _constructor.GetParameters(),
            parameter => parameter.ParameterType == member.Type &&
                string.Equals(parameter.Name, member.Name, StringComparison.OrdinalIgnoreCase));

    public object Invoke(Doppel doppel, FillSite site)
    {
        var arguments = new object?[_fillArguments.Length];
        for (var i = 0; i < arguments.Length; i++)
        {
            arguments[i] = _fillArguments[i](doppel, site.Descend(_nameHashes[i]));
        }

        return _constructor.Invoke(arguments);
    }
}
