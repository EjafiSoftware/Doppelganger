namespace Doppelganger.Data;

/// <summary>Built-in English (United States) word lists.</summary>
internal static class EnglishData
{
    public static readonly string[] FemaleFirstNames =
    [
        "Olivia", "Emma", "Charlotte", "Amelia", "Sophia", "Mia", "Isabella", "Ava", "Evelyn", "Harper",
        "Luna", "Camila", "Sofia", "Scarlett", "Elizabeth", "Eleanor", "Emily", "Chloe", "Mila", "Violet",
        "Penelope", "Gianna", "Aria", "Abigail", "Ella", "Avery", "Hazel", "Nora", "Layla", "Lily",
        "Aurora", "Nova", "Ellie", "Madison", "Grace", "Isla", "Willow", "Zoe", "Riley", "Stella",
        "Priya", "Mei", "Fatima", "Ingrid", "Yuki", "Amara", "Leilani", "Siobhan", "Lucía", "Zainab",
    ];

    public static readonly string[] MaleFirstNames =
    [
        "Liam", "Noah", "Oliver", "James", "Elijah", "Mateo", "Theodore", "Henry", "Lucas", "William",
        "Benjamin", "Levi", "Sebastian", "Jack", "Ezra", "Michael", "Daniel", "Leo", "Owen", "Samuel",
        "Hudson", "Alexander", "Asher", "Luca", "Ethan", "John", "David", "Jackson", "Joseph", "Mason",
        "Luke", "Matthew", "Julian", "Dylan", "Elias", "Jacob", "Maverick", "Gabriel", "Logan", "Aiden",
        "Arjun", "Wei", "Omar", "Lars", "Kenji", "Kwame", "Keanu", "Ciarán", "José", "Tariq",
    ];

    public static readonly string[] LastNames =
    [
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
        "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin",
        "Lee", "Perez", "Thompson", "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson",
        "Walker", "Young", "Allen", "King", "Wright", "Scott", "Torres", "Nguyen", "Hill", "Flores",
        "Patel", "Chen", "Kim", "O'Brien", "Okafor", "Kowalski", "Nakamura", "Müller", "Haddad", "Silva",
    ];

    public static readonly string[] NamePrefixes = ["Mr.", "Ms.", "Mrs.", "Dr.", "Mx."];

    public static readonly string[] NameSuffixes = ["Jr.", "Sr.", "II", "III", "PhD", "MD"];

    public static readonly string[] JobLevels =
        ["Junior", "Senior", "Lead", "Principal", "Chief", "Associate", "Staff", "Head of"];

    public static readonly string[] JobAreas =
    [
        "Software", "Data", "Marketing", "Product", "Security", "Finance", "Operations", "Customer Success",
        "Infrastructure", "Design", "Research", "Sales", "Quality", "Platform", "People",
    ];

    public static readonly string[] JobRoles =
    [
        "Engineer", "Analyst", "Manager", "Designer", "Architect", "Consultant", "Specialist", "Coordinator",
        "Administrator", "Strategist", "Developer", "Officer", "Director", "Scientist", "Planner",
    ];

    public static readonly string[] StreetNames =
    [
        "Maple", "Oak", "Pine", "Cedar", "Elm", "Willow", "Birch", "Main", "Park", "Lake",
        "Hill", "Washington", "Lincoln", "Jefferson", "Highland", "Sunset", "River", "Spring", "Meadow", "Forest",
        "Church", "Mill", "Ridge", "Valley", "Chestnut", "Walnut", "Franklin", "Madison", "Harbor", "Orchard",
    ];

    public static readonly string[] StreetSuffixes =
        ["Street", "Avenue", "Road", "Lane", "Drive", "Court", "Boulevard", "Way", "Place", "Terrace", "Circle"];

    public static readonly string[] SecondaryUnits = ["Apt.", "Suite", "Unit", "#"];

    public static readonly string[] CityPrefixes =
        ["North", "South", "East", "West", "New", "Lake", "Port", "Fort", "Mount", "Glen"];

