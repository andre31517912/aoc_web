-- ============================================================
--  AOC IT Website — MySQL 8 Schema
--  File: 001_schema.sql
--  Run this first before seeding.
-- ============================================================

CREATE DATABASE IF NOT EXISTS aocit
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE aocit;

-- ------------------------------------------------------------
-- Services (managed IT, QuickBooks, cloud, etc.)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Services (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    Slug        VARCHAR(100)    NOT NULL UNIQUE,
    Title       VARCHAR(200)    NOT NULL,
    Excerpt     VARCHAR(500)    NOT NULL,
    Body        TEXT            NOT NULL,
    Category    VARCHAR(100)    NOT NULL COMMENT 'e.g. IT Services, Cloud, QuickBooks',
    IconSvg     TEXT            NULL     COMMENT 'Inline SVG string — no external image needed',
    SortOrder   SMALLINT        NOT NULL DEFAULT 0,
    IsActive    TINYINT(1)      NOT NULL DEFAULT 1,
    CreatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Solutions  (Order Process Lite, Daily 365, Barcode)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Solutions (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    Slug        VARCHAR(100)    NOT NULL UNIQUE,
    Title       VARCHAR(200)    NOT NULL,
    Badge       VARCHAR(80)     NOT NULL COMMENT 'Short label e.g. "Sales & Inventory"',
    Excerpt     VARCHAR(500)    NOT NULL,
    Body        TEXT            NOT NULL,
    Features    JSON            NULL     COMMENT 'Array of feature bullet strings',
    SortOrder   SMALLINT        NOT NULL DEFAULT 0,
    IsActive    TINYINT(1)      NOT NULL DEFAULT 1,
    CreatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Team members
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TeamMembers (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    FullName    VARCHAR(150)    NOT NULL,
    Title       VARCHAR(150)    NOT NULL,
    Bio         TEXT            NULL,
    -- Initials used for CSS avatar; no uploaded photo = no copyright risk
    Initials    CHAR(3)         NOT NULL,
    AvatarColor VARCHAR(20)     NOT NULL DEFAULT '#1D4ED8' COMMENT 'Hex for CSS avatar background',
    IsActive    TINYINT(1)      NOT NULL DEFAULT 1,
    SortOrder   SMALLINT        NOT NULL DEFAULT 0,
    CreatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Testimonials / Reviews
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Testimonials (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    ClientName  VARCHAR(200)    NOT NULL COMMENT 'Person name, or company name if anonymous',
    Company     VARCHAR(200)    NULL,
    Industry    VARCHAR(100)    NULL,
    Quote       TEXT            NOT NULL,
    Rating      TINYINT         NOT NULL DEFAULT 5 COMMENT '1-5 stars',
    IsApproved  TINYINT(1)      NOT NULL DEFAULT 0,
    IsFeatured  TINYINT(1)      NOT NULL DEFAULT 0,
    CreatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- News / Press Releases
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS NewsArticles (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    Slug        VARCHAR(150)    NOT NULL UNIQUE,
    Title       VARCHAR(300)    NOT NULL,
    Summary     VARCHAR(600)    NOT NULL,
    Body        LONGTEXT        NOT NULL,
    Category    VARCHAR(50)     NULL,
    Author      VARCHAR(150)    NULL,
    PublishedAt DATETIME        NULL,
    IsPublished TINYINT(1)      NOT NULL DEFAULT 0,
    CreatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Technology partners / logo strip
-- NOTE: LogoSvgPath points to a file obtained from each
--       vendor's official brand-kit page (legally safe).
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TechPartners (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(100)    NOT NULL,
    WebsiteUrl  VARCHAR(300)    NULL,
    -- Store the path to the vendor-sourced SVG in wwwroot/images/licensed/
    LogoSvgPath VARCHAR(300)    NULL,
    SortOrder   SMALLINT        NOT NULL DEFAULT 0,
    IsActive    TINYINT(1)      NOT NULL DEFAULT 1,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Contact form submissions
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ContactSubmissions (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    FullName    VARCHAR(200)    NOT NULL,
    Email       VARCHAR(254)    NOT NULL,
    Phone       VARCHAR(30)     NULL,
    Company     VARCHAR(200)    NULL,
    Subject     VARCHAR(300)    NULL,
    Message     TEXT            NOT NULL,
    IsRead      TINYINT(1)      NOT NULL DEFAULT 0,
    IsArchived  TINYINT(1)      NOT NULL DEFAULT 0,
    IpAddress   VARCHAR(45)     NULL,
    SubmittedAt DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id),
    INDEX idx_submitted (SubmittedAt),
    INDEX idx_read (IsRead)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Site content blocks (editable page sections)
-- Allows non-dev editing of hero text, mission text, etc.
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS ContentBlocks (
    Id          INT UNSIGNED    NOT NULL AUTO_INCREMENT,
    PageKey     VARCHAR(100)    NOT NULL COMMENT 'e.g. home.hero, about.mission',
    BlockKey    VARCHAR(100)    NOT NULL COMMENT 'e.g. heading, subheading, body',
    Content     TEXT            NOT NULL,
    UpdatedAt   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (Id),
    UNIQUE KEY uq_page_block (PageKey, BlockKey)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- EF Core migration history (Devart convention)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    MigrationId     NVARCHAR(150)   NOT NULL,
    ProductVersion  NVARCHAR(32)    NOT NULL,
    PRIMARY KEY (MigrationId)
) ENGINE=InnoDB;
