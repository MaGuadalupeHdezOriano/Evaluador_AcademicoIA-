namespace EvaluadorAcademico.Web.Models;

public class ResultadoIA
{
    public string Matricula { get; set; } = "";

    public decimal Asistencia { get; set; }

    public decimal Actividades { get; set; }

    public decimal Practicas { get; set; }

    public decimal Examen { get; set; }
}