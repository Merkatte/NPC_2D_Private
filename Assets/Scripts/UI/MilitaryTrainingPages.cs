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
    private readonly RectTransform _viewport;
    private Tween _motion;
    public Page Current { get; private set; }
    public bool IsTransitioning => _motion != null;
    public bool BlocksHeader { get; private set; }
    public bool IsConfigured { get; }

    public MilitaryTrainingPages(GameObject roster, GameObject detail, GameObject confirm, GameObject session)
    {
        _viewport = roster.transform.parent as RectTransform;
        _panels = new[] { new Panel(Page.Roster, roster), new Panel(Page.Detail, detail),
            new Panel(Page.Confirm, confirm), new Panel(Page.Session, session) };
        IsConfigured = _viewport;
        foreach (Panel panel in _panels)
            if (!panel.Group || panel.Rect.parent != _viewport) IsConfigured = false;
    }

    public void Show(Page next, bool animate)
    {
        if (next == Current && next != Page.None) return;
        Page previous = Current;
        Current = next;
        if (!animate || previous == Page.None || next == Page.None)
        {
            _motion?.Kill();
            _motion = null;
            Settle(next);
            return;
        }

        // A live session can end halfway through navigation. Finish the visible slide before
        // moving to the latest requested page, so the current pair never jumps back to its origin.
        if (_motion == null) Slide(previous, next);
    }

    private static bool IsVisible(Page panel, Page page)
        => panel == page || panel == Page.Detail && page == Page.Confirm;

    private void Slide(Page previous, Page next)
    {
        BlocksHeader = previous == Page.Confirm || next == Page.Confirm;
        foreach (Panel panel in _panels)
        {
            bool wasVisible = IsVisible(panel.Page, previous);
            bool visible = IsVisible(panel.Page, next);
            panel.Group.gameObject.SetActive(wasVisible || visible);
            panel.Group.interactable = false;
            panel.Group.blocksRaycasts = wasVisible || visible;
        }
        float direction = next == Page.Roster || previous == Page.Confirm && next == Page.Detail ? -1f : 1f;
        Position(previous, next, direction, 0f);
        _motion = DOVirtual.Float(0f, 1f, 0.3f, t => Position(previous, next, direction, t))
            .SetEase(Ease.InOutCubic).SetUpdate(true).OnComplete(() => CompleteSlide(next));
    }

    private void Position(Page previous, Page next, float direction, float t)
    {
        float travel = direction * _viewport.rect.width;
        foreach (Panel panel in _panels)
        {
            bool outgoing = IsVisible(panel.Page, previous);
            bool incoming = IsVisible(panel.Page, next);
            // The detail behind an opening or closing modal stays still. When leaving that
            // pair, both layers use exactly the same outgoing offset.
            float offset = incoming == outgoing ? 0f : incoming ? (1f - t) * travel : -t * travel;
            panel.Rect.anchoredPosition = panel.Rest + Vector2.right * offset;
        }
    }

    private void CompleteSlide(Page reached)
    {
        _motion = null;
        if (reached == Current) Settle(reached);
        else Slide(reached, Current);
    }

    private void Settle(Page page)
    {
        BlocksHeader = page == Page.Confirm;
        foreach (Panel panel in _panels)
        {
            bool interactive = panel.Page == page;
            panel.Group.gameObject.SetActive(IsVisible(panel.Page, page));
            panel.Group.interactable = interactive;
            panel.Group.blocksRaycasts = interactive;
            panel.Group.alpha = 1f;
            panel.Rect.anchoredPosition = panel.Rest;
        }
    }
}
