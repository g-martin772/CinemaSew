using Cinema.Domain.Repositories.Interfaces;
using Cinema.Model;
using Cinema.Model.Entities;

namespace Cinema.Domain.Repositories.Implementations;

public class AsyncMovieRepository(MovieContext context) : AAsyncRepository<Movie>(context), IAsyncMovieRepository
{
    
}