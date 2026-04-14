

namespace Laboratorna1
{
    public class ListEntry
    {
        public string CollectionName { get; set; }
        public string ChangeType { get; set; }
        public int Index { get; set; }

        public ListEntry(string name, string change, int index)
        {
            CollectionName = name;
            ChangeType = change;
            Index = index;
        }

        public override string ToString() => $"[{CollectionName}] {ChangeType} (index: {Index})";
 
    }
}
