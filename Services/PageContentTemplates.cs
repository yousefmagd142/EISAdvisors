using EISAdvisors.Web.Models;

namespace EISAdvisors.Web.Services
{
    /// <summary>
    /// Single source of truth for the site's editable content: the seed data loaded into
    /// PageContents on first run, and the (PageKey, SectionKey) pairs that the admin UI treats
    /// as repeatable (Add/Delete Item). The shape (FieldKeys/ContentTypes/Labels) needed to add a
    /// new item to a repeatable section is derived at runtime from an existing item in that
    /// section, rather than duplicated here.
    /// </summary>
    public static class PageContentTemplates
    {
        public static readonly HashSet<(string PageKey, string SectionKey)> RepeatableSections = new()
        {
            ("Layout", "FooterEmails"), ("Layout", "SocialLinks"),
            ("Home", "HeroBadges"), ("Home", "MediaShowcase"), ("Home", "Cards"),
            ("About", "Bullets"),
            ("Services", "Cards"), ("Services", "EngagementItems"),
            ("Contact", "EmailList"),
            ("Profile", "ListA"), ("Profile", "ListB"), ("Profile", "WhyList"),
            ("Training", "Tracks"), ("Training", "Delivery"), ("Training", "Measurement"), ("Training", "Videos"),
            ("Consulting", "ListA"), ("Consulting", "ListB"), ("Consulting", "EngageSteps"),
            ("Operations", "ListA"), ("Operations", "ListB"), ("Operations", "Deliverables"), ("Operations", "Stats"), ("Operations", "Process"),
            ("HR", "ListA"), ("HR", "ListB"), ("HR", "Deliverables"), ("HR", "Stats"), ("HR", "Process"),
            ("Finance", "ListA"), ("Finance", "ListB"), ("Finance", "Deliverables"), ("Finance", "Stats"), ("Finance", "Process"),
            ("IT", "ListA"), ("IT", "ListB"), ("IT", "Deliverables"), ("IT", "Stats"), ("IT", "Process"),
        };

        private static PageContent PC(string page, string section, int item, string field, PageContentType type, string label, string en, string? ar = null)
            => new PageContent { PageKey = page, SectionKey = section, ItemIndex = item, FieldKey = field, ContentType = type, Label = label, ValueEn = en, ValueAr = ar };

