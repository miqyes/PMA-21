namespace task6;

public class ListFileManager
{
    public int ReadSize(string path)
    {
        return int.Parse(File.ReadAllText(path));
    }
}