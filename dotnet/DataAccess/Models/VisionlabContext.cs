using Microsoft.EntityFrameworkCore;

namespace DataAccess.Models;

public partial class VisionlabContext : DbContext
{
    public VisionlabContext()
    {
    }

    public VisionlabContext(DbContextOptions<VisionlabContext> options)
        : base(options)
    {
    }

    public override int SaveChanges()
    {
        BumpVersions();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        BumpVersions();
        return base.SaveChangesAsync(cancellationToken);
    }

    // Every modified versioned entity moves forward, whatever repository path wrote it.
    private void BumpVersions()
    {
        foreach (var entry in ChangeTracker.Entries<IVersioned>())
        {
            if (entry.State == EntityState.Modified) entry.Entity.Version++;
        }
    }

    public virtual DbSet<Account> Accounts { get; set; }
    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }
    public virtual DbSet<Alumnus> Alumni { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<CommentReaction> CommentReactions { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<News> News { get; set; }

    public virtual DbSet<NewsCategory> NewsCategories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Publication> Publications { get; set; }

    public virtual DbSet<PublicationAuthorRelation> PublicationAuthorRelations { get; set; }

    public virtual DbSet<PublicationKeyword> PublicationKeywords { get; set; }

    public virtual DbSet<PublicationType> PublicationTypes { get; set; }

    public virtual DbSet<Reaction> Reactions { get; set; }

    public virtual DbSet<Reply> Replies { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Chỉ fallback khi chưa được cấu hình qua DI (AddDbContext trong Program.cs).
        // Không hardcode thông tin kết nối trong source code.
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "server=localhost;port=3306;database=visionlab;user=root;password=;";

        optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Account");

            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .HasColumnName("email");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(512);
            entity.Property(e => e.Salt).HasMaxLength(512);
            entity.Property(e => e.Role).HasMaxLength(20).HasDefaultValue("Editor");
            entity.Property(e => e.TokenVersion).HasDefaultValue(0);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.ToTable("RefreshToken");
            entity.HasIndex(e => e.TokenHash).IsUnique();
            entity.Property(e => e.TokenHash).HasMaxLength(64);
            entity.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Alumnus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CurrentAffiliation).HasMaxLength(100);
            entity.Property(e => e.Education).HasColumnType("text");
            entity.Property(e => e.GraduationType).HasMaxLength(50);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Alumnus)
                .HasForeignKey<Alumnus>(d => d.Id)
                .HasConstraintName("Alumni_ibfk_1");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AuthorName).HasColumnType("text");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.OwnerId).HasColumnType("text");

            entity.HasOne(d => d.News).WithMany(p => p.Comments)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Comments_ibfk_1");
        });

        modelBuilder.Entity<CommentReaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.ReactionType).HasColumnType("text");
            entity.Property(e => e.OwnerId).HasColumnType("text");

            entity.HasOne(d => d.Comment).WithMany(p => p.CommentReactions)
                .HasForeignKey(d => d.CommentId)
                .HasConstraintName("CommentReactions_ibfk_1");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Faculty");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Address).HasColumnType("text");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Fax).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.ScholarProfileUrl).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.University).HasMaxLength(100);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Faculty)
                .HasForeignKey<Faculty>(d => d.Id)
                .HasConstraintName("Faculty_ibfk_1");
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Member");
            entity.Property(e => e.Version).IsConcurrencyToken().HasDefaultValue(0);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.MemberType).HasColumnType("enum('Student','Faculty','Alumni','Other')");
            entity.Property(e => e.ProfileImageUrl).HasMaxLength(255);
            entity.Property(e => e.ResearchInterests).HasColumnType("text");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AuthorName).HasMaxLength(100);
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Uncategorized'");
            entity.Property(e => e.CommentsCount)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.EventLocation).HasMaxLength(200);
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.PublishedDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription).HasColumnType("text");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.Author).WithMany(p => p.News)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("News_ibfk_1");

            entity.HasMany(d => d.Categories).WithMany(p => p.News)
                .UsingEntity<Dictionary<string, object>>(
                    "NewsCategoryRelation",
                    r => r.HasOne<NewsCategory>().WithMany()
                        .HasForeignKey("CategoryId")
                        .HasConstraintName("NewsCategoryRelation_ibfk_2"),
                    l => l.HasOne<News>().WithMany()
                        .HasForeignKey("NewsId")
                        .HasConstraintName("NewsCategoryRelation_ibfk_1"),
                    j =>
                    {
                        j.HasKey("NewsId", "CategoryId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("NewsCategoryRelation");
                    });
        });

        modelBuilder.Entity<NewsCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("NewsCategory");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Slug).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Product");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ProductUrl).HasMaxLength(245);
            entity.Property(e => e.Title).HasMaxLength(245);
        });

        modelBuilder.Entity<Publication>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Publication");
            entity.Property(e => e.Version).IsConcurrencyToken().HasDefaultValue(0);

            entity.Property(e => e.Abstract).HasColumnType("text");
            entity.Property(e => e.Authors).HasColumnType("text");
            entity.Property(e => e.Code).HasMaxLength(200);
            entity.Property(e => e.CodeUrl).HasMaxLength(255);
            entity.Property(e => e.Conference).HasMaxLength(200);
            entity.Property(e => e.ConferenceFullName).HasMaxLength(300);
            entity.Property(e => e.ConferenceYear).HasColumnType("int(11)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.PaperUrl).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");

            entity.HasOne(d => d.News).WithMany(p => p.Publications)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("Publication_ibfk_2");

            entity.HasOne(d => d.PublicationType).WithMany(p => p.Publications)
                .HasForeignKey(d => d.PublicationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Publication_ibfk_1");

            entity.HasMany(d => d.Keywords).WithMany(p => p.Publications)
                .UsingEntity<Dictionary<string, object>>(
                    "PublicationKeywordRelation",
                    r => r.HasOne<PublicationKeyword>().WithMany()
                        .HasForeignKey("KeywordId")
                        .HasConstraintName("PublicationKeywordRelation_ibfk_2"),
                    l => l.HasOne<Publication>().WithMany()
                        .HasForeignKey("PublicationId")
                        .HasConstraintName("PublicationKeywordRelation_ibfk_1"),
                    j =>
                    {
                        j.HasKey("PublicationId", "KeywordId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("PublicationKeywordRelation");
                    });
        });

        modelBuilder.Entity<PublicationAuthorRelation>(entity =>
        {
            entity.HasKey(e => new { e.PublicationId, e.MemberId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("PublicationAuthorRelation");

            entity.Property(e => e.AuthorOrder).HasColumnType("int(11)");
            entity.Property(e => e.IsCorrespondingAuthor).HasDefaultValueSql("'0'");
            entity.Property(e => e.IsEqualContribution).HasDefaultValueSql("'0'");

            entity.HasOne(d => d.Member).WithMany(p => p.PublicationAuthorRelations)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("PublicationAuthorRelation_ibfk_2");

            entity.HasOne(d => d.Publication).WithMany(p => p.PublicationAuthorRelations)
                .HasForeignKey(d => d.PublicationId)
                .HasConstraintName("PublicationAuthorRelation_ibfk_1");
        });

        modelBuilder.Entity<PublicationKeyword>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PublicationKeyword");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.KeywordName).HasMaxLength(100);
        });

        modelBuilder.Entity<PublicationType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PublicationType");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.TypeName).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Reaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.ReactionType).HasColumnType("text");
            entity.Property(e => e.OwnerId).HasColumnType("text");

            entity.HasOne(d => d.News).WithMany(p => p.Reactions)
                .HasForeignKey(d => d.NewsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Reactions_ibfk_1");
        });

        modelBuilder.Entity<Reply>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.AuthorName).HasColumnType("text");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("'0'");
            entity.Property(e => e.OwnerId).HasColumnType("text");

            entity.HasOne(d => d.Comment).WithMany(p => p.Replies)
                .HasForeignKey(d => d.CommentId)
                .HasConstraintName("Replies_ibfk_1");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Student");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CurrentUniversity).HasMaxLength(100);
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Education).HasColumnType("text");
            entity.Property(e => e.StudentType).HasColumnType("enum('PostDoc','Ph.D. Courses','M.S. Courses','Bachelor Courses')");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Student)
                .HasForeignKey<Student>(d => d.Id)
                .HasConstraintName("Student_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
