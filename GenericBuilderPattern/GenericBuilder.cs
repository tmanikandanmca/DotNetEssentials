namespace GenericBuilderPattern;

public class GenericBuilder<T> where T : new()
{
    private T _instance = new();
    public GenericBuilder<T> Set(Action<T> setter) {
        setter(_instance);
        return this;
    }
    public T Build() => _instance;
}