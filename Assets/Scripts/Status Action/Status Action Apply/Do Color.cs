using UnityEngine;

namespace StatusActions
{
    public class DoColor : StatusActionApply
    {
        public Color color;
        public override string GetNameForContainer()
            => "Do Color";
        public override StatusAction Construct()
            => new DoColor();
        public override string GetDescription()
        => "";
        public override void Apply()
        {
            SpriteSortContainer sorter = host.host.host.host.GetSpriteSortContainer();
            sorter.AddColor(color);
        }
        public override void Cancel()
        {
            SpriteSortContainer sorter = host.host.host.host.GetSpriteSortContainer();
            sorter.RemoveColor(color);
        }
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            color = new Color(container.arguments[0], container.arguments[1], container.arguments[2]);
        }
    }
}