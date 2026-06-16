
CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

-- Custom Tables

CREATE TABLE [Stocks] (
    [Id] int NOT NULL IDENTITY,
    [Symbol] nvarchar(max) NOT NULL,
    [CompanyName] nvarchar(max) NOT NULL,
    [Purchase] decimal(18,2) NOT NULL,
    [LastDiv] decimal(18,2) NOT NULL,
    [Industry] nvarchar(max) NOT NULL,
    [MarketCap] bigint NOT NULL,
    CONSTRAINT [PK_Stocks] PRIMARY KEY ([Id])
);

CREATE TABLE [Comments] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [StockId] int NULL,
    [AppUserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Comments_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [Stocks] ([Id]),
    CONSTRAINT [FK_Comments_AspNetUsers_AppUserId] FOREIGN KEY ([AppUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Portfolios] (
    [AppUserId] nvarchar(450) NOT NULL,
    [StockId] int NOT NULL,
    CONSTRAINT [PK_Portfolios] PRIMARY KEY ([AppUserId], [StockId]),
    CONSTRAINT [FK_Portfolios_AspNetUsers_AppUserId] FOREIGN KEY ([AppUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Portfolios_Stocks_StockId] FOREIGN KEY ([StockId]) REFERENCES [Stocks] ([Id]) ON DELETE CASCADE
);