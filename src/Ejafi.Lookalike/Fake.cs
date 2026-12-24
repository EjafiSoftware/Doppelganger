using System.Runtime.InteropServices;
using System.Text;
using Ejafi.Lookalike.AutoFill;
using Ejafi.Lookalike.Generators;

namespace Ejafi.Lookalike;

/// <summary>Generates fake test data, with the same values on every run that passes the same seed.</summary>
public sealed class Fake
{
    private const double DefaultNullProbability = 0.2;

    private readonly TimeProvider _clock;
    private Dictionary<Type, int>? _nextIndexByType;

    /// <summary>Starts a generator for one test, with dates relative to <paramref name="clock"/>.</summary>
    /// <param name="clock">Supplies the current time, usually the same fake clock the code under test reads.</param>
    /// <param name="seed">Repeats every value on each run that passes it, and gives new values on each run when omitted.</param>
    public Fake(TimeProvider clock, int? seed = null)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clock = clock;
        Seed = seed ?? System.Random.Shared.Next();
        Random = new RandomSource(Seed);
    }

    /// <summary>The seed that repeats this generator's values, for a test to write to its output so a failing run can be replayed.</summary>
    public int Seed { get; }

    /// <summary>Supplies numbers, picks, patterns, and GUIDs from the stream of the member being filled, so other members don't change its value.</summary>
    public RandomSource Random { get; }

    /// <summary>The clock's current time in UTC, which <see cref="Date"/> and <see cref="Person"/> count ages and relative dates from.</summary>
    public DateTime UtcNow => _clock.GetUtcNow().UtcDateTime;

    /// <summary>The zero-based position of the object that <see cref="Fake{T}"/> is making among the objects of its type that this generator has made, for sequential IDs, not counting the nested objects it fills in on its own.</summary>
    public int Index { get; internal set; }

    /// <summary>Fills name and job title fields.</summary>
    public NameModule Name => new(this);

    /// <summary>Fills account, web, and network fields.</summary>
    public InternetModule Internet => new(this);

    /// <summary>Fills address fields with US-format values.</summary>
    public AddressModule Address => new(this);

    /// <summary>Fills phone number fields.</summary>
    public PhoneModule Phone => new(this);

    /// <summary>Fills employer and organization fields.</summary>
    public CompanyModule Company => new(this);

    /// <summary>Fills product and barcode fields.</summary>
    public CommerceModule Commerce => new(this);

    /// <summary>Fills free-text fields with lorem ipsum.</summary>
    public TextModule Text => new(this);

    /// <summary>Fills date and time fields.</summary>
    public DateModule Date => new(this);

    /// <summary>Fills money, account, and payment card fields.</summary>
    public FinanceModule Finance => new(this);

    internal StringBuilder TextBuffer => field ??= new StringBuilder();

    /// <summary>Limits how many levels of nested objects <see cref="Make{T}()"/> fills before it leaves members as the constructor set them, 3 by default.</summary>
    public int MaxDepth
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    } = 3;

    /// <summary>Limits how many items <see cref="Make{T}()"/> puts in each collection, 1 to 3 by default.</summary>
    public CollectionSize CollectionSize { get; set; } = new(1, 3);

    /// <summary>Builds an object whose constructor arguments, settable members, nested objects, and collections all hold values that suit each member's name.</summary>
    /// <exception cref="NoUsableConstructorException">The type is an interface or abstract class, or it doesn't have a public constructor that Lookalike can call.</exception>
    /// <exception cref="LookalikeException">A constructor or setter rejected its value, or a member has a type that Lookalike can't fill.</exception>
    public T Make<T>()
    {
        TakeNextIndex(typeof(T));
        try
        {
            return RootFiller<T>.Fill(this, FillSite.CreateRoot(Random.NextStreamSeed())) is T value
                ? value
                : throw new NoUsableConstructorException(typeof(T));
        }
        catch (LookalikeException exception)
        {
            exception.CompletePath(typeof(T));
            throw;
        }
    }

    /// <summary>Builds <paramref name="count"/> objects the way <see cref="Make{T}()"/> builds one.</summary>
    public List<T> Make<T>(int count) => Batch.Make(count, Make<T>);

    /// <summary>Supplies a fake identity whose e-mail, user name, and age match its name and date of birth.</summary>
    public FakePerson Person()
    {
        var gender = Random.Enum<Gender>();
        var first = Name.First(gender);
        var last = Name.Last();
        var birthday = Date.Birthday();
        var age = DateModule.CalculateAge(birthday, DateOnly.FromDateTime(UtcNow));
        return new FakePerson(
            FirstName: first,
            LastName: last,
            Gender: gender,
            Email: Internet.Email(first, last),
            UserName: Internet.UserName(first, last),
            DateOfBirth: birthday,
            Age: age,
            Phone: Phone.Number(),
            StreetAddress: Address.StreetAddress(),
            City: Address.City(),
            State: Address.StateAbbreviation(),
            ZipCode: Address.ZipCode(),
            Company: Company.Name(),
            JobTitle: Name.JobTitle());
    }

    internal int DrawCollectionSize() => Random.Int(CollectionSize.Min, CollectionSize.Max);

    internal int TakeNextIndex(Type type) =>
        CollectionsMarshal.GetValueRefOrAddDefault(_nextIndexByType ??= [], type, out _)++;

    /// <summary>Supplies <paramref name="value"/>, or null with probability <paramref name="nullProbability"/>, to test a nullable reference member.</summary>
    public T? OrNull<T>(T value, double nullProbability = DefaultNullProbability)
        where T : class =>
        Random.Chance(nullProbability) ? null : value;

    /// <summary>Supplies <paramref name="value"/>, or null with probability <paramref name="nullProbability"/>, to test a nullable value member.</summary>
    public T? OrNullValue<T>(T value, double nullProbability = DefaultNullProbability)
        where T : struct =>
        Random.Chance(nullProbability) ? null : value;
}
