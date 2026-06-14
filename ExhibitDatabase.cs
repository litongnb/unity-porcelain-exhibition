using UnityEngine;

public static class ExhibitDatabase
{
    public struct ExhibitInfo
    {
        public string name;
        public string[] pages;
    }

    public static ExhibitInfo GetContent(int index)
    {
        if (index >= 0 && index < exhibits.Length)
            return exhibits[index];
        return defaultContent;
    }

    public static string[] GetPagesOrDefault(int index, string[] currentPages)
    {
        if (currentPages == null || currentPages.Length == 0 ||
            currentPages[0].Contains("在这里输入展品介绍文字"))
        {
            return GetContent(index).pages;
        }
        return currentPages;
    }

    public static string GetNameOrDefault(int index, string currentName)
    {
        if (string.IsNullOrEmpty(currentName) || currentName == "展品名称")
            return GetContent(index).name;
        return currentName;
    }

    private static ExhibitInfo[] exhibits = new ExhibitInfo[]
    {
        new ExhibitInfo
        {
            name = "青花瓷 — 瓷国之魂",
            pages = new string[]
            {
                "青花瓷，又称白地青花瓷，是中国陶瓷艺术的瑰宝。\n\n它以含氧化钴的钴矿为原料，在白色坯体上描绘纹饰，再罩以透明釉，经1300°C高温一次烧成。钴料经高温烧成后呈蓝色，发色鲜艳，永不褪色。",
                "青花瓷始于唐宋，成熟于元代景德镇，明代成为瓷器主流，清代康熙年间达到顶峰。\n\n它不仅是实用器物，更是中华文化的载体——每一笔勾勒都承载着古人的审美与智慧。",
                "青花瓷的蓝色纹饰在白瓷的映衬下，形成了中国传统文化中「清白」品格的象征。\n\n2005年，「鬼谷子下山」元青花大罐以2.3亿元人民币成交，创下中国艺术品拍卖世界纪录。"
            }
        },
        new ExhibitInfo
        {
            name = "元青花 — 草原与瓷器",
            pages = new string[]
            {
                "元代（1271-1368）是青花瓷走向成熟的黄金时代。\n\n蒙古帝国的辽阔疆域让波斯的钴料（苏麻离青）源源不断地运往景德镇，这种钴料含铁量高，烧成后呈现浓艳深沉的蓝色，并带有自然的铁锈斑。",
                "元青花的纹饰深受伊斯兰文化影响，常见多层装饰带、缠枝花卉、莲瓣纹等。器型也偏大，如大盘、大罐、梅瓶等，符合游牧民族的豪放审美。\n\n这一时期的青花瓷主要用于出口，远销中东和欧洲。"
            }
        },
        new ExhibitInfo
        {
            name = "明青花 — 盛世风华",
            pages = new string[]
            {
                "明代（1368-1644）是青花瓷的鼎盛时期。永乐、宣德年间（1403-1435）的青花瓷被誉为历代之冠。\n\n这一时期使用「苏麻离青」钴料，发色浓艳深沉，因含铁量高而在青花上形成独特的「铁锈斑」，成为鉴定永宣青花的重要依据。",
                "成化年间（1465-1487）改用国产「平等青」，色调淡雅清新。嘉靖时期则使用「回青」，蓝中泛紫，别具一格。\n\n明代青花纹饰以缠枝莲、龙凤、人物故事为主，构图疏朗大方，体现了明代文人审美的最高境界。"
            }
        },
        new ExhibitInfo
        {
            name = "清青花 — 巅峰之技",
            pages = new string[]
            {
                "清代（1644-1912）青花瓷达到了工艺技术的巅峰。康熙青花以「翠毛蓝」著称，使用云南「珠明料」，发色如蓝宝石般清澈明丽。\n\n康熙时期还创造了「分水」技法——通过在钴料中加入不同比例的水，使青花呈现深浅不同的五个色阶，如同水墨画般层次丰富。",
                "雍正、乾隆时期青花更趋精细，纹饰繁复华丽，工艺一丝不苟。\n\n然而乾隆之后，随着国力衰退和审美变迁，青花瓷逐渐走向衰落，但它的艺术价值至今仍被世人珍视。"
            }
        },
        new ExhibitInfo
        {
            name = "龙泉青瓷 — 千峰翠色",
            pages = new string[]
            {
                "龙泉青瓷产于浙江龙泉，是中国青瓷工艺的巅峰代表。\n\n它以当地特有的紫金土和瓷石为原料，施以石灰碱釉，在还原焰中烧成。釉色青碧如玉，古人誉之为「千峰翠色」「雨过天青云破处」。",
                "龙泉青瓷始于三国两晋，盛于南宋。南宋龙泉窑创造了「粉青」和「梅子青」两种经典釉色，达到了中国青瓷美学的顶峰。\n\n粉青釉色柔和淡雅，如春水映月；梅子青釉色翠绿欲滴，如青梅初熟。"
            }
        },
        new ExhibitInfo
        {
            name = "龙泉窑 — 千年窑火",
            pages = new string[]
            {
                "龙泉窑是中国历史上延续时间最长的瓷窑体系之一，窑火绵延1600余年。\n\n传统龙泉窑使用龙窑烧制，依山而建，长达数十米。烧窑时匠人需凭经验判断火候和气氛，「火中取宝」全凭一双慧眼。",
                "龙泉青瓷的釉层极厚，通常需要多次施釉，最厚可达2-3毫米。\n\n厚釉在高温下流动，形成如冰似玉的质感。釉中微小的气泡和未熔石英颗粒对光线产生散射，形成了青瓷特有的乳浊感和温润光泽。"
            }
        },
        new ExhibitInfo
        {
            name = "青花与青瓷 — 双璧同辉",
            pages = new string[]
            {
                "青花瓷和青瓷虽只一字之差，却是两种截然不同的陶瓷工艺。\n\n青花是釉下彩绘——在坯体上画蓝色纹饰再罩透明釉；青瓷是颜色釉——依靠釉料中的铁元素在还原焰中呈现青绿色。",
                "青花之美在于「画」——以钴蓝在瓷胎上作画，如同在白色画布上挥毫；\n青瓷之美在于「釉」——釉色如玉，追求的是温润含蓄、自然天成的质感。\n\n两者共同构成了中国陶瓷「南青北白」之外最璀璨的两大体系。"
            }
        },
        new ExhibitInfo
        {
            name = "青花纹饰 — 白地蓝花",
            pages = new string[]
            {
                "青花瓷的纹饰题材极为丰富，涵盖了自然万象与人文百态。\n\n植物纹：缠枝莲、牡丹、菊花、松竹梅（岁寒三友）、芭蕉等；\n动物纹：龙、凤、麒麟、鱼藻、花鸟等；\n人物纹：婴戏图、高士图、仕女图、历史故事等。",
                "每种纹饰都有其文化寓意：\n缠枝莲——生生不息、连绵不绝；\n牡丹——富贵吉祥；\n龙纹——皇权至上；\n鱼藻——年年有余。\n\n青花纹饰不仅是装饰，更是中华民族的精神图腾。"
            }
        },
        new ExhibitInfo
        {
            name = "器型之美 — 千姿百态",
            pages = new string[]
            {
                "青花瓷器型丰富多样，按功能可分为：\n\n陈设器：梅瓶、玉壶春瓶、天球瓶、赏瓶、将军罐等；\n文房器：笔筒、笔洗、砚滴、印泥盒等；\n饮食器：碗、盘、杯、壶、酒注等；\n礼仪器：香炉、觚、尊、爵等。"
            }
        },
        new ExhibitInfo
        {
            name = "景德镇 — 千年瓷都",
            pages = new string[]
            {
                "景德镇位于江西省东北部，因北宋景德年间（1004-1007）为宫廷烧造御瓷而得名。\n\n这里「水土宜陶」——拥有优质的高岭土和瓷石矿，加上便利的水运交通和周边丰富的森林资源（烧窑燃料），使得景德镇自元代起就成为中国乃至世界的制瓷中心。"
            }
        },
        new ExhibitInfo
        {
            name = "非遗传承 — 匠心不灭",
            pages = new string[]
            {
                "2006年，景德镇手工制瓷技艺和龙泉青瓷烧制技艺被列入第一批国家级非物质文化遗产名录。\n\n2009年，龙泉青瓷传统烧制技艺被联合国教科文组织列入人类非物质文化遗产代表作名录，成为全球首个入选「非遗」的陶瓷类项目。"
            }
        },
        new ExhibitInfo
        {
            name = "走向世界 — 海上丝路",
            pages = new string[]
            {
                "青花瓷自元代起就大量出口，通过海上丝绸之路远销中东、东非、东南亚和欧洲。\n\n在土耳其托普卡帕皇宫和伊朗阿德比尔清真寺，至今收藏着世界上最精美的元明青花瓷。欧洲贵族以收藏中国青花瓷为荣，荷兰代尔夫特蓝陶、德国梅森瓷等都是模仿中国青花瓷而诞生的。"
            }
        }
    };

    private static ExhibitInfo defaultContent = new ExhibitInfo
    {
        name = "青花瓷展品",
        pages = new string[] { "这是一件精美的青花瓷器。\n\n青花瓷是中国传统陶瓷艺术的代表，以其优雅的蓝色纹饰和洁白的瓷胎闻名于世。\n\n点击文字区域或按方向键继续浏览。" }
    };
}
