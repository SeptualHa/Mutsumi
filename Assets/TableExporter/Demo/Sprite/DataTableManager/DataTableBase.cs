using System;

public abstract class DataTableBase
{
    public string Name { get; private set; }
    public Type type { get; private set; }

    public virtual void Init(string Name, Type type, object dic)
    {
        this.Name = Name;
        this.type = type;
    }
}
