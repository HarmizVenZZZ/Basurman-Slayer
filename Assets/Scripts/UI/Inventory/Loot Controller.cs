using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UI
{
    public class LootController : MonoBehaviour
    {
        public readonly UnityEvent onCurrentUpdate = new UnityEvent();
        public static LootController inst;
        public AudioSource soundOpen;
        public AudioSource soundClose;
        public State state = State.Open;
        public RectTransform mask;
        public float height = 216;
        public float time = 0;
        public float timeMax = 0.2f;
        public static List<LootBag> bags = new List<LootBag>();
        LootBag current = null;
        public static void AddBag(LootBag bag)
        {
            if (!bags.Contains(bag))
            {
                bags.Add(bag);
                if (inst.current == null)
                {
                    inst.SetCurrentBag(bag);
                }
            }
        }
        public static void RemoveBag(LootBag bag)
        {
            if (bags.Contains(bag))
            {
                bags.Remove(bag);
                if (inst.current == bag)
                {
                    if (bags.Count > 0)
                    {
                        inst.SetCurrentBag(bags[0]);
                    }
                    else
                    {
                        inst.SetCurrentBag(null);
                    }
                }
            }
        }
        public void SetCurrentBag(LootBag bag)
        {
            if (current != bag)
            {
                if (bag == null)
                {
                    ChangeState(State.Closing);
                }
                else
                {
                    InventoryController.inst.StartTrackLootBag(bag);
                    if (current == null)
                    {
                        ChangeState(State.Opening);
                    }
                }
                current = bag;
                onCurrentUpdate.Invoke();
            }
        }
        public LootBag GetCurrentBag() => current;
        public enum State
        {
            Open,
            Opening,
            Closing,
            Closed
        }
        private void Start()
        {
            inst = this;
            ChangeState(State.Closed);
        }
        private void Update()
        {
            switch (state)
            {
                case State.Opening:
                    time += Time.deltaTime;
                    mask.sizeDelta = new Vector2(0, -(1f - time / timeMax) * height);
                    if (time >= timeMax)
                    {
                        ChangeState(State.Open);
                    }
                    break;
                case State.Closing:
                    time += Time.deltaTime;
                    mask.sizeDelta = new Vector2(0, -(time / timeMax) * height);
                    if (time >= timeMax)
                    {
                        ChangeState(State.Closed);
                    }
                    break;
                case State.Closed:
                    break;
                case State.Open:
                    break;
            }
        }
        public GameObject panel;
        public static void ChangeState(State state)
        {
            if (state != inst.state)
            {
                inst.time = 0;
                inst.state = state;
                switch (state)
                {
                    case State.Open:
                        inst.mask.sizeDelta = new Vector2();
                        break;
                    case State.Closed:
                        inst.mask.sizeDelta = new Vector2(0, -inst.height);
                        break;
                    case State.Opening:
                        inst.soundOpen.Play();
                        break;
                    case State.Closing:
                        inst.soundClose.Play();
                        break;
                }
            }
        }
    }
}