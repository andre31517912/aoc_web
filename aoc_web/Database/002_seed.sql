-- ============================================================
--  AOC IT Website — Seed Data
--  File: 002_seed.sql
--  Run after 001_schema.sql
-- ============================================================

USE aocit;

-- Services
INSERT INTO Services (Slug, Title, Excerpt, Body, Category, SortOrder) VALUES
('custom-software-development',
 'Custom Software Development',
 'Tailor-made business applications built specifically for your workflow.',
 'We design and develop custom software solutions including Business Intelligence dashboards, ERP integrations, and full workflow automation platforms.',
 'Custom Software', 1),

('customize-business-intelligence',
 'Customize Business Intelligence',
 'Data-driven dashboards and reporting built around your KPIs.',
 'AOC builds custom BI solutions that surface the metrics that matter to your business, integrated with your existing data sources.',
 'Custom Software', 2),

('e-commerce-marketplace-automation',
 'E-Commerce Marketplace Automation',
 'Automate listings, orders, and fulfillment across multiple marketplaces.',
 'We integrate and automate your operations across Amazon, eBay, Shopify, and other platforms to eliminate manual data entry.',
 'Integration Services', 3),

('third-party-marketplace-integration',
 'Third-Party Marketplace Integration',
 'Connect your internal systems to any external platform.',
 'Custom API integrations that keep your ERP, accounting software, and storefronts in sync in real time.',
 'Integration Services', 4),

('quickbooks-consulting',
 'QuickBooks Consulting',
 'Expert QuickBooks setup, migration, and optimization for your business.',
 'Whether you are new to QuickBooks or upgrading, our certified consultants will configure a plan that matches your exact business needs.',
 'QuickBooks', 5),

('quickbooks-custom-reporting',
 'QuickBooks Custom Reporting',
 'Go beyond standard reports with fully custom QuickBooks reporting.',
 'We build custom report templates and export pipelines that give you exactly the data views your business requires.',
 'QuickBooks', 6),

('voip',
 'VoIP',
 'Business-grade VoIP systems installed and supported by our team.',
 'We deploy and manage Grandstream and other leading VoIP platforms with dedicated onboarding specialists.',
 'IT Services', 7),

('website-design',
 'Website Design',
 'Professional website design and development for your business.',
 'We design, build, and host professional websites using modern frameworks. All assets are properly licensed.',
 'IT Services', 8),

('managed-it-services',
 'Managed IT Services',
 'Proactive monitoring and support so your technology never slows you down.',
 'Our managed IT plans include 24/7 monitoring, helpdesk access, patch management, and on-site support across Greater Los Angeles.',
 'IT Services', 9),

('infrastructure-consulting',
 'Infrastructure Consulting',
 'Network architecture, hardware procurement, and IT infrastructure planning.',
 'From initial audit to full deployment, we design resilient and secure infrastructure tailored to your business size and budget.',
 'IT Services', 10),

('amazon-web-services',
 'Amazon Web Services',
 'AWS architecture, migration, and cost optimization.',
 'Our AWS-certified team designs and manages cloud deployments for businesses at every stage, from lift-and-shift migrations to greenfield builds.',
 'Cloud Services', 11),

('remote-work',
 'Remote Work',
 'Secure remote work solutions for distributed teams.',
 'We set up and secure remote access, virtual desktops, and collaboration tools so your team can work from anywhere safely.',
 'Cloud Services', 12),

('data-backup',
 'Data Backup',
 'Automated, offsite backup solutions with fast recovery.',
 'We deploy and monitor enterprise backup solutions that protect your critical data with tested recovery procedures.',
 'Cloud Services', 13),

('google-workspace-microsoft-exchange',
 'Google Workspace & Microsoft Exchange',
 'Professional business email and productivity suites.',
 'Build customer trust with a professional email address on your own domain. We set up, migrate, and manage Google Workspace and Microsoft 365/Exchange.',
 'Cloud Services', 14);

-- Solutions
INSERT INTO Solutions (Slug, Title, Badge, Excerpt, Body, Features, SortOrder) VALUES
('order-process-lite',
 'Order Process Lite',
 'Sales & Inventory',
 'Intuitive order entry, billing, inventory, picking, packing, and purchasing.',
 'OPL is a standalone sales and inventory platform that can also run as an add-on to QuickBooks Desktop. It covers the full order lifecycle from entry to fulfillment.',
 JSON_ARRAY('Sales order entry','Billing & invoicing','Inventory management','Picking & packing','Purchase order & receiving','QuickBooks integration'),
 1),