        public static List<PageContent> GetSeedData()
        {
            var list = new List<PageContent>();

            // ===================== Layout (nav + footer, shown on every page) =====================
            list.AddRange(new[]
            {
                PC("Layout","Nav",0,"Profile", PageContentType.Text, "Nav: Profile", "Profile", "الملف التعريفي"),
                PC("Layout","Nav",0,"Programs", PageContentType.Text, "Nav: Programs", "Programs", "البرامج التدريبية"),
                PC("Layout","Nav",0,"Consulting", PageContentType.Text, "Nav: Consulting", "Consulting", "الاستشارات"),
                PC("Layout","Nav",0,"Operations", PageContentType.Text, "Nav: Operations", "Operations", "العمليات"),
                PC("Layout","Nav",0,"HR", PageContentType.Text, "Nav: HR", "HR", "الموارد البشرية"),
                PC("Layout","Nav",0,"Finance", PageContentType.Text, "Nav: Finance", "Finance", "المالية"),
                PC("Layout","Nav",0,"IT", PageContentType.Text, "Nav: IT", "IT", "تقنية المعلومات"),
                PC("Layout","Nav",0,"Services", PageContentType.Text, "Nav: Services", "Services", "الخدمات"),
                PC("Layout","Nav",0,"About", PageContentType.Text, "Nav: About", "About", "من نحن"),
                PC("Layout","Nav",0,"Contact", PageContentType.Text, "Nav: Contact", "Contact", "تواصل معنا"),
                PC("Layout","Nav",0,"AdminLink", PageContentType.Text, "Nav: Admin link", "Admin", "لوحة التحكم"),

                PC("Layout","Footer",0,"CopyrightText", PageContentType.Text, "Footer: copyright brand text", "EIS Advisors"),

                PC("Layout","FooterEmails",0,"Label", PageContentType.Text, "Footer email 1 label", "General", "عام"),
                PC("Layout","FooterEmails",0,"Email", PageContentType.Url, "Footer email 1 address", "info@eisadvisors.com"),
                PC("Layout","FooterEmails",1,"Label", PageContentType.Text, "Footer email 2 label", "Inquiries", "الاستفسارات"),
                PC("Layout","FooterEmails",1,"Email", PageContentType.Url, "Footer email 2 address", "contact@eisadvisors.com"),
                PC("Layout","FooterEmails",2,"Label", PageContentType.Text, "Footer email 3 label", "Support", "الدعم الفني"),
                PC("Layout","FooterEmails",2,"Email", PageContentType.Url, "Footer email 3 address", "support@eisadvisors.com"),
                PC("Layout","FooterEmails",3,"Label", PageContentType.Text, "Footer email 4 label", "Training", "التدريب"),
                PC("Layout","FooterEmails",3,"Email", PageContentType.Url, "Footer email 4 address", "training@eisadvisors.com"),
                PC("Layout","FooterEmails",4,"Label", PageContentType.Text, "Footer email 5 label", "Consulting", "الاستشارات"),
                PC("Layout","FooterEmails",4,"Email", PageContentType.Url, "Footer email 5 address", "consulting@eisadvisors.com"),

                PC("Layout","SocialLinks",0,"Platform", PageContentType.Text, "Social 1 name", "LinkedIn", "لينكدإن"),
                PC("Layout","SocialLinks",0,"Url", PageContentType.Url, "Social 1 URL", "https://www.linkedin.com/company/eisadvisors"),
                PC("Layout","SocialLinks",1,"Platform", PageContentType.Text, "Social 2 name", "X (Twitter)", "إكس (تويتر)"),
                PC("Layout","SocialLinks",1,"Url", PageContentType.Url, "Social 2 URL", "https://twitter.com/eisadvisors"),
                PC("Layout","SocialLinks",2,"Platform", PageContentType.Text, "Social 3 name", "YouTube", "يوتيوب"),
                PC("Layout","SocialLinks",2,"Url", PageContentType.Url, "Social 3 URL", "https://www.youtube.com/"),
                PC("Layout","SocialLinks",3,"Platform", PageContentType.Text, "Social 4 name", "Facebook", "فيسبوك"),
                PC("Layout","SocialLinks",3,"Url", PageContentType.Url, "Social 4 URL", "https://www.facebook.com/eisadvisors"),
                PC("Layout","SocialLinks",4,"Platform", PageContentType.Text, "Social 5 name", "Instagram", "إنستغرام"),
                PC("Layout","SocialLinks",4,"Url", PageContentType.Url, "Social 5 URL", "https://www.instagram.com/eisadvisors"),
            });

            // ===================== Home =====================
            list.AddRange(new[]
            {
                PC("Home","Hero",0,"Title", PageContentType.Html, "Hero title",
                    "Consulting &amp; Training reimagined with a <span class=\"text-gradient\">Stellar</span> experience.",
                    "استشارات وتدريب بإعادة ابتكار لتجربة <span class=\"text-gradient\">استثنائية</span>."),
                PC("Home","Hero",0,"Lead", PageContentType.Text, "Hero lead paragraph",
                    "Fluid animations, rich visual frames, and a fast UI inspired by your reference site—now powered by your own media.",
                    "رسوم متحركة سلسة، وأطر بصرية غنية، وواجهة مستخدم سريعة مستوحاة من موقعكم المرجعي — مدعومة الآن بوسائطكم الخاصة."),
                PC("Home","Hero",0,"CtaPrimaryText", PageContentType.Text, "Primary CTA button text", "Start a project", "ابدأ مشروعًا"),
                PC("Home","Hero",0,"CtaSecondaryText", PageContentType.Text, "Secondary CTA button text", "View profile", "عرض الملف التعريفي"),
                PC("Home","Hero",0,"Video", PageContentType.Video, "Hero background video", "~/media/videos/istockphoto-1402594148-640_adpp_is.mp4"),

                PC("Home","HeroBadges",0,"Text", PageContentType.Text, "Hero badge 1", "Operations Excellence", "التميز التشغيلي"),
                PC("Home","HeroBadges",1,"Text", PageContentType.Text, "Hero badge 2", "Digital Transformation", "التحول الرقمي"),
                PC("Home","HeroBadges",2,"Text", PageContentType.Text, "Hero badge 3", "Training Programs", "البرامج التدريبية"),

                PC("Home","FeaturedVideosHeading",0,"Title", PageContentType.Text, "Featured videos heading", "Featured YouTube videos", "مقاطع فيديو مختارة من يوتيوب"),

                PC("Home","MediaShowcaseHeading",0,"Title", PageContentType.Text, "Media showcase heading", "Media showcase", "معرض الوسائط"),
                PC("Home","MediaShowcase",0,"Video", PageContentType.Video, "Showcase video 1", "~/media/videos/istockphoto-1402594148-640_adpp_is.mp4"),
                PC("Home","MediaShowcase",1,"Video", PageContentType.Video, "Showcase video 2", "~/media/videos/istockphoto-2055981060-640_adpp_is.mp4"),
                PC("Home","MediaShowcase",2,"Video", PageContentType.Video, "Showcase video 3", "~/media/videos/istockphoto-929555652-640_adpp_is.mp4"),
                PC("Home","MediaShowcase",3,"Video", PageContentType.Video, "Showcase video 4", "~/media/videos/istockphoto-1586462621-640_adpp_is.mp4"),

                PC("Home","Cards",0,"Title", PageContentType.Text, "Card 1 title", "Advisory", "الاستشارات"),
                PC("Home","Cards",0,"Text", PageContentType.Text, "Card 1 text", "Strategy, operations, and finance—aligned to measurable outcomes.", "الاستراتيجية، والعمليات، والمالية — متوافقة مع نتائج قابلة للقياس."),
                PC("Home","Cards",1,"Title", PageContentType.Text, "Card 2 title", "Enablement", "التمكين"),
                PC("Home","Cards",1,"Text", PageContentType.Text, "Card 2 text", "Role-based training tracks, workshops, and on-the-job coaching.", "مسارات تدريبية حسب الدور الوظيفي، وورش عمل، وتدريب أثناء العمل."),
                PC("Home","Cards",2,"Title", PageContentType.Text, "Card 3 title", "Delivery", "التنفيذ"),
                PC("Home","Cards",2,"Text", PageContentType.Text, "Card 3 text", "Implementation with clear governance, KPIs, and change management.", "تنفيذ بحوكمة واضحة، ومؤشرات أداء رئيسية، وإدارة للتغيير."),
            });

            // ===================== About =====================
            list.AddRange(new[]
            {
                PC("About","Hero",0,"Title", PageContentType.Text, "Title", "About EIS Advisors", "عن EIS Advisors"),
                PC("About","Hero",0,"Lead", PageContentType.Text, "Lead paragraph",
                    "We are a GCC-based consulting and training firm. Our work blends practical operating experience with modern analytics and human-centered design.",
                    "نحن شركة استشارات وتدريب مقرها دول مجلس التعاون الخليجي. يجمع عملنا بين الخبرة التشغيلية العملية والتحليلات الحديثة والتصميم الذي يركّز على الإنسان."),
                PC("About","Hero",0,"ClosingTextBefore", PageContentType.Text, "Closing text before link", "Want references or sample deliverables? ", "هل ترغب في مراجع أو نماذج من مخرجاتنا؟ "),
                PC("About","Hero",0,"ClosingLinkText", PageContentType.Text, "Closing link text", "Contact us", "تواصل معنا"),
                PC("About","Hero",0,"ClosingTextAfter", PageContentType.Text, "Closing text after link", " and we'll share a tailored pack.", " وسنشارككم حزمة مخصصة."),

                PC("About","Bullets",0,"Label", PageContentType.Text, "Bullet 1 label", "What makes us different:", "ما يميزنا:"),
                PC("About","Bullets",0,"Text", PageContentType.Text, "Bullet 1 text", "measurable KPIs, clear hand-over, and capability transfer.", "مؤشرات أداء قابلة للقياس، وتسليم واضح، ونقل للمعرفة والقدرات."),
                PC("About","Bullets",1,"Label", PageContentType.Text, "Bullet 2 label", "Tooling:", "الأدوات:"),
                PC("About","Bullets",1,"Text", PageContentType.Text, "Bullet 2 text", "BPMN, Power BI dashboards, RACI & SOP playbooks.", "نمذجة العمليات BPMN، ولوحات بيانات Power BI، ومصفوفات RACI وأدلة الإجراءات التشغيلية القياسية."),
                PC("About","Bullets",2,"Label", PageContentType.Text, "Bullet 3 label", "Quality & compliance:", "الجودة والامتثال:"),
                PC("About","Bullets",2,"Text", PageContentType.Text, "Bullet 3 text", "risk-aware designs and documented controls.", "تصاميم واعية بالمخاطر وضوابط موثقة."),

                PC("About","Media",0,"Image", PageContentType.Image, "About image", "~/media/images/istockphoto-940508478-612x612.jpg"),
            });

            // ===================== Services =====================
            list.AddRange(new[]
            {
                PC("Services","Hero",0,"Title", PageContentType.Text, "Title", "Our Services", "خدماتنا"),

                PC("Services","Cards",0,"Title", PageContentType.Text, "Card 1 title", "Advisory", "الاستشارات"),
                PC("Services","Cards",0,"Text", PageContentType.Text, "Card 1 text", "Strategy, operating model, governance and KPIs to translate vision into execution.", "الاستراتيجية، ونموذج التشغيل، والحوكمة، ومؤشرات الأداء لترجمة الرؤية إلى تنفيذ فعلي."),
                PC("Services","Cards",1,"Title", PageContentType.Text, "Card 2 title", "Operations", "العمليات"),
                PC("Services","Cards",1,"Text", PageContentType.Text, "Card 2 text", "Process redesign, SOPs, SLAs, quality and analytics for service excellence.", "إعادة تصميم العمليات، وإجراءات التشغيل القياسية، واتفاقيات مستوى الخدمة، والجودة والتحليلات لتحقيق التميز في الخدمة."),
                PC("Services","Cards",2,"Title", PageContentType.Text, "Card 3 title", "Training", "التدريب"),
                PC("Services","Cards",2,"Text", PageContentType.Text, "Card 3 text", "Role-based programs, ToT, and coaching with measurable performance outcomes.", "برامج حسب الدور الوظيفي، وتدريب المدربين، والتوجيه مع نتائج أداء قابلة للقياس."),

                PC("Services","Engagement",0,"Title", PageContentType.Text, "Engagement heading", "Engagement Models", "نماذج التعاقد"),
                PC("Services","EngagementItems",0,"Text", PageContentType.Text, "Engagement item 1", "Fixed-scope projects with defined deliverables", "مشاريع بنطاق ثابت ومخرجات محددة"),
                PC("Services","EngagementItems",1,"Text", PageContentType.Text, "Engagement item 2", "Time & Materials for flexible advisory", "الوقت والجهد (Time & Materials) للاستشارات المرنة"),
                PC("Services","EngagementItems",2,"Text", PageContentType.Text, "Engagement item 3", "Monthly retainers for ongoing PMO/Excellence support", "عقود شهرية لدعم مستمر لمكتب إدارة المشاريع والتميز المؤسسي"),

                PC("Services","Media",0,"Image", PageContentType.Image, "Services image", "~/media/images/istockphoto-514104812-612x612.jpg"),
            });

            // ===================== Contact =====================
            list.AddRange(new[]
            {
                PC("Contact","Hero",0,"Title", PageContentType.Text, "Title", "Contact us", "تواصل معنا"),

                PC("Contact","EmailList",0,"Label", PageContentType.Text, "Email 1 label", "General", "عام"),
                PC("Contact","EmailList",0,"Email", PageContentType.Url, "Email 1 address", "info@eisadvisors.com"),
                PC("Contact","EmailList",1,"Label", PageContentType.Text, "Email 2 label", "Inquiries", "الاستفسارات"),
                PC("Contact","EmailList",1,"Email", PageContentType.Url, "Email 2 address", "contact@eisadvisors.com"),
                PC("Contact","EmailList",2,"Label", PageContentType.Text, "Email 3 label", "Support", "الدعم الفني"),
                PC("Contact","EmailList",2,"Email", PageContentType.Url, "Email 3 address", "support@eisadvisors.com"),
                PC("Contact","EmailList",3,"Label", PageContentType.Text, "Email 4 label", "Training", "التدريب"),
                PC("Contact","EmailList",3,"Email", PageContentType.Url, "Email 4 address", "training@eisadvisors.com"),
                PC("Contact","EmailList",4,"Label", PageContentType.Text, "Email 5 label", "Consulting", "الاستشارات"),
                PC("Contact","EmailList",4,"Email", PageContentType.Url, "Email 5 address", "consulting@eisadvisors.com"),

                PC("Contact","Form",0,"NameLabel", PageContentType.Text, "Name field label", "Name", "الاسم"),
                PC("Contact","Form",0,"EmailLabel", PageContentType.Text, "Email field label", "Email", "البريد الإلكتروني"),
                PC("Contact","Form",0,"SubjectLabel", PageContentType.Text, "Subject field label", "Subject", "الموضوع"),
                PC("Contact","Form",0,"MessageLabel", PageContentType.Text, "Message field label", "Message", "الرسالة"),
                PC("Contact","Form",0,"SubmitLabel", PageContentType.Text, "Submit button text", "Send", "إرسال"),
            });

            // ===================== Profile =====================
            list.AddRange(new[]
            {
                PC("Profile","Hero",0,"Title", PageContentType.Text, "Title", "EIS Advisors — Company Profile", "EIS Advisors — الملف التعريفي للشركة"),
                PC("Profile","Hero",0,"Lead", PageContentType.Text, "Lead paragraph",
                    "We are a consulting and training partner focused on measurable business impact—operations, strategy execution, digital enablement and people capability.",
                    "نحن شريك استشارات وتدريب نركّز على تحقيق أثر تجاري قابل للقياس — في العمليات، وتنفيذ الاستراتيجية، والتمكين الرقمي، وبناء قدرات الأفراد."),

                PC("Profile","ListA",0,"Text", PageContentType.Text, "List A item 1", "Mission: build capable, data-driven organizations", "المهمة: بناء مؤسسات قادرة تعتمد على البيانات"),
                PC("Profile","ListA",1,"Text", PageContentType.Text, "List A item 2", "Vision: sustainable performance & customer impact", "الرؤية: أداء مستدام وأثر ملموس للعملاء"),
                PC("Profile","ListA",2,"Text", PageContentType.Text, "List A item 3", "Values: Integrity, Impact, Partnership, Learning", "القيم: النزاهة، الأثر، الشراكة، التعلم"),

                PC("Profile","ListB",0,"Text", PageContentType.Text, "List B item 1", "Industries: Government, Services, Education, SMEs", "القطاعات: الحكومي، الخدمات، التعليم، المنشآت الصغيرة والمتوسطة"),
                PC("Profile","ListB",1,"Text", PageContentType.Text, "List B item 2", "Footprint: GCC & Middle East", "نطاق العمل: دول مجلس التعاون الخليجي والشرق الأوسط"),
                PC("Profile","ListB",2,"Text", PageContentType.Text, "List B item 3", "Languages: English & Arabic delivery", "لغات التقديم: الإنجليزية والعربية"),

                PC("Profile","WhyHeading",0,"Title", PageContentType.Text, "Why heading", "Why EIS Advisors", "لماذا EIS Advisors"),
                PC("Profile","WhyList",0,"Text", PageContentType.Text, "Why item 1", "Hands-on practitioners—playbooks, not just slides", "ممارسون ميدانيون — أدلة عملية وليست مجرد عروض تقديمية"),
                PC("Profile","WhyList",1,"Text", PageContentType.Text, "Why item 2", "Outcome-based plans with owners and KPIs", "خطط قائمة على النتائج مع مسؤولين ومؤشرات أداء واضحة"),
                PC("Profile","WhyList",2,"Text", PageContentType.Text, "Why item 3", "Transfer of capability: ToT and on-the-job coaching", "نقل المعرفة: تدريب المدربين والتوجيه أثناء العمل"),

                PC("Profile","Media",0,"Image", PageContentType.Image, "Profile image", "~/media/images/istockphoto-2217960219-612x612.jpg"),
            });

            // ===================== Training =====================
            list.AddRange(new[]
            {
                PC("Training","Hero",0,"Title", PageContentType.Text, "Title", "Programs & Capability Building", "البرامج وبناء القدرات"),
                PC("Training","Hero",0,"Lead", PageContentType.Text, "Lead paragraph",
                    "Role-based learning paths that blend workshops, cases and on-the-job practice—measured by pre/post assessments and real performance metrics.",
                    "مسارات تعلم حسب الدور الوظيفي تجمع بين ورش العمل، ودراسات الحالة، والتطبيق العملي أثناء العمل — تُقاس من خلال تقييمات قبلية وبعدية ومؤشرات أداء فعلية."),

                PC("Training","TracksHeading",0,"Title", PageContentType.Text, "Tracks heading", "Tracks", "المسارات"),
                PC("Training","Tracks",0,"Text", PageContentType.Text, "Track 1", "Operations & Service Excellence", "التميز في العمليات والخدمة"),
                PC("Training","Tracks",1,"Text", PageContentType.Text, "Track 2", "Project / PMO Fundamentals", "أساسيات إدارة المشاريع ومكتب إدارة المشاريع"),
                PC("Training","Tracks",2,"Text", PageContentType.Text, "Track 3", "Data & Power BI for Managers", "البيانات وPower BI للمدراء"),
                PC("Training","Tracks",3,"Text", PageContentType.Text, "Track 4", "Leadership & Communication", "القيادة والتواصل"),
                PC("Training","Tracks",4,"Text", PageContentType.Text, "Track 5", "Finance for Non-Financial Managers", "المالية لغير الماليين"),

                PC("Training","DeliveryHeading",0,"Title", PageContentType.Text, "Delivery heading", "Delivery", "أسلوب التقديم"),
                PC("Training","Delivery",0,"Text", PageContentType.Text, "Delivery item 1", "Workshops (onsite/virtual) & micro-learning", "ورش عمل (حضورية/عن بُعد) وتعلم مصغّر"),
                PC("Training","Delivery",1,"Text", PageContentType.Text, "Delivery item 2", "Coaching and \"clinic\" sessions", "جلسات توجيه و\"عيادات استشارية\""),
                PC("Training","Delivery",2,"Text", PageContentType.Text, "Delivery item 3", "Train-the-Trainer (ToT) & full training kits", "تدريب المدربين وحقائب تدريبية متكاملة"),
                PC("Training","Delivery",3,"Text", PageContentType.Text, "Delivery item 4", "Capstone projects with mentor review", "مشاريع تخرجية بمراجعة من موجّه"),

                PC("Training","MeasurementHeading",0,"Title", PageContentType.Text, "Measurement heading", "Measurement", "القياس"),
                PC("Training","Measurement",0,"Text", PageContentType.Text, "Measurement item 1", "Kirkpatrick levels 1–3, pre/post tests and supervisor feedback", "مستويات كيركباتريك 1-3، واختبارات قبلية وبعدية، وتقييم من المشرفين"),
                PC("Training","Measurement",1,"Text", PageContentType.Text, "Measurement item 2", "On-the-job assignments tied to KPIs", "مهام عملية مرتبطة بمؤشرات الأداء"),
                PC("Training","Measurement",2,"Text", PageContentType.Text, "Measurement item 3", "Certificates of completion & impact report", "شهادات إتمام وتقرير قياس الأثر"),

                PC("Training","Media",0,"Image", PageContentType.Image, "Training image", "~/media/images/istockphoto-536017841-612x612.jpg"),
                PC("Training","Videos",0,"Video", PageContentType.Video, "Training video 1", "~/media/videos/istockphoto-1402594148-640_adpp_is.mp4"),
                PC("Training","Videos",1,"Video", PageContentType.Video, "Training video 2", "~/media/videos/istockphoto-929555652-640_adpp_is.mp4"),
            });

            // ===================== Consulting =====================
            list.AddRange(new[]
            {
                PC("Consulting","Hero",0,"Title", PageContentType.Text, "Title", "Consulting Services", "الخدمات الاستشارية"),

                PC("Consulting","ListA",0,"Text", PageContentType.Text, "List A item 1", "Strategy & Target Operating Model", "الاستراتيجية ونموذج التشغيل المستهدف"),
                PC("Consulting","ListA",1,"Text", PageContentType.Text, "List A item 2", "Organization design, roles & RACI", "تصميم الهيكل التنظيمي والأدوار ومصفوفة RACI"),
                PC("Consulting","ListA",2,"Text", PageContentType.Text, "List A item 3", "PMO setup & portfolio governance", "إنشاء مكتب إدارة المشاريع وحوكمة المحفظة"),
                PC("Consulting","ListA",3,"Text", PageContentType.Text, "List A item 4", "Finance: budgeting, costing & performance", "المالية: الموازنات والتكاليف والأداء"),
                PC("Consulting","ListA",4,"Text", PageContentType.Text, "List A item 5", "Digital & data enablement; AI use-case design", "التمكين الرقمي والبيانات؛ تصميم حالات استخدام الذكاء الاصطناعي"),

                PC("Consulting","ListB",0,"Text", PageContentType.Text, "List B item 1", "Policy, procedures & internal controls", "السياسات والإجراءات والضوابط الداخلية"),
                PC("Consulting","ListB",1,"Text", PageContentType.Text, "List B item 2", "Customer experience & service design", "تجربة العميل وتصميم الخدمة"),
                PC("Consulting","ListB",2,"Text", PageContentType.Text, "List B item 3", "Risk, quality, and compliance frameworks", "أطر المخاطر والجودة والامتثال"),
                PC("Consulting","ListB",3,"Text", PageContentType.Text, "List B item 4", "Change management & communication", "إدارة التغيير والتواصل"),
                PC("Consulting","ListB",4,"Text", PageContentType.Text, "List B item 5", "Capability building (ToT & coaching)", "بناء القدرات (تدريب المدربين والتوجيه)"),

                PC("Consulting","EngageHeading",0,"Title", PageContentType.Text, "Engage heading", "How we engage", "كيف نعمل معكم"),
                PC("Consulting","EngageSteps",0,"Text", PageContentType.Html, "Engage step 1", "<strong>Discover:</strong> interviews, data & process walk-throughs", "<strong>الاكتشاف:</strong> مقابلات، ومراجعة للبيانات والعمليات"),
                PC("Consulting","EngageSteps",1,"Text", PageContentType.Html, "Engage step 2", "<strong>Design:</strong> options, business case & target model", "<strong>التصميم:</strong> خيارات، وجدوى العمل، والنموذج المستهدف"),
                PC("Consulting","EngageSteps",2,"Text", PageContentType.Html, "Engage step 3", "<strong>Deliver:</strong> pilots, dashboards, SOPs & training", "<strong>التنفيذ:</strong> مشاريع تجريبية، ولوحات بيانات، وإجراءات تشغيل قياسية، وتدريب"),
                PC("Consulting","EngageSteps",3,"Text", PageContentType.Html, "Engage step 4", "<strong>Develop:</strong> coaching and governance to sustain results", "<strong>التطوير:</strong> توجيه وحوكمة لضمان استدامة النتائج"),

                PC("Consulting","Media",0,"Image", PageContentType.Image, "Consulting image", "~/media/images/istockphoto-1000060742-612x612.jpg"),
            });

            // ===================== Operations / HR / Finance / IT (shared shape) =====================
            AddDepartmentPage(list, "Operations",
                title: ("Operational Excellence", "التميز التشغيلي"),
                lead: (
                    "We help leadership translate strategy into repeatable, high-quality execution. Our team designs streamlined processes, governance, and KPIs so every function knows what “good” looks like—and how to sustain it.",
                    "نساعد القيادات على ترجمة الاستراتيجية إلى تنفيذ عالي الجودة وقابل للتكرار. يصمم فريقنا عمليات مبسطة، وحوكمة، ومؤشرات أداء بحيث تعرف كل وظيفة كيف يبدو “الأداء الجيد” وكيفية الحفاظ عليه."),
                listA: new[]
                {
                    ("Process improvement (Lean / Six Sigma)", "تحسين العمليات (لين / سيجما الستة)"),
                    ("Business Process Re-engineering (BPR)", "إعادة هندسة العمليات (BPR)"),
                    ("Standard Operating Procedures (SOPs)", "إجراءات التشغيل القياسية (SOPs)"),
                    ("Service design & customer journeys", "تصميم الخدمة ورحلات العملاء"),
                    ("Capacity, SLAs & workforce planning", "تخطيط الطاقة الاستيعابية واتفاقيات مستوى الخدمة والقوى العاملة"),
                },
                listB: new[]
                {
                    ("Performance management & KPI trees", "إدارة الأداء وأشجار مؤشرات الأداء"),
                    ("Automation & analytics (Power BI)", "الأتمتة والتحليلات (Power BI)"),
                    ("Quality, risk & business continuity", "الجودة والمخاطر واستمرارية الأعمال"),
                    ("Supply chain & inventory optimization", "تحسين سلسلة الإمداد والمخزون"),
                    ("Change management & coaching", "إدارة التغيير والتوجيه"),
                },
                deliverables: new[]
                {
                    ("<strong>As-Is / To-Be</strong> process maps (BPMN) and pain-point analysis", "<strong>خرائط العمليات الحالية والمستهدفة</strong> (BPMN) وتحليل نقاط الألم"),
                    ("<strong>30-60-90 day</strong> improvement roadmap with owners and milestones", "<strong>خارطة طريق للتحسين خلال 30-60-90 يومًا</strong> مع مسؤولين ومحطات رئيسية"),
                    ("<strong>KPI tree</strong> & dashboard prototype (Power BI)", "<strong>شجرة مؤشرات الأداء</strong> ونموذج أولي للوحة بيانات (Power BI)"),
                    ("<strong>SOP & playbook</strong> with RACI, templates and checklists", "<strong>إجراءات تشغيل ودليل عمل</strong> مع مصفوفة RACI ونماذج وقوائم تحقق"),
                    ("<strong>Training</strong> for teams and supervisors; on-the-job coaching", "<strong>تدريب</strong> للفرق والمشرفين؛ وتوجيه أثناء العمل"),
                },
                stats: new[] { ("30–45%", "30-45%"), ("20%+", "+20%"), ("99.5%", "99.5%") },
                statCaptions: new[]
                {
                    ("Cycle-time reduction", "تقليل زمن الدورة"),
                    ("Productivity uplift", "تحسين الإنتاجية"),
                    ("SLA adherence", "الالتزام باتفاقيات مستوى الخدمة"),
                },
                video: "~/media/videos/istockphoto-2055981060-640_adpp_is.mp4",
                process: new[]
                {
                    ("Discovery", "الاستكشاف", "Rapid current-state walk-through, voice of customer, time-and-motion sampling and data pull.", "مراجعة سريعة للوضع الحالي، وصوت العميل، وقياس الوقت والحركة، واستخراج البيانات."),
                    ("Design", "التصميم", "Target operating model, SOPs, KPIs, and analytics instrumentation designed with your teams.", "نموذج تشغيل مستهدف، وإجراءات تشغيل قياسية، ومؤشرات أداء، وأدوات تحليل مصممة بالتعاون مع فرقكم."),
                    ("Deliver & Embed", "التنفيذ والترسيخ", "Pilots, coaching, governance cadence and hand-over to internal owners.", "مشاريع تجريبية، وتوجيه، ووتيرة حوكمة، وتسليم للمسؤولين الداخليين."),
                });

            AddDepartmentPage(list, "HR",
                title: ("HR Operational Excellence", "التميز التشغيلي للموارد البشرية"),
                lead: (
                    "We help HR leaders build efficient, compliant, and people-centric operations. Our approach aligns talent, processes, and technology to enhance employee experience while supporting business performance.",
                    "نساعد قادة الموارد البشرية على بناء عمليات فعّالة وممتثلة ومحورها الإنسان. يوائم نهجنا بين المواهب والعمليات والتقنية لتحسين تجربة الموظف مع دعم أداء الأعمال."),
                listA: new[]
                {
                    ("HR strategy & workforce planning", "استراتيجية الموارد البشرية وتخطيط القوى العاملة"),
                    ("Talent acquisition & onboarding", "استقطاب المواهب والتهيئة الوظيفية"),
                    ("Performance management frameworks", "أطر إدارة الأداء"),
                    ("Learning & development programs", "برامج التعلم والتطوير"),
                    ("Compensation & benefits design", "تصميم الأجور والمزايا"),
                },
                listB: new[]
                {
                    ("HR policies & compliance", "سياسات الموارد البشرية والامتثال"),
                    ("Employee relations & engagement", "علاقات الموظفين والمشاركة الوظيفية"),
                    ("HR operations & shared services", "عمليات الموارد البشرية والخدمات المشتركة"),
                    ("HR systems & automation (HRIS)", "أنظمة الموارد البشرية والأتمتة (HRIS)"),
                    ("People analytics & HR KPIs", "تحليلات الأفراد ومؤشرات أداء الموارد البشرية"),
                },
                deliverables: new[]
                {
                    ("<strong>As-Is / To-Be</strong> HR process maps and role clarity", "<strong>خرائط عمليات الموارد البشرية الحالية والمستهدفة</strong> وتوضيح الأدوار"),
                    ("<strong>HR transformation</strong> roadmap with priorities and owners", "<strong>خارطة طريق لتحول الموارد البشرية</strong> مع أولويات ومسؤولين"),
                    ("<strong>HR KPI framework</strong> & people analytics dashboards", "<strong>إطار مؤشرات أداء الموارد البشرية</strong> ولوحات تحليلات الأفراد"),
                    ("<strong>Policies, SOPs & playbooks</strong> for HR operations", "<strong>سياسات وإجراءات وأدلة عمل</strong> لعمليات الموارد البشرية"),
                    ("<strong>Training</strong> for HR teams and people managers", "<strong>تدريب</strong> لفرق الموارد البشرية ومدراء الأفراد"),
                },
                stats: new[] { ("30%", "30%"), ("25%+", "+25%"), ("99%", "99%") },
                statCaptions: new[]
                {
                    ("Faster hiring cycle", "تسريع دورة التوظيف"),
                    ("Employee engagement uplift", "رفع مستوى مشاركة الموظفين"),
                    ("Policy compliance", "الامتثال للسياسات"),
                },
                video: "~/media/videos/istockphoto-2055981060-640_adpp_is.mp4",
                process: new[]
                {
                    ("Assess", "التقييم", "Review HR processes, policies, workforce data, and employee experience.", "مراجعة عمليات وسياسات الموارد البشرية، وبيانات القوى العاملة، وتجربة الموظف."),
                    ("Design", "التصميم", "Define target HR operating model, governance, KPIs, and digital tools.", "تحديد نموذج التشغيل المستهدف للموارد البشرية، والحوكمة، ومؤشرات الأداء، والأدوات الرقمية."),
                    ("Implement & Enable", "التنفيذ والتمكين", "Deploy improvements, automate HR services, and upskill HR teams and managers.", "تطبيق التحسينات، وأتمتة خدمات الموارد البشرية، ورفع كفاءة فرق ومدراء الموارد البشرية."),
                });

            AddDepartmentPage(list, "Finance",
                title: ("Finance Operational Excellence", "التميز التشغيلي للشؤون المالية"),
                lead: (
                    "We help finance leaders drive accuracy, control, and insight across financial operations. Our approach strengthens governance, optimizes processes, and enables faster, data-driven decision-making.",
                    "نساعد قادة الشؤون المالية على تحقيق الدقة والضبط والرؤية المعمقة عبر العمليات المالية. يعزز نهجنا الحوكمة، ويحسّن العمليات، ويمكّن من اتخاذ قرارات أسرع تعتمد على البيانات."),
                listA: new[]
                {
                    ("Financial planning & analysis (FP&A)", "التخطيط والتحليل المالي (FP&A)"),
                    ("Budgeting, forecasting & cost control", "الموازنات والتنبؤ وضبط التكاليف"),
                    ("Record-to-report (R2R)", "من التسجيل إلى التقرير (R2R)"),
                    ("Order-to-cash (O2C)", "من الطلب إلى التحصيل (O2C)"),
                    ("Procure-to-pay (P2P)", "من الشراء إلى السداد (P2P)"),
                },
                listB: new[]
                {
                    ("Financial governance & internal controls", "الحوكمة المالية والضوابط الداخلية"),
                    ("Accounting policies & compliance", "السياسات المحاسبية والامتثال"),
                    ("Cash flow & working capital management", "إدارة التدفقات النقدية ورأس المال العامل"),
                    ("Financial systems & automation", "الأنظمة المالية والأتمتة"),
                    ("Finance KPIs & reporting", "مؤشرات الأداء المالي والتقارير"),
                },
                deliverables: new[]
                {
                    ("<strong>As-Is / To-Be</strong> finance process maps & control gaps", "<strong>خرائط العمليات المالية الحالية والمستهدفة</strong> وفجوات الضبط"),
                    ("<strong>Finance transformation</strong> roadmap with owners and milestones", "<strong>خارطة طريق لتحول الشؤون المالية</strong> مع مسؤولين ومحطات رئيسية"),
                    ("<strong>KPI framework</strong> & financial dashboards", "<strong>إطار مؤشرات الأداء</strong> ولوحات البيانات المالية"),
                    ("<strong>SOPs & policies</strong> for accounting and finance operations", "<strong>إجراءات تشغيل وسياسات</strong> للعمليات المحاسبية والمالية"),
                    ("<strong>Training</strong> on financial processes, controls, and tools", "<strong>تدريب</strong> على العمليات المالية والضوابط والأدوات"),
                },
                stats: new[] { ("35%", "35%"), ("20%+", "+20%"), ("99.8%", "99.8%") },
                statCaptions: new[]
                {
                    ("Faster month-end close", "تسريع إقفال نهاية الشهر"),
                    ("Cost optimization", "تحسين التكاليف"),
                    ("Reporting accuracy", "دقة التقارير"),
                },
                video: "~/media/videos/istockphoto-2055981060-640_adpp_is.mp4",
                process: new[]
                {
                    ("Assess", "التقييم", "Evaluate financial processes, controls, data quality, and compliance posture.", "تقييم العمليات المالية والضوابط وجودة البيانات ومستوى الامتثال."),
                    ("Design", "التصميم", "Define target finance operating model, policies, KPIs, and reporting structure.", "تحديد نموذج التشغيل المالي المستهدف والسياسات ومؤشرات الأداء وهيكل التقارير."),
                    ("Implement & Sustain", "التنفيذ والاستدامة", "Embed controls, automate reporting, and enable continuous financial improvement.", "ترسيخ الضوابط، وأتمتة التقارير، وتمكين التحسين المالي المستمر."),
                });

            AddDepartmentPage(list, "IT",
                title: ("IT Operational Excellence", "التميز التشغيلي لتقنية المعلومات"),
                lead: (
                    "We enable IT leaders to transform strategy into reliable, secure, and scalable technology operations. Our approach ensures systems, services, and teams deliver consistent value aligned with business goals.",
                    "نمكّن قادة تقنية المعلومات من تحويل الاستراتيجية إلى عمليات تقنية موثوقة وآمنة وقابلة للتوسع. يضمن نهجنا أن تقدم الأنظمة والخدمات والفرق قيمة ثابتة تتماشى مع أهداف الأعمال."),
                listA: new[]
                {
                    ("IT service management (ITIL)", "إدارة خدمات تقنية المعلومات (ITIL)"),
                    ("Incident, problem & change management", "إدارة الحوادث والمشكلات والتغييرات"),
                    ("Infrastructure & cloud optimization", "تحسين البنية التحتية والحوسبة السحابية"),
                    ("Application lifecycle management", "إدارة دورة حياة التطبيقات"),
                    ("Capacity & availability planning", "تخطيط السعة والتوافر"),
                },
                listB: new[]
                {
                    ("IT governance & compliance", "حوكمة تقنية المعلومات والامتثال"),
                    ("Monitoring, logging & observability", "المراقبة والتسجيل والرصد"),
                    ("Cybersecurity & risk management", "الأمن السيبراني وإدارة المخاطر"),
                    ("Automation & DevOps practices", "الأتمتة وممارسات DevOps"),
                    ("IT performance KPIs & reporting", "مؤشرات أداء تقنية المعلومات والتقارير"),
                },
                deliverables: new[]
                {
                    ("<strong>As-Is / To-Be</strong> IT architecture & process maps", "<strong>خرائط البنية والعمليات التقنية الحالية والمستهدفة</strong>"),
                    ("<strong>Service improvement</strong> roadmap with priorities and timelines", "<strong>خارطة طريق لتحسين الخدمات</strong> مع أولويات وجداول زمنية"),
                    ("<strong>IT KPI dashboards</strong> (availability, MTTR, SLA, cost)", "<strong>لوحات مؤشرات أداء تقنية المعلومات</strong> (التوافر، متوسط زمن الإصلاح، اتفاقيات مستوى الخدمة، التكلفة)"),
                    ("<strong>Runbooks & SOPs</strong> for operations and support teams", "<strong>أدلة تشغيل وإجراءات قياسية</strong> لفرق العمليات والدعم"),
                    ("<strong>Knowledge transfer</strong> & technical training", "<strong>نقل المعرفة</strong> والتدريب التقني"),
                },
                stats: new[] { ("40%", "40%"), ("25%+", "+25%"), ("99.9%", "99.9%") },
                statCaptions: new[]
                {
                    ("Incident reduction", "تقليل الحوادث"),
                    ("Operational efficiency", "الكفاءة التشغيلية"),
                    ("System availability", "توافر الأنظمة"),
                },
                video: "~/media/videos/istockphoto-2055981060-640_adpp_is.mp4",
                process: new[]
                {
                    ("Assess", "التقييم", "Review current IT systems, services, risks, and performance metrics.", "مراجعة الأنظمة والخدمات التقنية الحالية والمخاطر ومؤشرات الأداء."),
                    ("Design", "التصميم", "Define target architecture, processes, security controls, and KPIs.", "تحديد البنية المستهدفة والعمليات وضوابط الأمان ومؤشرات الأداء."),
                    ("Implement & Optimize", "التنفيذ والتحسين", "Deploy improvements, automate operations, and embed continuous improvement.", "تطبيق التحسينات، وأتمتة العمليات، وترسيخ التحسين المستمر."),
                });

            return list;
        }

