using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// 展品对话面板 — 自动创建、青花瓷主题、淡入动画、点击翻页
/// 无需手动挂脚本，首次使用自动初始化
/// </summary>
public class DialogueUI : MonoBehaviour
{
    // ==================== 单例 ====================

    private static DialogueUI _instance;
    public static DialogueUI Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("DialogueManager");
                _instance = go.AddComponent<DialogueUI>();
            }
            return _instance;
        }
    }
    public static bool IsOpen { get; private set; }

    // ==================== 字体 ====================

    private static Font _cjkFont;
    private static bool _fontTried = false;
    private static Font CJKFont
    {
        get
        {
            if (!_fontTried)
            {
                _fontTried = true;
                _cjkFont = CreateCJKFont();
                if (_cjkFont != null)
                    Debug.Log("[DialogueUI] 字体加载成功: " + _cjkFont.name + " | 字体名称: " + string.Join(", ", _cjkFont.fontNames ?? new string[0]));
                else
                    Debug.LogError("[DialogueUI] 所有字体加载方案均失败！");
            }
            return _cjkFont;
        }
    }

    /// <summary>
    /// 创建支持中文的字体。
    /// </summary>
    private static Font CreateCJKFont()
    {
        // === 方案1：项目内字体（Resources/simhei.ttf）===
        Font font = Resources.Load<Font>("simhei");
        if (font != null)
        {
            font.RequestCharactersInTexture(COMMON_CJK);
            Debug.Log("[DialogueUI] 方案1成功: Resources/simhei");
            return font;
        }
        Debug.Log("[DialogueUI] 方案1失败: Resources.Load<Font>(\"simhei\") 返回 null（Unity 可能还未导入字体）");

        // === 方案2：系统字体 CreateDynamicFontFromOSFont ===
        // 尝试不同字体名 + 大纹理尺寸
        string[] fontNames = { "Microsoft YaHei", "SimHei", "黑体", "SimSun", "宋体", "Microsoft JhengHei", "Arial Unicode MS" };
        int[] sizes = { 64, 48, 32 };

        foreach (string name in fontNames)
        {
            foreach (int size in sizes)
            {
                font = TryCreateOSFont(name, size);
                if (font != null)
                {
                    Debug.Log("[DialogueUI] 方案2成功: " + name + " (size=" + size + ")");
                    return font;
                }
            }
        }
        Debug.Log("[DialogueUI] 方案2全部失败");

        // === 方案3：直接新建动态字体 ===
        try
        {
            font = Font.CreateDynamicFontFromOSFont("SimHei", 48);
            if (font != null)
            {
                font.RequestCharactersInTexture(COMMON_CJK);
                Debug.Log("[DialogueUI] 方案3成功: CreateDynamicFontFromOSFont SimHei 48");
                return font;
            }
        }
        catch (System.Exception e)
        {
            Debug.Log("[DialogueUI] 方案3异常: " + e.Message);
        }

        // === 方案4：Arial ===
        Debug.LogWarning("[DialogueUI] 方案4: 回退到 Arial（可能无中文）");
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null)
            font.RequestCharactersInTexture(COMMON_CJK);
        return font;
    }

    private static Font TryCreateOSFont(string fontName, int size)
    {
        try
        {
            Font font = Font.CreateDynamicFontFromOSFont(fontName, size);
            if (font != null)
            {
                font.RequestCharactersInTexture(COMMON_CJK);
                return font;
            }
        }
        catch (System.Exception)
        {
            // 字体名不存在时静默跳过
        }
        return null;
    }

    // 常用中文字符集（覆盖博物馆展览用字 + 常用字）
    private const string COMMON_CJK =
        "的一是在不了有和人这中大为上个国我以要他时来用们生到作地于出就分对成会可主发年动同工也能下过子说产种面而方后多定行学法所民得经十三之进着等部度家电力里如水化高自二理起小物现实加量都两体制机当使点从业本去把性好应开它合还因由其些然前外天政四日那社义事平形相全表间样与关各重新线内数正心反你明看原又么利比或但质气第向道命此变条只没结解问意建月公无系军很情者最立代想已通并提直题党程展五果料象员革位入常文总次品式活设及管特件长求老头基资边流路级少图山统接知较将组见计别她手角期根论运农指几九区强放决西被干做必战先回则任取据处队南给色光门即保治北造百规热领七海口东导器压志世金增争济阶油思术极交受联什认六共权收证改清己美再采转更单风切打白教速花带安场身车例真务具万每目至达走积示议声报斗完类八离华名确才科张信马节话米整空元况今集温传土许步群广石记需段研界拉林律叫且究观越织装影算低持音众书布复容儿须际商非验连断深难近矿千周委素技备半办青省列习响约支般史感劳便团往酸历市克何除消构府称太准精值号率族维划选标写存候毛亲快效斯院查江型眼王按格养易置派层片始却专状育厂京识适属圆包火住调满县局照参红细引听该铁价严龙青瓷展馆非遗龙泉文化博物品赏艺术收藏代传历釉彩器窑工技术师设华名窑遗址古陶玩陈青花瓷粉彩斗彩釉里红青白瓷官窑民窑景德镇元明清宋唐朝宫廷御用精品工艺烧制胎体纹饰造型瓶罐碗盘杯壶炉洗笔筒尊觚匜瓿豆鼎簋敦爵斝觥觯罍卣鑑盏托盆洗砚屏风插点击文字区继续上一关闭阅读";

    // ==================== UI 元素 ====================

    private GameObject overlay;          // 全屏暗色遮罩
    private CanvasGroup panelGroup;      // 面板透明度控制（淡入动画）
    private GameObject panel;
    private Image exhibitImage;          // 展品图片区
    private Text titleText;
    private Text descriptionText;
    private Text pageDotsText;           // 页码点 ● ○ ○
    private Text hintText;               // "点击文字区域继续 ▶"
    private Button prevButton;
    private Button closeButton;

    private string[] currentPages;
    private int currentPageIndex;

    // ==================== 初始化 ====================

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);

        EnsureEventSystem();
        CreateAllUI();
        overlay.SetActive(false);
    }

    void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
            HideDialogue();

        // 键盘左右箭头翻页
        if (IsOpen)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                OnContentClicked(); // 下一步
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                PrevPage();
        }
    }

    // ==================== 公开方法 ====================

    public void ShowDialogue(string title, string[] pages)
    {
        if (pages == null || pages.Length == 0)
        {
            Debug.LogWarning("DialogueUI: 没有介绍内容");
            return;
        }

        currentPages = pages;
        currentPageIndex = 0;
        titleText.text = title;
        IsOpen = true;
        overlay.SetActive(true);
        RefreshPage();
        StartCoroutine(FadeIn());
    }

    public void HideDialogue()
    {
        StartCoroutine(FadeOut());
    }

    // ==================== 翻页逻辑 ====================

    /// <summary>
    /// 点击内容区域：下一页，最后一页则关闭
    /// </summary>
    private void OnContentClicked()
    {
        if (currentPageIndex < currentPages.Length - 1)
            NextPage();
        else
            HideDialogue();
    }

    private void NextPage()
    {
        if (currentPageIndex < currentPages.Length - 1)
        {
            currentPageIndex++;
            StartCoroutine(PageTransition());
        }
    }

    private void PrevPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            StartCoroutine(PageTransition());
        }
    }

    private void RefreshPage()
    {
        descriptionText.text = currentPages[currentPageIndex];

        // 页码圆点指示器
        if (currentPages.Length > 1)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < currentPages.Length; i++)
            {
                if (i > 0) sb.Append("  ");
                sb.Append(i == currentPageIndex ? "●" : "○");
            }
            pageDotsText.text = sb.ToString();
        }
        else
        {
            pageDotsText.text = "";
        }

        // 最后一页显示提示
        bool isLastPage = (currentPageIndex >= currentPages.Length - 1);
        hintText.text = isLastPage ? "点击此处关闭 ✕" : "点击文字区域继续 ▶";

        // 按钮显示
        prevButton.gameObject.SetActive(currentPageIndex > 0);
        closeButton.GetComponentInChildren<Text>().text = isLastPage ? "✕ 关闭阅读" : "✕ 关闭";
    }

    // ==================== 动画 ====================

    private IEnumerator FadeIn()
    {
        panelGroup.alpha = 0f;
        panel.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, t / 0.35f);
            panelGroup.alpha = p;
            panel.transform.localScale = Vector3.Lerp(new Vector3(0.9f, 0.9f, 1f), Vector3.one, p);
            yield return null;
        }
        panelGroup.alpha = 1f;
        panel.transform.localScale = Vector3.one;
    }

    private IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            panelGroup.alpha = 1f - (t / 0.25f);
            yield return null;
        }
        panelGroup.alpha = 0f;
        overlay.SetActive(false);
        IsOpen = false;
    }

    /// <summary>
    /// 翻页过渡：文字短暂淡出再淡入
    /// </summary>
    private IEnumerator PageTransition()
    {
        float t = 0f;
        while (t < 0.15f)
        {
            t += Time.deltaTime;
            descriptionText.color = new Color(0.2f, 0.2f, 0.25f, 1f - t / 0.15f);
            yield return null;
        }

        RefreshPage();

        t = 0f;
        while (t < 0.2f)
        {
            t += Time.deltaTime;
            descriptionText.color = new Color(0.2f, 0.2f, 0.25f, t / 0.2f);
            yield return null;
        }
        descriptionText.color = new Color(0.2f, 0.2f, 0.25f);
    }

    // ==================== UI 构建 ====================

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    private void CreateAllUI()
    {
        Canvas canvas = GetOrCreateCanvas();
        CreateOverlay(canvas);
        CreatePanel(canvas);
    }

    private Canvas GetOrCreateCanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null) return canvas;

        GameObject canvasGO = new GameObject("Canvas");
        canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    /// <summary>
    /// 全屏暗色遮罩（点击关闭）
    /// </summary>
    private void CreateOverlay(Canvas canvas)
    {
        overlay = new GameObject("Overlay");
        overlay.transform.SetParent(canvas.transform, false);

        RectTransform rt = overlay.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        Image img = overlay.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.55f); // 半透明黑色遮罩
        img.raycastTarget = false; // 遮罩本身不拦截点击
    }

    /// <summary>
    /// 对话面板主体
    /// </summary>
    private void CreatePanel(Canvas canvas)
    {
        // --- 面板容器 ---
        panel = new GameObject("DialoguePanel");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRT = panel.AddComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.5f, 0.5f);
        panelRT.anchorMax = new Vector2(0.5f, 0.5f);
        panelRT.pivot = new Vector2(0.5f, 0.5f);
        panelRT.sizeDelta = new Vector2(780, 640); // 增高以容纳图片
        panelRT.anchoredPosition = Vector2.zero;

        // 白色陶瓷质感背景
        Image panelImg = panel.AddComponent<Image>();
        panelImg.color = new Color(0.96f, 0.95f, 0.92f, 1f); // 暖白/米白

        // 青花蓝边框
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(0.18f, 0.3f, 0.55f, 1f); // 青花蓝
        outline.effectDistance = new Vector2(3, -3);

        // 透明度组（淡入动画用）
        panelGroup = panel.AddComponent<CanvasGroup>();

        // 点击面板空白区翻页
        UnityEngine.EventSystems.EventTrigger trigger = panel.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        UnityEngine.EventSystems.EventTrigger.Entry entry = new UnityEngine.EventSystems.EventTrigger.Entry();
        entry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => OnContentClicked());
        trigger.triggers.Add(entry);

        // --- 顶部装饰线 ---
        GameObject topLine = new GameObject("TopLine");
        topLine.transform.SetParent(panel.transform, false);
        RectTransform topLineRT = topLine.AddComponent<RectTransform>();
        topLineRT.anchorMin = new Vector2(0f, 1f);
        topLineRT.anchorMax = new Vector2(1f, 1f);
        topLineRT.pivot = new Vector2(0.5f, 1f);
        topLineRT.sizeDelta = new Vector2(0, 4);
        topLineRT.anchoredPosition = Vector2.zero;
        Image topLineImg = topLine.AddComponent<Image>();
        topLineImg.color = new Color(0.18f, 0.3f, 0.55f, 0.8f); // 青花蓝

        // --- 展品图片区（顶部 120px 高） ---
        GameObject imgGO = new GameObject("ExhibitImage");
        imgGO.transform.SetParent(panel.transform, false);
        RectTransform imgRT = imgGO.AddComponent<RectTransform>();
        imgRT.anchorMin = new Vector2(0f, 1f);
        imgRT.anchorMax = new Vector2(1f, 1f);
        imgRT.pivot = new Vector2(0.5f, 1f);
        imgRT.sizeDelta = new Vector2(-20, 120);
        imgRT.anchoredPosition = new Vector2(0, -6);
        exhibitImage = imgGO.AddComponent<Image>();
        // 青花底色+装饰边框
        exhibitImage.color = new Color(0.88f, 0.90f, 0.94f, 1f);
        Outline imgOutline = imgGO.AddComponent<Outline>();
        imgOutline.effectColor = new Color(0.18f, 0.3f, 0.55f, 0.4f);
        imgOutline.effectDistance = new Vector2(1, -1);

        // 图片占位标签
        Text imgLabel = MakeText("ImgLabel", imgGO.transform,
            yAnchor: 0.5f, yPivot: 0.5f, yPos: 0,
            w: 300, h: 30,
            fontSize: 16, color: new Color(0.3f, 0.35f, 0.5f, 0.5f),
            bold: false, align: TextAnchor.MiddleCenter);
        imgLabel.text = "「 展 品 图 片 」";

        // --- 标题 ---
        titleText = MakeText("TitleText", panel.transform,
            yAnchor: 1f, yPivot: 1f, yPos: -148,
            w: 680, h: 50,
            fontSize: 32, color: new Color(0.15f, 0.22f, 0.42f), // 深蓝
            bold: true, align: TextAnchor.UpperCenter);

        // --- 标题下分隔线 ---
        GameObject titleSep = new GameObject("TitleSeparator");
        titleSep.transform.SetParent(panel.transform, false);
        RectTransform titleSepRT = titleSep.AddComponent<RectTransform>();
        titleSepRT.anchorMin = new Vector2(0.5f, 1f);
        titleSepRT.anchorMax = new Vector2(0.5f, 1f);
        titleSepRT.pivot = new Vector2(0.5f, 1f);
        titleSepRT.sizeDelta = new Vector2(120, 2);
        titleSepRT.anchoredPosition = new Vector2(0, -205);
        Image titleSepImg = titleSep.AddComponent<Image>();
        titleSepImg.color = new Color(0.7f, 0.6f, 0.35f, 0.7f); // 暗金色

        // --- 描述文字（可点击翻页） ---
        descriptionText = MakeText("DescriptionText", panel.transform,
            yAnchor: 0.5f, yPivot: 0.5f, yPos: -10,
            w: 660, h: 220,
            fontSize: 22, color: new Color(0.2f, 0.2f, 0.25f),
            bold: false, align: TextAnchor.MiddleCenter);
        descriptionText.horizontalOverflow = HorizontalWrapMode.Wrap;
        descriptionText.verticalOverflow = VerticalWrapMode.Overflow;
        descriptionText.lineSpacing = 1.4f;
        // 描述文字本身也响应点击翻页
        descriptionText.raycastTarget = true;
        UnityEngine.EventSystems.EventTrigger descTrigger = descriptionText.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        UnityEngine.EventSystems.EventTrigger.Entry descEntry = new UnityEngine.EventSystems.EventTrigger.Entry();
        descEntry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerClick;
        descEntry.callback.AddListener((data) => OnContentClicked());
        descTrigger.triggers.Add(descEntry);

        // --- 页码圆点 ---
        pageDotsText = MakeText("PageDots", panel.transform,
            yAnchor: 0f, yPivot: 0f, yPos: 90,
            w: 300, h: 28,
            fontSize: 16, color: new Color(0.6f, 0.55f, 0.5f),
            bold: false, align: TextAnchor.MiddleCenter);

        // --- 提示文字 ---
        hintText = MakeText("HintText", panel.transform,
            yAnchor: 0f, yPivot: 0f, yPos: 65,
            w: 400, h: 24,
            fontSize: 14, color: new Color(0.5f, 0.45f, 0.4f, 0.7f),
            bold: false, align: TextAnchor.MiddleCenter);

        // --- 底部装饰线 ---
        GameObject botLine = new GameObject("BottomLine");
        botLine.transform.SetParent(panel.transform, false);
        RectTransform botLineRT = botLine.AddComponent<RectTransform>();
        botLineRT.anchorMin = new Vector2(0f, 0f);
        botLineRT.anchorMax = new Vector2(1f, 0f);
        botLineRT.pivot = new Vector2(0.5f, 0f);
        botLineRT.sizeDelta = new Vector2(0, 2);
        botLineRT.anchoredPosition = Vector2.zero;
        Image botLineImg = botLine.AddComponent<Image>();
        botLineImg.color = new Color(0.18f, 0.3f, 0.55f, 0.3f);

        // --- 按钮 ---
        CreateButtons();
    }

    private void CreateButtons()
    {
        // 按钮容器
        GameObject btnRow = new GameObject("ButtonRow");
        btnRow.transform.SetParent(panel.transform, false);
        RectTransform rowRT = btnRow.AddComponent<RectTransform>();
        rowRT.anchorMin = new Vector2(0.5f, 0f);
        rowRT.anchorMax = new Vector2(0.5f, 0f);
        rowRT.pivot = new Vector2(0.5f, 0f);
        rowRT.sizeDelta = new Vector2(400, 42);
        rowRT.anchoredPosition = new Vector2(0, 22);

        HorizontalLayoutGroup layout = btnRow.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 20;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        // 上一步
        prevButton = MakeButton("PrevBtn", "← 上一步", btnRow.transform,
            new Vector2(130, 38), PrevPage,
            new Color(0.22f, 0.34f, 0.58f)); // 青花蓝按钮

        // 关闭
        closeButton = MakeButton("CloseBtn", "✕ 关闭", btnRow.transform,
            new Vector2(120, 38), HideDialogue,
            new Color(0.45f, 0.35f, 0.25f)); // 暖灰/铜色
    }

    // ==================== 辅助方法 ====================

    private Text MakeText(string name, Transform parent,
        float yAnchor, float yPivot, float yPos,
        float w, float h, int fontSize, Color color, bool bold, TextAnchor align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        Text text = go.AddComponent<Text>();
        text.font = CJKFont;
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.alignment = align;
        text.raycastTarget = false;

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, yAnchor);
        rt.anchorMax = new Vector2(0.5f, yAnchor);
        rt.pivot = new Vector2(0.5f, yPivot);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(0, yPos);

        return text;
    }

    private Button MakeButton(string name, string label, Transform parent,
        Vector2 size, UnityEngine.Events.UnityAction onClick, Color bgColor)
    {
        GameObject btnGO = new GameObject(name);
        btnGO.transform.SetParent(parent, false);

        Image img = btnGO.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.3f;
        cb.pressedColor = bgColor * 0.75f;
        cb.selectedColor = bgColor * 1.15f;
        cb.fadeDuration = 0.1f;
        btn.colors = cb;
        btn.onClick.AddListener(onClick);

        RectTransform btnRT = btnGO.GetComponent<RectTransform>();
        btnRT.sizeDelta = size;

        // 轻微圆角效果（通过 Shadow 模拟）
        Shadow shadow = btnGO.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.25f);
        shadow.effectDistance = new Vector2(1, -1);

        LayoutElement le = btnGO.AddComponent<LayoutElement>();
        le.preferredWidth = size.x;
        le.preferredHeight = size.y;

        // 按钮文字
        GameObject labelGO = new GameObject("Label");
        labelGO.transform.SetParent(btnGO.transform, false);
        Text labelText = labelGO.AddComponent<Text>();
        labelText.font = CJKFont;
        labelText.text = label;
        labelText.fontSize = 16;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.raycastTarget = false;

        RectTransform labelRT = labelGO.GetComponent<RectTransform>();
        labelRT.anchorMin = Vector2.zero;
        labelRT.anchorMax = Vector2.one;
        labelRT.sizeDelta = Vector2.zero;

        return btn;
    }

    void OnDestroy()
    {
        if (_instance == this)
            _instance = null;
    }
}
