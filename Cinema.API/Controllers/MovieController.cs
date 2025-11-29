using Cinema.Domain.Repositories.Interfaces;
using Cinema.Model.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.API.Controllers;

[ApiController]
[Route("api/movies")]
public class MovieController(IAsyncMovieRepository repository) : AController<Movie>(repository)
{
    
}