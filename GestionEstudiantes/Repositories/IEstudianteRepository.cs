using GestionEstudiantes.Models;

namespace GestionEstudiantes.Repositories
{
    public interface IEstudianteRepository
    {
        // Obtener todos los estudiantes
        Task<List<Estudiante>> GetAllAsync();

        // Obtener estudiante por ID
        Task<Estudiante?> GetByIdAsync(int id);

        // Agregar un nuevo estudiante
        Task AddAsync(Estudiante estudiante);

        // Actualizar un estudiante existente
        Task UpdateAsync(Estudiante estudiante);

        // Eliminar un estudiante por ID
        Task DeleteAsync(int id);

        // Verificar si existe un estudiante por ID
        Task<bool> ExistsAsync(int id);

        // Obtener el total de estudiantes
        Task<int> CountAsync();
    }
}