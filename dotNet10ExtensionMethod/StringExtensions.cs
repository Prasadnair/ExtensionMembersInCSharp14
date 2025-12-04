namespace dotNet10ExtensionMethod
{
    public static class StringExtensions
    {
        //instance extension member
        extension(string s)
        {
            public int WordCount => s.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }

}
