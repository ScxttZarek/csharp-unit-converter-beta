using System.Globalization;

static double ConvertUnit(string from, string to, double value)
{
    if (!double.IsFinite(value)) throw new ArgumentException("Valor não finito.");
    var result = (from.ToLowerInvariant(), to.ToLowerInvariant()) switch
    {
        ("km", "mi") => value / 1.609344,
        ("mi", "km") => value * 1.609344,
        ("kg", "lb") => value / 0.45359237,
        ("lb", "kg") => value * 0.45359237,
        ("c", "f") => value * 1.8 + 32,
        ("f", "c") => (value - 32) / 1.8,
        _ => throw new ArgumentException("Conversão desconhecida.")
    };
    if (!double.IsFinite(result)) throw new ArgumentException("Resultado fora do intervalo.");
    return result;
}

static void Check(double actual, double expected)
{
    if (Math.Abs(actual - expected) > 1e-8) throw new Exception("Teste falhou.");
}

if (args.Length == 1 && args[0] == "--self-test")
{
    Check(ConvertUnit("km", "mi", 1.609344), 1);
    Check(ConvertUnit("mi", "km", 1), 1.609344);
    Check(ConvertUnit("kg", "lb", 0.45359237), 1);
    Check(ConvertUnit("lb", "kg", 1), 0.45359237);
    Check(ConvertUnit("c", "f", 0), 32);
    Check(ConvertUnit("f", "c", 212), 100);
    Check(ConvertUnit("c", "f", -40), -40);
    bool rejected = false;
    try { ConvertUnit("a", "b", 1); } catch (ArgumentException) { rejected = true; }
    if (!rejected) throw new Exception("Unidade inválida aceita.");
    Console.WriteLine("Testes OK");
    return 0;
}
if (args.Length != 3 || !double.TryParse(args[2], NumberStyles.Float,
    CultureInfo.InvariantCulture, out var value))
{
    Console.Error.WriteLine("Uso: dotnet run -- <de> <para> <valor>");
    return 2;
}
try
{
    var answer = ConvertUnit(args[0], args[1], value);
    Console.WriteLine(answer.ToString("G12", CultureInfo.InvariantCulture) + " " + args[1]);
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 2;
}
