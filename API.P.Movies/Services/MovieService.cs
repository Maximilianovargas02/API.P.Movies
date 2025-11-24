using API.P.Movies.DAL.Models;
using API.P.Movies.DAL.Models.Dtos;
using API.P.Movies.Repository.IRepository;
using API.P.Movies.Services.IServices;
using AutoMapper;

namespace API.P.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<MovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();
            return _mapper.Map<ICollection<MovieDto>>(movies);
        }

        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);
            if (movie is null) return null;

            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<bool> MovieExistsByIdAsync(int id)
        {
            return await _movieRepository.MovieExistsByIdAsync(id);
        }

        public async Task<bool> MovieExistsByNameAsync(string name)
        {
            return await _movieRepository.MovieExistsByNameAsync(name);
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateUpdateDto dto)
        {
            var existsByName = await _movieRepository.MovieExistsByNameAsync(dto.Name);
            if (existsByName)
            {
                throw new InvalidOperationException($"Ya existe una película con el nombre '{dto.Name}'");
            }

            var movie = _mapper.Map<Movie>(dto);

            var created = await _movieRepository.CreateMovieAsync(movie);
            if (!created)
            {
                throw new InvalidOperationException("Ocurrió un error al crear la película");
            }

            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<MovieDto> UpdateMovieAsync(MovieCreateUpdateDto dto, int id)
        {
            var existingMovie = await _movieRepository.GetMovieAsync(id);

            if (existingMovie is null)
            {
                throw new KeyNotFoundException($"No se encontró la película con Id {id}");
            }

            var existsByName = await _movieRepository.MovieExistsByNameAsync(dto.Name);
            if (existsByName && !string.Equals(existingMovie.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Ya existe una película con el nombre '{dto.Name}'");
            }

            _mapper.Map(dto, existingMovie);

            var updated = await _movieRepository.UpdateMovieAsync(existingMovie);
            if (!updated)
            {
                throw new InvalidOperationException("Ocurrió un error al actualizar la película");
            }

            return _mapper.Map<MovieDto>(existingMovie);
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var exists = await _movieRepository.MovieExistsByIdAsync(id);
            if (!exists)
            {
                throw new InvalidOperationException($"No se encontró la película con Id {id}");
            }

            var deleted = await _movieRepository.DeleteMovieAsync(id);
            if (!deleted)
            {
                throw new InvalidOperationException("Ocurrió un error al eliminar la película");
            }

            return deleted;
        }
    }
}
