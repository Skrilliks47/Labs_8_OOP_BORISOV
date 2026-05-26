using System.Collections.Generic;

namespace GenericApp
{
    public class Repository<T> where T : class
    {
        private List<T> _items = new List<T>();
        
        public void Add(T item)
        {
            if (item == null)
                throw new System.ArgumentNullException(nameof(item));
            _items.Add(item);
        }
        
        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return null;
            return _items[index];
        }
        
        public void PrintAll()
        {
            foreach (var item in _items)
            {
                Console.WriteLine(item);
            }
        }
        
        public int Count => _items.Count;
    }
}