namespace aoc_web.Models
{
    // In-memory data until Devart/MySQL is wired up.
    // Replace calls to SampleData.X with DbContext queries later.
    public static class SampleData
    {
        public static List<Service> Services = new()
        {
            new() { Id=1, Slug="custom-software-development", Title="Custom Software Development", Excerpt="Tailor-made business applications built specifically for your workflow.", Body="<p>We design and develop custom software solutions including Business Intelligence dashboards, ERP integrations, and full workflow automation platforms.</p>", Category="Custom Software", SortOrder=1, IsActive=true },
            new() { Id=2, Slug="quickbooks-consulting", Title="QuickBooks Consulting", Excerpt="Expert QuickBooks setup, migration, and optimization for your business.", Body="<p>Whether you are new to QuickBooks or upgrading, our certified consultants will configure a plan that matches your exact business needs.</p>", Category="QuickBooks", SortOrder=5, IsActive=true },
            new() { Id=3, Slug="managed-it-services", Title="Managed IT Services", Excerpt="Proactive monitoring and support so your technology never slows you down.", Body="<p>Our managed IT plans include 24/7 monitoring, helpdesk access, patch management, and on-site support across Greater Los Angeles.</p>", Category="IT Services", SortOrder=3, IsActive=true },
            new() { Id=4, Slug="amazon-web-services", Title="Amazon Web Services", Excerpt="AWS architecture, migration, and cost optimization.", Body="<p>Our AWS-certified team designs and manages cloud deployments for businesses at every stage.</p>", Category="Cloud Services", SortOrder=4, IsActive=true },
            new() { Id=5, Slug="e-commerce-marketplace-automation", Title="E-Commerce Automation", Excerpt="Automate listings, orders, and fulfillment across multiple marketplaces.", Body="<p>We integrate and automate your operations across Amazon, eBay, Shopify, and other platforms.</p>", Category="Integration Services", SortOrder=2, IsActive=false },
            new() { Id=6, Slug="voip", Title="VoIP", Excerpt="Business-grade VoIP systems installed and supported by our team.", Body="<p>We deploy and manage Grandstream and other leading VoIP platforms with dedicated onboarding specialists.</p>", Category="IT Services", SortOrder=6, IsActive=false },
            new() { Id=7, Slug="website-design", Title="Website Design", Excerpt="Professional website design and development for your business.", Body="<p>We design, build, and host professional websites. All assets are properly licensed.</p>", Category="IT Services", SortOrder=7, IsActive=false },
            new() { Id=8, Slug="data-backup", Title="Data Backup", Excerpt="Automated, offsite backup solutions with fast recovery.", Body="<p>We deploy and monitor enterprise backup solutions that protect your critical data.</p>", Category="Cloud Services", SortOrder=8, IsActive=false },
        };

        public static List<Solution> Solutions = new()
        {
            new() { Id=1, Slug="order-process-lite", Title="Order Process Lite", Badge="Sales & Inventory", Excerpt="Intuitive order entry, billing, inventory, picking, packing, and purchasing.", Body="<p>OPL is a standalone sales and inventory platform that can also run as an add-on to QuickBooks Desktop.</p>", FeaturesJson="[\"Sales order entry\",\"Billing & invoicing\",\"Inventory management\",\"Picking & packing\",\"Purchase order & receiving\",\"QuickBooks integration\"]", SortOrder=1, IsActive=true },
            //new() { Id=2, Slug="daily-365", Title="Daily 365", Badge="Daily Operations", Excerpt="A daily operations management platform for businesses that run year-round.", Body="<p>Daily 365 keeps your team aligned with daily task management, scheduling, and reporting tools.</p>", FeaturesJson="[\"Daily task scheduling\",\"Team assignment tracking\",\"Operations reporting\",\"Calendar integration\"]", SortOrder=2, IsActive=true },
            new() { Id=3, Slug="inventory-barcode-solution", Title="Inventory Barcode Solution", Badge="Warehouse", Excerpt="Barcode-driven inventory management with QuickBooks sync.", Body="<p>Our barcode solution covers the full warehouse workflow: receiving, putaway, picking, and shipping status tracking.</p>", FeaturesJson="[\"Barcode scanning\",\"Inventory management\",\"Picking & shipping tracking\",\"Receiving operations\",\"QuickBooks Desktop sync\"]", SortOrder=3, IsActive=true },
        };

        public static List<Testimonial> Testimonials = new()
        {
            new() { Id=1, ClientName="Goodland Global Farm Inc.", Company="Goodland Global Farm Inc.", Industry="Agriculture & Distribution", Quote="We are glad that AOC has been helping our company for many years. Their team is responsive, knowledgeable, and always delivers.", Rating=5, IsApproved=true, IsFeatured=true },
            new() { Id=2, ClientName="United Agencies Inc.", Company="United Agencies Inc.", Industry="Insurance & Financial Services", Quote="If your company is looking to expand or upgrade computer networks or solutions, this is the team to call. Highly professional and reliable.", Rating=5, IsApproved=true, IsFeatured=true },
            new() { Id=3, ClientName="Accolade Pharma USA", Company="Accolade Pharma USA", Industry="Pharmaceutical", Quote="I have been working with AOC specifically Jerry and Ricky for years now and they have been nothing but the best help.", Rating=5, IsApproved=true, IsFeatured=true },
        };

        public static List<TechPartner> TechPartners = new()
        {
            new() { Id=1, Name="Amazon Web Services", WebsiteUrl="https://aws.amazon.com", SortOrder=1, IsActive=true },            
            new() { Id=2, Name="Google Workspace",    WebsiteUrl="https://workspace.google.com", SortOrder=2, IsActive=true },
            new() { Id=3, Name="Microsoft 365",       WebsiteUrl="https://www.microsoft.com/microsoft-365", SortOrder=3, IsActive=true },
            new() { Id=4, Name="QuickBooks",          WebsiteUrl="https://quickbooks.intuit.com", SortOrder=4, IsActive=true },
            new() { Id=5, Name="Cisco",               WebsiteUrl="https://www.cisco.com", SortOrder=5, IsActive=true },
            new() { Id=6, Name="Fortinet",            WebsiteUrl="https://www.fortinet.com", SortOrder=6, IsActive=true },
            new() { Id=7, Name="VMware",              WebsiteUrl="https://www.vmware.com", SortOrder=7, IsActive=true },
            new() { Id=8, Name="SonicWall",           WebsiteUrl="https://www.sonicwall.com", SortOrder=8, IsActive=true },
        };

        public static List<NewsArticle> NewsArticles = new()
        {
            new() { Id=1, Slug="aoc-expands-cloud-services", Title="AOC Expands Cloud Services Offering", Summary="Alpha & Omega Computer announces expanded AWS and cloud migration services for small and medium businesses.", Body="<p>We are excited to announce the expansion of our cloud services portfolio, including new AWS migration packages tailored for SMBs in the Greater Los Angeles area.</p>", Author="AOC Team", PublishedAt=new DateTime(2025,6,1), IsPublished=true },
            new() { Id=2, Slug="quickbooks-upgrade-guide-2025", Title="QuickBooks Upgrade Guide 2025", Summary="A step-by-step guide to upgrading your QuickBooks Desktop installation for 2025.", Body="<p>Every year Intuit releases updates to QuickBooks Desktop. This guide walks you through the upgrade process and what to watch out for.</p>", Author="AOC Team", PublishedAt=new DateTime(2025,3,15), IsPublished=true },
        };
    }
}
