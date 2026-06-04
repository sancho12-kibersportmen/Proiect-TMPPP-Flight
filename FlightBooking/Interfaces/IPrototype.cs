namespace FlightBooking.Interfaces
{
    public interface IPrototype<T> { T ShallowCopy(); T DeepCopy(); }
}
