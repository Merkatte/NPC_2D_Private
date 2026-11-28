using DG.Tweening;
using UnityEngine;

internal sealed class MilitaryTrainingPages
{
    internal enum Page { None, Roster, Detail, Confirm, Session }

    private sealed class Panel
    {
        public readonly Page Page;
        public readonly CanvasGroup Group;
        public readonly RectTransform Rect;
        public readonly Vector2 Rest;

        public Panel(Page page, GameObject root)
        {
            Page = page;
            Group = root.GetComponent<CanvasGroup>();
            Rect = (RectTransform)root.transform;
            Rest = Rect.anchoredPosition;
        }
    }

    private readonly Panel[] _panels;
    private Tween _motion;
    public Page Current { get; private set; }
    public bool IsTransitioning => _motion != null;
    public bool IsConfigured { get; }

    public MilitaryTrainingPages(GameObject roster, GameObject detail, GameObject confirm, GameObject session)
    {
        _panels = new[] { new Panel(Page.Roster, roster), new Panel(Page.Detail, detail),
            new Panel(Page.Confirm, confirm), new Panel(Page.Session, session) };
        IsConfigured = true;
        foreach (Panel panel in _panels)
            if (!panel.Group) IsConfigured = false;
    }

    public void Show(Page next, bool animate)
    {
        if (next == Current && next != Page.None) return;
        _motion?.Kill();
        _motion = null;
        Page previous = Current;
        Current = next;
        if (!animate || previous == Page.None || next == Page.None)
        {
            Settle();
            return;
        }

        float direction = next == Page.Roster || previous == Page.Confirm && next == Page.Detail ? -1f : 1f;
        Apply(previous, direction, 0f);
        _motion = DOVirtual.Float(0f, 1f, 0.3f, t => Apply(previous, direction, t))
            .SetEase(Ease.InOutCubic).SetUpdate(true).OnComplete(Settle);
    }

    private static bool IsVisible(Page panel, Page page)
        => panel == page || panel == Page.Detail && page == Page.Confirm;

    private void Apply(Page previous, float direction, float t)
    {
        foreach (Panel panel in _panels)
        {
            bool wasVisible = IsVisible(panel.Page, previous);
            bool visible = IsVisible(panel.Page, Current);
            panel.Group.gameObject.SetActive(wasVisible || visible);
            panel.Group.interactable = false;
            panel.Group.blocksRaycasts = panel.Page == Page.Confirm && (wasVisible || visible);
            float alpha = wasVisible == visible ? 1f : visible ? t : 1f - t;
            panel.Group.alpha = alpha;
            float offset = panel.Page == Page.Confirm || wasVisible == visible ? 0f
                : (visible ? 1f - t : -t) * direction * panel.Rect.rect.width * 0.055f;
            panel.Rect.anchoredPosition = panel.Rest + Vector2.right * offset;
        }
    }

    private void Settle()
    {
        _motion = null;
        foreach (Panel panel in _panels)
        {
            bool interactive = panel.Page == Current;
            panel.Group.gameObject.SetActive(IsVisible(panel.Page, Current));
            panel.Group.interactable = interactive;
            panel.Group.blocksRaycasts = interactive;
            panel.Group.alpha = 1f;
            panel.Rect.anchoredPosition = panel.Rest;
        }
    }
}
