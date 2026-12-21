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
            Debug.Log("Do Color Apply");
            SpriteSortContainer sorter = physUnit.GetSpriteSortContainer();
            sorter.AddColor(color);
        }
        public override void Cancel()
        {
            Debug.Log("Do Color Cancel");
            SpriteSortContainer sorter = physUnit.GetSpriteSortContainer();
            sorter.RemoveColor(color);
        }
        public override void ConfigureByContainer(StatusActionContainer container)
        {
            color = new Color(container.arguments[0], container.arguments[1], container.arguments[2]);
        }
    }
}