    public static readonly string[] CityRoots =
    [
        "Ashford", "Brookhaven", "Cedarville", "Clearwater", "Fairview", "Greenfield", "Harmony", "Kingsport",
        "Lakewood", "Maplewood", "Millbrook", "Oakridge", "Pinehurst", "Riverside", "Rockport", "Silverton",
        "Springdale", "Stonebridge", "Westbury", "Willowbrook", "Fernwood", "Hollister", "Bayview", "Elmhurst",
    ];

    public static readonly (string Name, string Abbreviation)[] States =
    [
        ("Alabama", "AL"), ("Alaska", "AK"), ("Arizona", "AZ"), ("Arkansas", "AR"), ("California", "CA"),
        ("Colorado", "CO"), ("Connecticut", "CT"), ("Delaware", "DE"), ("Florida", "FL"), ("Georgia", "GA"),
        ("Hawaii", "HI"), ("Idaho", "ID"), ("Illinois", "IL"), ("Indiana", "IN"), ("Iowa", "IA"),
        ("Kansas", "KS"), ("Kentucky", "KY"), ("Louisiana", "LA"), ("Maine", "ME"), ("Maryland", "MD"),
        ("Massachusetts", "MA"), ("Michigan", "MI"), ("Minnesota", "MN"), ("Mississippi", "MS"), ("Missouri", "MO"),
        ("Montana", "MT"), ("Nebraska", "NE"), ("Nevada", "NV"), ("New Hampshire", "NH"), ("New Jersey", "NJ"),
        ("New Mexico", "NM"), ("New York", "NY"), ("North Carolina", "NC"), ("North Dakota", "ND"), ("Ohio", "OH"),
        ("Oklahoma", "OK"), ("Oregon", "OR"), ("Pennsylvania", "PA"), ("Rhode Island", "RI"), ("South Carolina", "SC"),
        ("South Dakota", "SD"), ("Tennessee", "TN"), ("Texas", "TX"), ("Utah", "UT"), ("Vermont", "VT"),
        ("Virginia", "VA"), ("Washington", "WA"), ("West Virginia", "WV"), ("Wisconsin", "WI"), ("Wyoming", "WY"),
    ];

    public static readonly (string Name, string Code)[] Countries =
    [
        ("United States", "US"), ("Canada", "CA"), ("Mexico", "MX"), ("Brazil", "BR"), ("Argentina", "AR"),
        ("United Kingdom", "GB"), ("Ireland", "IE"), ("France", "FR"), ("Germany", "DE"), ("Spain", "ES"),
        ("Italy", "IT"), ("Netherlands", "NL"), ("Sweden", "SE"), ("Norway", "NO"), ("Poland", "PL"),
        ("Japan", "JP"), ("South Korea", "KR"), ("China", "CN"), ("India", "IN"), ("Australia", "AU"),
        ("New Zealand", "NZ"), ("South Africa", "ZA"), ("Nigeria", "NG"), ("Kenya", "KE"), ("Egypt", "EG"),
    ];

    public static readonly string[] CompanySuffixes = ["Inc.", "LLC", "Group", "Co.", "Corp.", "Partners", "Labs", "Holdings"];

    public static readonly string[] CompanyAdjectives =
    [
        "Blue", "Bright", "Summit", "Northern", "Golden", "Rapid", "Silver", "Pioneer", "Evergreen", "Quantum",
        "Crimson", "Harbor", "Prime", "Atlas", "Cobalt", "Vertex", "Lumen", "Granite", "Horizon", "Copper",
    ];

    public static readonly string[] CompanyNouns =
    [
        "Systems", "Dynamics", "Solutions", "Networks", "Logistics", "Foods", "Analytics", "Ventures", "Works",
        "Industries", "Robotics", "Media", "Health", "Energy", "Outfitters", "Studios", "Supply", "Software",
    ];

    public static readonly string[] CatchPhraseAdjectives =
    [
        "Adaptive", "Automated", "Balanced", "Centralized", "Cross-platform", "Customizable", "Distributed",
        "Ergonomic", "Focused", "Integrated", "Intuitive", "Modular", "Proactive", "Reactive", "Resilient",
        "Scalable", "Seamless", "Streamlined", "User-centric", "Versatile",
    ];

