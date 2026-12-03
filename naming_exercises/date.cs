using System;
public class DateType {
    private DateTimeOffset Offset;

    public DateType (long milliseconds) {
        Offset = System.DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);
    }
    public DateTimeOffset GetOffset() {
        return Offset;
    }
}
    

    