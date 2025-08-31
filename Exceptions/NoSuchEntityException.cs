namespace FastxWebApi.Exceptions
{
    public class NoSuchEntityException : Exception
    {
        public string _message;

        public NoSuchEntityException()
        {
        }

        public NoSuchEntityException(string v)
        {
            _message = "Entity with the given Id not present";
        }
        public override string Message => _message;
    }
}
