

namespace Laboratorna1
{
    using System;

    public class MagazineListHandlerEventArgs : EventArgs
    {
        public string CollectionName { get; set; }
        public string ChangeType { get; set; }
        public int ElementIndex { get; set; }

        public MagazineListHandlerEventArgs(string name, string change, int index)
        {
            CollectionName = name;
            ChangeType = change;
            ElementIndex = index;
        }

        public override string ToString() => $"Collection: {CollectionName}, Change: {ChangeType}, Index: {ElementIndex}";
    }
}
