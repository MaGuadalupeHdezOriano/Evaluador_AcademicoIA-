using EvaluadorAcademico.Web.Models;
using EvaluadorAcademico.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EvaluadorAcademico.Web.Pages;

public class CapturaInteligenteModel : PageModel
{
    private readonly FoundryService _foundry;

    private readonly ExcelService _excel;

    private readonly CalculoService _calculo;

    public CapturaInteligenteModel(
        FoundryService foundry)
    {
        _foundry = foundry;

        _excel = new ExcelService();

        _calculo = new CalculoService();
    }

    [BindProperty]
    public string Texto { get; set; } = "";

    public ResultadoIA? Resultado { get; set; }

    public Alumno? AlumnoEncontrado { get; set; }

    public Evaluacion? EvaluacionCalculada { get; set; }

    public string Mensaje { get; set; } = "";

    public async Task OnPost()
    {
        var respuesta =
            await _foundry
                .InterpretarEvaluacionAsync(Texto);

        Console.WriteLine("RESPUESTA IA:");
        Console.WriteLine(respuesta);

        Resultado =
            _foundry
                .ConvertirRespuesta(respuesta);

        AlumnoEncontrado =
            _excel.BuscarAlumno(
                Resultado.Matricula);

        if (AlumnoEncontrado != null)
        {
            var parametros =
                _excel.ObtenerParametros();

            var evaluacion =
                new Evaluacion
                {
                    Matricula =
                        Resultado.Matricula,

                    Asistencia =
                        Resultado.Asistencia,

                    Actividades =
                        Resultado.Actividades,

                    Practicas =
                        Resultado.Practicas,

                    Examen =
                        Resultado.Examen
                };

            EvaluacionCalculada =
                _calculo.Calcular(
                    evaluacion,
                    parametros);
                    _excel.GuardarEvaluacion(
                         EvaluacionCalculada,
                         AlumnoEncontrado.Nombre);

Mensaje =
    "✅ Evaluación guardada correctamente en Excel.";
        }
    }
}