
using System.Text;


namespace Laboratorna1
{
    public class Listener
    {
        private List<ListEntry> _entries = new();

        public void HandleEvent(object source, MagazineListHandlerEventArgs args)
        {
            _entries.Add(new ListEntry(args.CollectionName, args.ChangeType, args.ElementIndex));
        }

        public override string ToString()
        {
            StringBuilder sb = new();

            foreach (var e in _entries)
                sb.AppendLine(e.ToString());

            return sb.ToString();
        }
    }
}
