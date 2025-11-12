namespace GraphQLDemo.Features.Customer
{
    public class CustomerNameTooShortException : Exception
    {
        public CustomerNameTooShortException() : base("Customer name cannot be less than 4.")
        {
        }
    }
}
