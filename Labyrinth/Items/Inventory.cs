namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory has at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory.
        /// </summary>
        public IEnumerable<Type> ItemTypes => _items.Select(item => item.GetType());

        /// <summary>
        /// Places an item in the inventory, removing it from another one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken. The item is removed from this inventory.</param>
        /// <param name="nth">Index of the item to take in the source inventory.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the source inventory has no nth item.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            var moved = from._items[nth];

            from._items.RemoveAt(nth);
            _items.Add(moved);
        }

        /// <summary>
        /// Swaps the contents of this inventory with another one.
        /// </summary>
        /// <param name="other">The inventory to swap items with.</param>
        public void SwapItems(Inventory other) =>
            (_items, other._items) = (other._items, _items);

        protected List<ICollectable> _items = item is null ? [] : [item];
    }
}
