namespace NogginSign.Protocols.Alpha.Constants;

public static class Counters
{
    public const string COUNTER_1 = "\x08z";
    public const string COUNTER_2 = "\x08{";
    public const string COUNTER_3 = "\x08|";
    public const string COUNTER_4 = "\x08}";
    // Differs from the Python library on purpose. It uses "-", but the protocol manual says "~".
    public const string COUNTER_5 = "\x08~";
}
