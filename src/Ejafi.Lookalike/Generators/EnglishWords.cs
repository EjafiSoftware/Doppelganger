namespace Ejafi.Lookalike.Generators;

internal static class EnglishWords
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

    public static readonly string[] FemaleNamePrefixes = ["Ms.", "Mrs.", "Dr."];

    public static readonly string[] MaleNamePrefixes = ["Mr.", "Dr."];

    public static readonly string[] NameSuffixes = ["Jr.", "Sr.", "II", "III", "PhD", "MD"];

    public static readonly string[] JobTitles =
    [
        "Software Engineer", "Data Analyst", "Product Manager", "UX Designer", "Site Reliability Engineer",
        "Payroll Specialist", "Accounts Payable Clerk", "Financial Analyst", "Controller", "Tax Associate",
        "Registered Nurse", "Pharmacy Technician", "Physical Therapist", "Medical Assistant", "Lab Technician",
        "Warehouse Associate", "Forklift Operator", "Logistics Coordinator", "Dispatcher", "Fleet Manager",
        "Store Manager", "Sales Associate", "Account Executive", "Customer Success Manager", "Support Agent",
        "Recruiter", "HR Generalist", "Office Manager", "Executive Assistant", "Facilities Technician",
        "Electrician", "Welder", "Machinist", "Quality Inspector", "Plant Supervisor",
        "Teacher", "Librarian", "Curriculum Developer", "School Counselor", "Research Scientist",
        "Paralegal", "Compliance Officer", "Contract Manager", "Security Analyst", "Network Administrator",
        "Chef", "Line Cook", "Barista", "Event Planner", "Marketing Coordinator",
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

    public static readonly UsState[] States =
    [
        new("Alabama", "AL"), new("Alaska", "AK"), new("Arizona", "AZ"), new("Arkansas", "AR"),
        new("California", "CA"), new("Colorado", "CO"), new("Connecticut", "CT"), new("Delaware", "DE"),
        new("Florida", "FL"), new("Georgia", "GA"), new("Hawaii", "HI"), new("Idaho", "ID"),
        new("Illinois", "IL"), new("Indiana", "IN"), new("Iowa", "IA"), new("Kansas", "KS"),
        new("Kentucky", "KY"), new("Louisiana", "LA"), new("Maine", "ME"), new("Maryland", "MD"),
        new("Massachusetts", "MA"), new("Michigan", "MI"), new("Minnesota", "MN"), new("Mississippi", "MS"),
        new("Missouri", "MO"), new("Montana", "MT"), new("Nebraska", "NE"), new("Nevada", "NV"),
        new("New Hampshire", "NH"), new("New Jersey", "NJ"), new("New Mexico", "NM"), new("New York", "NY"),
        new("North Carolina", "NC"), new("North Dakota", "ND"), new("Ohio", "OH"), new("Oklahoma", "OK"),
        new("Oregon", "OR"), new("Pennsylvania", "PA"), new("Rhode Island", "RI"), new("South Carolina", "SC"),
        new("South Dakota", "SD"), new("Tennessee", "TN"), new("Texas", "TX"), new("Utah", "UT"),
        new("Vermont", "VT"), new("Virginia", "VA"), new("Washington", "WA"), new("West Virginia", "WV"),
        new("Wisconsin", "WI"), new("Wyoming", "WY"),
    ];

    public static readonly Country[] Countries =
    [
        new("United States", "US"), new("Canada", "CA"), new("Mexico", "MX"), new("Brazil", "BR"),
        new("Argentina", "AR"), new("United Kingdom", "GB"), new("Ireland", "IE"), new("France", "FR"),
        new("Germany", "DE"), new("Spain", "ES"), new("Italy", "IT"), new("Netherlands", "NL"),
        new("Sweden", "SE"), new("Norway", "NO"), new("Poland", "PL"), new("Japan", "JP"),
        new("South Korea", "KR"), new("China", "CN"), new("India", "IN"), new("Australia", "AU"),
        new("New Zealand", "NZ"), new("South Africa", "ZA"), new("Nigeria", "NG"), new("Kenya", "KE"),
        new("Egypt", "EG"),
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
        "brightwave", "tallpine", "quillworks", "northpeak", "bluefinch", "copperleaf", "lanternfield", "mapleline",
        "sunharbor", "ironbark", "kestrelbay", "willowmere", "fernhollow", "redcanyon", "clearbrook", "oakline",
    ];

    public static readonly string[] TopLevelDomains = ["com", "net", "org", "io", "dev", "co"];

    public static readonly string[] ReservedDomains = ["example.com", "example.net", "example.org"];

    public static readonly string[] TestCardNumbers =
    [
        "4242424242424242", "4000056655665556", "5555555555554444", "2223003122003222", "5200828282828210",
        "5105105105105100", "6011111111111117", "6011000990139424", "6011981111111113",
    ];

    public static readonly string[] CurrencyCodes =
        ["USD", "EUR", "GBP", "JPY", "CAD", "AUD", "CHF", "CNY", "INR", "MXN", "BRL", "SEK", "NZD", "ZAR"];

    public static readonly string[] Colors =
    [
        "red", "orange", "yellow", "green", "blue", "indigo", "violet", "black", "white", "gray",
        "teal", "navy", "maroon", "olive", "silver", "gold", "coral", "salmon", "turquoise", "lavender",
    ];

    public static readonly string[] ProductLines =
    [
        "Alder", "Kestrel", "Juniper", "Ridgeline", "Halcyon", "Tidewater", "Basalt", "Marlow",
        "Sable", "Fieldstone", "Larkspur", "Ember", "Cascade", "Wren", "Thistle", "Hollis",
    ];

    public static readonly string[] ProductTypes =
    [
        "Cast Iron Skillet", "Wireless Earbuds", "Yoga Mat", "Desk Lamp", "Trail Running Shoes", "Rain Jacket",
        "Insulated Water Bottle", "Mechanical Keyboard", "Standing Desk", "Coffee Grinder", "Throw Blanket",
        "Backpack", "Phone Case", "Cutting Board", "Air Purifier", "Electric Toothbrush", "Wall Clock",
        "Camping Lantern", "Bluetooth Speaker", "Chef's Knife", "Duvet Cover", "Office Chair", "Tea Kettle",
    ];

    public static readonly string[] ProductVariants = ["Pro", "Mini", "XL", "Plus", "2-Pack", "Classic", "Lite"];

    public static readonly string[] ProductCategories =
    [
        "Books", "Electronics", "Garden", "Grocery", "Health", "Home", "Kids", "Music", "Outdoors",
        "Sports", "Tools", "Toys", "Automotive", "Beauty", "Clothing", "Jewelry", "Movies", "Shoes",
    ];
}
