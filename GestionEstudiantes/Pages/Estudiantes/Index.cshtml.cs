using GestionEstudiantes.Exceptions;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionEstudiantes.Pages.Estudiantes
{
    public class IndexModel : PageModel
    {
        private readonly EstudianteService _service;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(EstudianteService service, ILogger<IndexModel> logger)
        {
            _service = service;
            _logger = logger;
        }

        public List<Estudiante> Estudiantes { get; set; } = new();
        public EstadisticasEstudiantes? Estadisticas { get; set; }

        // Filters
        [BindProperty(SupportsGet = true)]
        public string? FiltroNombre { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? FiltroEdadMin { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? FiltroEdadMax { get; set; }

        [BindProperty(SupportsGet = true)]
        public double? FiltroPromedioMin { get; set; }

        [BindProperty]
        public Estudiante NuevoEstudiante { get; set; } = new();

        [BindProperty]
        public Estudiante? EstudianteEditando { get; set; }

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatosAsync();
        }

        public async Task<IActionResult> OnGetFiltrarAsync()
        {
            await CargarDatosAsync();
            return Page();
        }

        // Add new student
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarDatosAsync();
                return Page();
            }

            try
            {
                var nuevo = await _service.AgregarAsync(NuevoEstudiante);
                MensajeExito = $"Estudiante '{nuevo.Nombre}' agregado correctamente";
                NuevoEstudiante = new Estudiante();
            }
            catch (ValidationException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de validación");
            }
            catch (BusinessException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de negocio");
            }
            catch (Exception ex)
            {
                MensajeError = "Ocurrió un error inesperado";
                _logger.LogError(ex, "Error al agregar estudiante");
            }

            await CargarDatosAsync();
            return Page();
        }

        // Load student into edit form
        public async Task<IActionResult> OnPostEditarAsync(int id)
        {
            try
            {
                var estudiante = await _service.ObtenerPorIdAsync(id);
                if (estudiante == null)
                {
                    MensajeError = "Estudiante no encontrado";
                    await CargarDatosAsync();
                    return Page();
                }

                EstudianteEditando = estudiante;
                await CargarDatosAsync();
                return Page();
            }
            catch (Exception ex)
            {
                MensajeError = "Error al cargar estudiante para edición";
                _logger.LogError(ex, "Error al cargar estudiante {Id} para edición", id);
            }

            await CargarDatosAsync();
            return Page();
        }

        // Update edited student
        public async Task<IActionResult> OnPostActualizarAsync()
        {
            if (EstudianteEditando == null)
            {
                MensajeError = "No hay estudiante para actualizar";
                await CargarDatosAsync();
                return Page();
            }

            if (!ModelState.IsValid)
            {
                await CargarDatosAsync();
                return Page();
            }

            try
            {
                await _service.ActualizarAsync(EstudianteEditando);
                MensajeExito = "Estudiante actualizado correctamente";
                EstudianteEditando = null;
            }
            catch (ValidationException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de validación al actualizar");
            }
            catch (BusinessException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de negocio al actualizar");
            }
            catch (Exception ex)
            {
                MensajeError = "Ocurrió un error al actualizar";
                _logger.LogError(ex, "Error al actualizar estudiante");
            }

            await CargarDatosAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                await _service.EliminarAsync(id);
                MensajeExito = "Estudiante eliminado correctamente";
            }
            catch (NotFoundException ex)
            {
                MensajeError = ex.Message;
            }
            catch (Exception ex)
            {
                MensajeError = "Error al eliminar el estudiante";
                _logger.LogError(ex, "Error al eliminar estudiante {Id}", id);
            }

            await CargarDatosAsync();
            return Page();
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                // Apply filters if any
                if (!string.IsNullOrWhiteSpace(FiltroNombre) || FiltroEdadMin.HasValue || FiltroEdadMax.HasValue || FiltroPromedioMin.HasValue)
                {
                    Estudiantes = await _service.BuscarAsync(FiltroNombre, FiltroEdadMin, FiltroEdadMax, FiltroPromedioMin);
                }
                else
                {
                    Estudiantes = await _service.ObtenerTodosAsync();
                }

                Estadisticas = await _service.ObtenerEstadisticasAsync();
            }
            catch (Exception ex)
            {
                MensajeError = "Error al cargar los datos";
                _logger.LogError(ex, "Error al cargar estudiantes");
                Estudiantes = new List<Estudiante>();
            }
        }
    }
}
