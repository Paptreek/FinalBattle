public abstract class ItemAction
{
    public abstract string Name { get; }
    public abstract void ExecuteItem(Character character, Party party);
}