('daily-365',
 'Daily 365',
 'Daily Operations',
 'A daily operations management platform for businesses that run year-round.',
 'Daily 365 keeps your team aligned with daily task management, scheduling, and reporting tools designed for operations that never stop.',
 JSON_ARRAY('Daily task scheduling','Team assignment tracking','Operations reporting','Calendar integration','Mobile-friendly interface'),
 2),

('inventory-barcode-solution',
 'Inventory Barcode Solution',
 'Warehouse',
 'Barcode-driven inventory management with QuickBooks sync.',
 'Our barcode solution covers the full warehouse workflow: receiving, putaway, picking, and shipping status tracking, all synced to QuickBooks Desktop.',
 JSON_ARRAY('Barcode scanning','Inventory management','Picking & shipping tracking','Receiving operations','QuickBooks Desktop sync'),
 3);

-- Testimonials
INSERT INTO Testimonials (ClientName, Company, Industry, Quote, Rating, IsApproved, IsFeatured) VALUES
('Goodland Global Farm Inc.', 'Goodland Global Farm Inc.', 'Agriculture & Distribution',
 'We are glad that AOC has been helping our company for many years. Their team is responsive, knowledgeable, and always delivers on their commitments.',
 5, 1, 1),
('United Agencies Inc.', 'United Agencies Inc.', 'Insurance & Financial Services',
 'If your company is looking to expand or upgrade computer networks or solutions, you can seek help from this team. Highly professional and reliable.',
 5, 1, 1),
('Accolade Pharma USA', 'Accolade Pharma USA', 'Pharmaceutical',
 'I have been working with AOC specifically Jerry and Ricky for years now and they have been nothing but the best help. Truly above and beyond service.',
 5, 1, 1);

-- Tech Partners (logos must be sourced from each vendor official brand kit)
INSERT INTO TechPartners (Name, WebsiteUrl, LogoSvgPath, SortOrder) VALUES
('Amazon Web Services',     'https://aws.amazon.com',               '/images/licensed/aws.svg',           1),
('QuickBooks',              'https://quickbooks.intuit.com',         '/images/licensed/quickbooks.svg',    2),
('Google Workspace',        'https://workspace.google.com',          '/images/licensed/google-workspace.svg', 3),
('Microsoft 365',           'https://www.microsoft.com/microsoft-365', '/images/licensed/microsoft365.svg', 4),
('Cisco',                   'https://www.cisco.com',                 '/images/licensed/cisco.svg',         5),
('Fortinet',                'https://www.fortinet.com',              '/images/licensed/fortinet.svg',      6),
('VMware',                  'https://www.vmware.com',                '/images/licensed/vmware.svg',        7),
('SonicWall',               'https://www.sonicwall.com',             '/images/licensed/sonicwall.svg',     8),
('WordPress',               'https://wordpress.org',                 '/images/licensed/wordpress.svg',     9),
('MySQL',                   'https://www.mysql.com',                 '/images/licensed/mysql.svg',        10);

-- Content blocks (editable hero / mission copy)
INSERT INTO ContentBlocks (PageKey, BlockKey, Content) VALUES
('home.hero',    'eyebrow',     'Since 1987 · Greater Los Angeles'),
('home.hero',    'heading',     'I.T. Solutions Built for Your Business'),
('home.hero',    'subheading',  'Custom software, QuickBooks consulting, managed IT, cloud services, and more — delivered by a team with 35+ years of experience.'),
('home.mission', 'heading',     'Our Mission'),
('home.mission', 'body',        'For over 35 years, Alpha and Omega Computer has been developing software and providing I.T. solutions for small, medium, and enterprise-level businesses. Our mission is to deliver the latest technology, consulting, software, and services as a highly cost-effective solution in order to maximize your productivity and profitability.'),
('about.hero',   'heading',     'About Alpha & Omega Computer'),
('about.hero',   'subheading',  'A team built on experience, education, and technological expertise — serving the Greater Los Angeles area since 1987.');
