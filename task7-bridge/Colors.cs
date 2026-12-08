namespace Task7Bridge;

public interface IColor
{
    string Fill(string shapeName);
}

public class RedColor : IColor
{
    public string Fill(string shapeName)
    {
        return $"{shapeName} is filled with red color";
    }
}

public class GreenColor : IColor
{
    public string Fill(string shapeName)
    {
        return $"{shapeName} is filled with green color";
    }
}

public class BlueColor : IColor
{
    public string Fill(string shapeName)
    {
        return $"{shapeName} is filled with blue color";
    }
}