        private static void AddDepartmentPage(
            List<PageContent> list, string pageKey,
            (string en, string ar) title, (string en, string ar) lead,
            (string en, string ar)[] listA, (string en, string ar)[] listB,
            (string en, string ar)[] deliverables, (string en, string ar)[] stats, (string en, string ar)[] statCaptions,
            string video, (string enTitle, string arTitle, string enText, string arText)[] process)
        {
            list.Add(PC(pageKey, "Hero", 0, "Title", PageContentType.Text, "Title", title.en, title.ar));
            list.Add(PC(pageKey, "Hero", 0, "Lead", PageContentType.Text, "Lead paragraph", lead.en, lead.ar));

            for (int i = 0; i < listA.Length; i++)
                list.Add(PC(pageKey, "ListA", i, "Text", PageContentType.Text, $"List A item {i + 1}", listA[i].en, listA[i].ar));

            for (int i = 0; i < listB.Length; i++)
                list.Add(PC(pageKey, "ListB", i, "Text", PageContentType.Text, $"List B item {i + 1}", listB[i].en, listB[i].ar));

            list.Add(PC(pageKey, "DeliverablesHeading", 0, "Title", PageContentType.Text, "Deliverables heading", "Typical deliverables", "المخرجات النموذجية"));
            for (int i = 0; i < deliverables.Length; i++)
                list.Add(PC(pageKey, "Deliverables", i, "Text", PageContentType.Html, $"Deliverable {i + 1}", deliverables[i].en, deliverables[i].ar));

            for (int i = 0; i < stats.Length; i++)
            {
                list.Add(PC(pageKey, "Stats", i, "Number", PageContentType.Text, $"Stat {i + 1} number", stats[i].en, stats[i].ar));
                list.Add(PC(pageKey, "Stats", i, "Caption", PageContentType.Text, $"Stat {i + 1} caption", statCaptions[i].en, statCaptions[i].ar));
            }

            list.Add(PC(pageKey, "Media", 0, "Video", PageContentType.Video, "Section video", video));

            for (int i = 0; i < process.Length; i++)
            {
                list.Add(PC(pageKey, "Process", i, "Title", PageContentType.Text, $"Process step {i + 1} title", process[i].enTitle, process[i].arTitle));
                list.Add(PC(pageKey, "Process", i, "Text", PageContentType.Text, $"Process step {i + 1} text", process[i].enText, process[i].arText));
            }
        }
    }
}
