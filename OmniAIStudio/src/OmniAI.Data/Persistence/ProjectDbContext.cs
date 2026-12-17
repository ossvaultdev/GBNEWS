using Microsoft.EntityFrameworkCore;
using OmniAI.Data.Entities;

namespace OmniAI.Data.Persistence;

public sealed class ProjectDbContext(DbContextOptions<ProjectDbContext> options)
    : DbContext(options)
{
    public DbSet<ProjectMetadataEntity> ProjectMetadata => Set<ProjectMetadataEntity>();

    public DbSet<ModelAssetEntity> ModelAssets => Set<ModelAssetEntity>();

    public DbSet<GenerationRecordEntity> GenerationRecords => Set<GenerationRecordEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectMetadataEntity>().HasKey(project => project.Id);
        modelBuilder.Entity<ModelAssetEntity>().HasIndex(model => model.RelativePath).IsUnique();
        modelBuilder.Entity<GenerationRecordEntity>().HasIndex(record => record.CreatedAtUtc);
    }
}
