namespace AuthApp.Domain.Entities   // como el "módulo" — indica dónde vive este archivo
{
    public class Role               // public = accesible desde otros proyectos
    {
        public int Id { get; set; }         // propiedad con getter y setter
        public string Name { get; set; } = string.Empty;   // = string vacío por defecto
    }
}