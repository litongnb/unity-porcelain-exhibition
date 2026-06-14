using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class LiftUpTarget : MonoBehaviour
{
    [Header("--- 动画设置 ---")]
    public float moveDistance = 0.75f;
    public float moveDuration = 1f;

    [Header("--- 玻璃罩 ---")]
    public float glassSlideDistance = 0.6f;  // 玻璃上滑距离
    public float glassSlideDuration = 0.45f;

    [Header("--- 悬停效果 ---")]
    public float hoverScale = 1.15f;         // 悬停时放大倍率
    public float hoverLerpSpeed = 12f;

    [Header("--- 展品索引（-1=自动检测） ---")]
    public int exhibitIndex = -1;

    [Header("--- 展品介绍（留空则自动从数据库填充） ---")]
    public string exhibitName = "展品名称";
    [TextArea(2, 5)]
    public string[] pages = new string[] { "在这里输入展品介绍文字。\n\n如果有多页内容，在数组里增加新元素即可。" };

    private string resolvedName;
    private string[] resolvedPages;
    private Vector3 originalPosition;
    private Vector3 raisedPosition;
    private bool isAnimating = false;
    private Coroutine interactionRoutine;

    // 玻璃
    private Transform glassTransform;
    private Vector3 glassOriginalLocalPos;
    private Coroutine glassCoroutine;

    // 悬停
    private Vector3 originalScale;
    private bool isHovered = false;
    private float hoverT = 0f;

    void Awake()
    {
        if (exhibitIndex < 0)
            AssignSequentialIndex();
    }

    private void AssignSequentialIndex()
    {
        var all = FindObjectsOfType<LiftUpTarget>();
        System.Array.Sort(all, (a, b) => NaturalCompare(a.gameObject.name, b.gameObject.name));
        for (int i = 0; i < all.Length; i++) all[i].exhibitIndex = i;
    }

    private int NaturalCompare(string a, string b)
    {
        int ia = 0, ib = 0;
        while (ia < a.Length && ib < b.Length)
        {
            if (char.IsDigit(a[ia]) && char.IsDigit(b[ib]))
            {
                int sa = ia, sb = ib;
                while (ia < a.Length && char.IsDigit(a[ia])) ia++;
                while (ib < b.Length && char.IsDigit(b[ib])) ib++;
                int na = int.Parse(a.Substring(sa, ia - sa));
                int nb = int.Parse(b.Substring(sb, ib - sb));
                if (na != nb) return na.CompareTo(nb);
            }
            else { if (a[ia] != b[ib]) return a[ia].CompareTo(b[ib]); ia++; ib++; }
        }
        return a.Length.CompareTo(b.Length);
    }

    void Start()
    {
        originalPosition = transform.position;
        raisedPosition = originalPosition + new Vector3(0, moveDistance, 0);
        originalScale = transform.localScale;

        resolvedName = ExhibitDatabase.GetNameOrDefault(exhibitIndex, exhibitName);
        resolvedPages = ExhibitDatabase.GetPagesOrDefault(exhibitIndex, pages);

        glassTransform = transform.Find("Glass");
        if (glassTransform != null)
            glassOriginalLocalPos = glassTransform.localPosition;
    }

    void Update()
    {
        if (DialogueUI.IsOpen) return;
        if (isAnimating) return;

        // ===== 悬停检测 + 缩放效果 =====
        isHovered = false;
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit)
                && (hit.transform == transform || hit.transform.IsChildOf(transform)))
            {
                isHovered = true;
            }
        }

        float targetT = isHovered ? 1f : 0f;
        hoverT = Mathf.Lerp(hoverT, targetT, hoverLerpSpeed * Time.deltaTime);
        // 在 0.001 范围内视为完成，减少微小抖动
        if (Mathf.Abs(hoverT - targetT) < 0.001f) hoverT = targetT;
        transform.localScale = Vector3.Lerp(originalScale, originalScale * hoverScale, hoverT);

        // ===== 点击交互 =====
        if (Input.GetMouseButtonDown(0) && isHovered)
        {
            interactionRoutine = StartCoroutine(InteractionSequence());
        }
    }

    // ==================== 玻璃滑动 ====================

    private IEnumerator SlideGlass(bool open)
    {
        if (glassTransform == null) yield break;

        Vector3 from = glassTransform.localPosition;
        Vector3 to = open
            ? glassOriginalLocalPos + new Vector3(0, glassSlideDistance, 0)  // 上滑打开
            : glassOriginalLocalPos;                                         // 下滑关闭

        float t = 0f;
        while (t < glassSlideDuration)
        {
            t += Time.deltaTime;
            glassTransform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / glassSlideDuration));
            yield return null;
        }
        glassTransform.localPosition = to;
    }

    // ==================== 交互序列 ====================

    private IEnumerator InteractionSequence()
    {
        isAnimating = true;

        // 展品升起 + 玻璃滑开（并行）
        Coroutine rise = StartCoroutine(MoveToPosition(raisedPosition));
        Coroutine glassOpen = StartCoroutine(SlideGlass(true));
        yield return rise;
        yield return glassOpen;

        // 弹出对话
        DialogueUI.Instance.ShowDialogue(resolvedName, resolvedPages);

        // 等待关闭对话
        while (DialogueUI.IsOpen)
            yield return null;

        // 展品降下 + 玻璃滑回
        Coroutine fall = StartCoroutine(MoveToPosition(originalPosition));
        Coroutine glassClose = StartCoroutine(SlideGlass(false));
        yield return fall;
        yield return glassClose;

        isAnimating = false;
    }

    private IEnumerator MoveToPosition(Vector3 target)
    {
        Vector3 start = transform.position;
        float t = 0f;
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, t / moveDuration);
            yield return null;
        }
        transform.position = target;
    }
}