    public static readonly string[] CatchPhraseDescriptors =
    [
        "24/7", "asynchronous", "client-driven", "contextual", "data-driven", "dynamic", "end-to-end",
        "global", "incremental", "mission-critical", "next-generation", "real-time", "secure", "zero-defect",
    ];

    public static readonly string[] CatchPhraseNouns =
    [
        "architecture", "benchmark", "capability", "framework", "hierarchy", "infrastructure", "initiative",
        "interface", "methodology", "middleware", "paradigm", "platform", "pipeline", "toolset", "workflow",
    ];

    public static readonly string[] Departments =
    [
        "Engineering", "Sales", "Marketing", "Finance", "Human Resources", "Legal", "Operations",
        "Customer Support", "Research", "Product", "Facilities", "Procurement",
    ];

    public static readonly string[] LoremWords =
    [
        "lorem", "ipsum", "dolor", "sit", "amet", "consectetur", "adipiscing", "elit", "sed", "do",
        "eiusmod", "tempor", "incididunt", "ut", "labore", "et", "dolore", "magna", "aliqua", "enim",
        "ad", "minim", "veniam", "quis", "nostrud", "exercitation", "ullamco", "laboris", "nisi", "aliquip",
        "ex", "ea", "commodo", "consequat", "duis", "aute", "irure", "in", "reprehenderit", "voluptate",
        "velit", "esse", "cillum", "fugiat", "nulla", "pariatur", "excepteur", "sint", "occaecat", "cupidatat",
        "non", "proident", "sunt", "culpa", "qui", "officia", "deserunt", "mollit", "anim", "id", "est", "laborum",
    ];

    public static readonly string[] DomainWords =
    [
        "acme", "globex", "initech", "umbrella", "hooli", "vandelay", "wayne", "stark", "oscorp", "cyberdyne",
        "northwind", "contoso", "fabrikam", "tailspin", "wingtip", "adatum", "litware", "proseware",
    ];

    public static readonly string[] TopLevelDomains = ["com", "net", "org", "io", "dev", "co"];

    /// <summary>RFC 2606 reserved domains: safe to use in tests, they never deliver mail.</summary>
    public static readonly string[] SafeEmailDomains = ["example.com", "example.net", "example.org"];

    public static readonly string[] CurrencyCodes =
        ["USD", "EUR", "GBP", "JPY", "CAD", "AUD", "CHF", "CNY", "INR", "MXN", "BRL", "SEK", "NZD", "ZAR"];

    public static readonly string[] Colors =
    [
        "red", "orange", "yellow", "green", "blue", "indigo", "violet", "black", "white", "gray",
        "teal", "navy", "maroon", "olive", "silver", "gold", "coral", "salmon", "turquoise", "lavender",
    ];

    public static readonly string[] ProductAdjectives =
    [
        "Small", "Ergonomic", "Rustic", "Intelligent", "Gorgeous", "Incredible", "Practical", "Sleek",
        "Handcrafted", "Refined", "Durable", "Lightweight", "Generic", "Licensed", "Recycled",
    ];

    public static readonly string[] ProductMaterials =
        ["Steel", "Wooden", "Concrete", "Plastic", "Cotton", "Granite", "Rubber", "Leather", "Bamboo", "Bronze"];

    public static readonly string[] ProductNouns =
    [
        "Chair", "Car", "Computer", "Keyboard", "Mouse", "Bike", "Ball", "Gloves", "Pants", "Shirt",
        "Table", "Shoes", "Hat", "Towels", "Soap", "Tuna", "Chicken", "Fish", "Cheese", "Bacon", "Lamp", "Kettle",
    ];

    public static readonly string[] ProductCategories =
    [
        "Books", "Electronics", "Garden", "Grocery", "Health", "Home", "Kids", "Music", "Outdoors",
        "Sports", "Tools", "Toys", "Automotive", "Beauty", "Clothing", "Jewelry", "Movies", "Shoes",
    ];
}
