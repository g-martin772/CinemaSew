using Cinema.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cinema.Model.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("MOVIES");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("MOVIE_ID");
        builder.Property(m => m.Title).IsRequired().HasMaxLength(200).HasColumnName("MOVIE_TITLE");
        builder.Property(m => m.Director).IsRequired().HasMaxLength(100).HasColumnName("MOVIE_DIRECTOR");
        builder.Property(m => m.Length).IsRequired().HasColumnName("MOVIE_LENGTH");
        builder.Property(m => m.Description).HasMaxLength(1000).HasColumnName("MOVIE_DESCRIPTION");
    }
}