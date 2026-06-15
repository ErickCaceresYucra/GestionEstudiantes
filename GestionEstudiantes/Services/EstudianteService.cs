using GestionEstudiantes.Exceptions;
using GestionEstudiantes.Models;
using GestionEstudiantes.Repositories;
using GestionEstudiantes.Validators;

namespace GestionEstudiantes.Services
{
    public class EstudianteService
    {
        private readonly IEstudianteRepository _repository;
        private readonly IValidator<Estudiante> _validator;

        public EstudianteService(IEstudianteRepository repository, IValidator<Estudiante> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<List<Estudiante>> ObtenerTodosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Estudiante?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0");

            return await _repository.GetByIdAsync(id);
        }

        public async Task<Estudiante> AgregarAsync(Estudiante nuevo)
        {
            // Validar formato
            var validationResult = _validator.Validate(nuevo);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.GetErrorsSummary());

            // Regla: máximo 3 estudiantes con promedio > 9.5
            var estudiantes = await _repository.GetAllAsync();
            var estudiantesDestacados = estudiantes.Count(e => e.Promedio > 9.5);

            if (nuevo.Promedio > 9.5 && estudiantesDestacados >= 3)
                throw new BusinessException("Límite de estudiantes destacados alcanzado (máximo 3)");

            // Regla: menores de edad requieren promedio mínimo 6.1
            if (nuevo.Edad < 18 && nuevo.Promedio < 6.1)
                throw new BusinessException("Los estudiantes menores de edad deben tener promedio mínimo 6.1");

            await _repository.AddAsync(nuevo);
            return nuevo;
        }

        public async Task EliminarAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0");

            await _repository.DeleteAsync(id);
        }

        public async Task ActualizarAsync(Estudiante estudiante)
        {
            if (estudiante == null)
                throw new ArgumentNullException(nameof(estudiante));

            // Validar formato
            var validationResult = _validator.Validate(estudiante);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.GetErrorsSummary());

            // Regla: máximo 3 estudiantes con promedio > 9.5 (excluir el propio estudiante si ya existe)
            var estudiantes = await _repository.GetAllAsync();
            var estudiantesDestacados = estudiantes.Count(e => e.Promedio > 9.5 && e.Id != estudiante.Id);

            if (estudiante.Promedio > 9.5 && estudiantesDestacados >= 3)
                throw new BusinessException("Límite de estudiantes destacados alcanzado (máximo 3)");

            // Regla: menores de edad requieren promedio mínimo 6.1
            if (estudiante.Edad < 18 && estudiante.Promedio < 6.1)
                throw new BusinessException("Los estudiantes menores de edad deben tener promedio mínimo 6.1");

            await _repository.UpdateAsync(estudiante);
        }

        public async Task<List<Estudiante>> BuscarAsync(string? nombre, int? edadMin, int? edadMax, double? promedioMin)
        {
            var estudiantes = await _repository.GetAllAsync();
            var query = estudiantes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(e => e.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

            if (edadMin.HasValue)
                query = query.Where(e => e.Edad >= edadMin.Value);

            if (edadMax.HasValue)
                query = query.Where(e => e.Edad <= edadMax.Value);

            if (promedioMin.HasValue)
                query = query.Where(e => e.Promedio >= promedioMin.Value);

            return query.ToList();
        }

        public async Task<EstadisticasEstudiantes> ObtenerEstadisticasAsync()
        {
            var estudiantes = await _repository.GetAllAsync();

            if (!estudiantes.Any())
                return new EstadisticasEstudiantes();

            return new EstadisticasEstudiantes
            {
                TotalEstudiantes = estudiantes.Count(),
                PromedioGeneral = estudiantes.Average(e => e.Promedio),
                MejorEstudiante = estudiantes.OrderByDescending(e => e.Promedio).FirstOrDefault(),
                PeorEstudiante = estudiantes.OrderBy(e => e.Promedio).FirstOrDefault(),
                Aprobados = estudiantes.Count(e => e.EstaAprobado()),
                Reprobados = estudiantes.Count(e => !e.EstaAprobado())
            };
        }
    }

    public class EstadisticasEstudiantes
    {
        public int TotalEstudiantes { get; set; }
        public double PromedioGeneral { get; set; }
        public Estudiante? MejorEstudiante { get; set; }
        public Estudiante? PeorEstudiante { get; set; }
        public int Aprobados { get; set; }
        public int Reprobados { get; set; }
    }
}