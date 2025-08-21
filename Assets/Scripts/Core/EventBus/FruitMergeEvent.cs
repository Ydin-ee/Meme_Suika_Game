using Core.EventBus;

namespace WatermelonGame.Game.Events
{
    /// <summary>
    /// Event fired when two fruits of the same type collide and merge.
    /// </summary>
    public class FruitMergeEvent : EventBase
    {
        public Fruit.FruitObject Fruit1 { get; }
        public Fruit.FruitObject Fruit2 { get; }

        public FruitMergeEvent(Fruit.FruitObject fruit1, Fruit.FruitObject fruit2)
        {
            Fruit1 = fruit1;
            Fruit2 = fruit2;
        }
    }
}