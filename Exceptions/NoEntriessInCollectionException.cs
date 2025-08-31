namespace FastxWebApi.Exceptions
{
    public class NoEntriessInCollectionException : Exception
    {
        public string _message;
        public NoEntriessInCollectionException()
        {
            _message = "Collection is empty";
        }

        public override string Message => _message;
    }
}
