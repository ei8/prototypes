namespace ei8.Prototypes.HelloWorm
{
    public interface IComponentForm
    {
        object? Component { get; }
    }

    public interface IComponentForm<T> :
        IComponentForm
        where T : IComponent
    {
        T? TypedComponent { get; set; }
    }
}
