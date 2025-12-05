using NotasEscolares.Modelos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace ApiTest
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Selecciona la entidad:");
                Console.WriteLine("1. Profesores");
                Console.WriteLine("2. Estudiantes");
                Console.WriteLine("3. Bimestres");
                Console.WriteLine("4. Notas");
                Console.WriteLine("5. Asignaturas");
                Console.WriteLine("0. Salir");
                var entidad = Console.ReadLine();

                if (entidad == "0")
                    break;

                // Bucle para operaciones de la entidad seleccionada
                while (true)
                {
                    Console.WriteLine("Selecciona la operación:");
                    Console.WriteLine("1. Get");
                    Console.WriteLine("2. Post");
                    Console.WriteLine("3. Put");
                    Console.WriteLine("4. Delete");
                    Console.WriteLine("0. Volver al menú principal");
                    var operacion = Console.ReadLine();

                    if (operacion == "0")
                        break;

                    switch (entidad)
                    {
                        case "1":
                            switch (operacion)
                            {
                                case "1": GetProfesores(); break;
                                case "2": PostProfesores(); break;
                                case "3": PutProfesores(); break;
                                case "4": DeleteProfesores(); break;
                            }
                            break;
                        case "2":
                            switch (operacion)
                            {
                                case "1": GetEstudiantes(); break;
                                case "2": PostEstudiantes(); break;
                                case "3": PutEstudiantes(); break;
                                case "4": DeleteEstudiantes(); break;
                            }
                            break;
                        case "3":
                            switch (operacion)
                            {
                                case "1": GetBimestres(); break;
                                case "2": PostBimestres(); break;
                                case "3": PutBimestres(); break;
                                case "4": DeleteBimestres(); break;
                            }
                            break;
                        case "4":
                            switch (operacion)
                            {
                                case "1": GetNotas(); break;
                                case "2": PostNotas(); break;
                                case "3": PutNotas(); break;
                                case "4": DeleteNotas(); break;
                            }
                            break;
                        case "5":
                            switch (operacion)
                            {
                                case "1": GetAsignaturas(); break;
                                case "2": PostAsignaturas(); break;
                                case "3": PutAsignaturas(); break;
                                case "4": DeleteAsignaturas(); break;
                            }
                            break;
                    }

                    Console.WriteLine("Presiona Enter para continuar...");
                    Console.ReadLine();
                    // Console.Clear(); // <-- Elimina esta línea para mantener el historial en pantalla
                }
            }

            Console.WriteLine("Programa finalizado. Presiona Enter para salir...");
            Console.ReadLine();
        }

        // Profesores
        public static void GetProfesores()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var response = httpClient.GetAsync("api/Profesores").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var profesores = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResult<List<Profesor>>>(json);
            Console.WriteLine(json);
        }
        public static void PostProfesores()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var nuevoProfesor = new Profesor() { Id = 0, Nombre = "Juan", Apellido = "Pérez" };
            var profesorJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevoProfesor);
            var content = new StringContent(profesorJson, Encoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/Profesores", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void PutProfesores()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del profesor a actualizar: ");
            var id = Console.ReadLine();
            var profesorActualizado = new Profesor() { Id = int.Parse(id), Nombre = "Juan Actualizado", Apellido = "Pérez" };
            var profesorJson = Newtonsoft.Json.JsonConvert.SerializeObject(profesorActualizado);
            var content = new StringContent(profesorJson, Encoding.UTF8, "application/json");
            var response = httpClient.PutAsync($"api/Profesores/{id}", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void DeleteProfesores()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del profesor a eliminar: ");
            var id = Console.ReadLine();
            var response = httpClient.DeleteAsync($"api/Profesores/{id}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }

        // Estudiantes
        public static void GetEstudiantes()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var response = httpClient.GetAsync("api/Estudiantes").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var estudiantes = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResult<List<Estudiante>>>(json);
            Console.WriteLine(json);
        }
        public static void PostEstudiantes()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var nuevoEstudiante = new Estudiante() { Id = 0, Nombre = "Ana", Apellido = "García", Cedula = 1234567890 };
            var estudianteJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevoEstudiante);
            var content = new StringContent(estudianteJson, Encoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/Estudiantes", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void PutEstudiantes()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del estudiante a actualizar: ");
            var id = Console.ReadLine();
            var estudianteActualizado = new Estudiante() { Id = int.Parse(id), Nombre = "Ana Actualizada", Apellido = "García", Cedula = 1234567890 };
            var estudianteJson = Newtonsoft.Json.JsonConvert.SerializeObject(estudianteActualizado);
            var content = new StringContent(estudianteJson, Encoding.UTF8, "application/json");
            var response = httpClient.PutAsync($"api/Estudiantes/{id}", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void DeleteEstudiantes()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del estudiante a eliminar: ");
            var id = Console.ReadLine();
            var response = httpClient.DeleteAsync($"api/Estudiantes/{id}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }

        // Bimestres
        public static void GetBimestres()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var response = httpClient.GetAsync("api/Bimestres").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var bimestres = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResult<List<Bimestre>>>(json);
            Console.WriteLine(json);
        }
        public static void PostBimestres()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var nuevoBimestre = new Bimestre() { Id = 0, BimestreTipo = "Primer Bimestre" };
            var bimestreJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevoBimestre);
            var content = new StringContent(bimestreJson, Encoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/Bimestres", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void PutBimestres()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del bimestre a actualizar: ");
            var id = Console.ReadLine();
            var bimestreActualizado = new Bimestre() { Id = int.Parse(id), BimestreTipo = "Primer Bimestre Actualizado" };
            var bimestreJson = Newtonsoft.Json.JsonConvert.SerializeObject(bimestreActualizado);
            var content = new StringContent(bimestreJson, Encoding.UTF8, "application/json");
            var response = httpClient.PutAsync($"api/Bimestres/{id}", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void DeleteBimestres()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id del bimestre a eliminar: ");
            var id = Console.ReadLine();
            var response = httpClient.DeleteAsync($"api/Bimestres/{id}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }

        // Notas
        public static void GetNotas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var response = httpClient.GetAsync("api/Notas").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var notas = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResult<List<Nota>>>(json);
            Console.WriteLine(json);
        }
        public static void PostNotas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var nuevaNota = new Nota()
            {
                Id = 0,
                BimestreId = 2,
                AsignaturaId = 2,
                EstudianteId = 2,
                Tareas = 8.5,
                Prueba = 7.0,
                Examen = 9.0,
                NotaFinal = 8.2,
                NotaBimestral = 8.0
            };
            var notaJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevaNota);
            var content = new StringContent(notaJson, Encoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/Notas", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void PutNotas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id de la nota a actualizar: ");
            var id = Console.ReadLine();
            var notaActualizada = new Nota()
            {
                Id = int.Parse(id),
                BimestreId = 2,
                AsignaturaId = 2,
                EstudianteId = 2,
                Tareas = 9.0,
                Prueba = 7.0,
                Examen = 9.0,
                NotaFinal = 8.5,
                NotaBimestral = 8.2
            };
            var notaJson = Newtonsoft.Json.JsonConvert.SerializeObject(notaActualizada);
            var content = new StringContent(notaJson, Encoding.UTF8, "application/json");
            var response = httpClient.PutAsync($"api/Notas/{id}", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void DeleteNotas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id de la nota a eliminar: ");
            var id = Console.ReadLine();
            var response = httpClient.DeleteAsync($"api/Notas/{id}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }

        // Asignaturas
        public static void GetAsignaturas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var response = httpClient.GetAsync("api/Asignaturas").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var asignaturas = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiResult<List<Asignatura>>>(json);
            Console.WriteLine(json);
        }
        public static void PostAsignaturas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            var nuevaAsignatura = new Asignatura() { Id = 0, Nombre = "Matemáticas", ProfesorId = 2 };
            var asignaturaJson = Newtonsoft.Json.JsonConvert.SerializeObject(nuevaAsignatura);
            var content = new StringContent(asignaturaJson, Encoding.UTF8, "application/json");
            var response = httpClient.PostAsync("api/Asignaturas", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void PutAsignaturas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id de la asignatura a actualizar: ");
            var id = Console.ReadLine();
            var asignaturaActualizada = new Asignatura() { Id = int.Parse(id), Nombre = "Matemáticas Avanzadas", ProfesorId = 2 };
            var asignaturaJson = Newtonsoft.Json.JsonConvert.SerializeObject(asignaturaActualizada);
            var content = new StringContent(asignaturaJson, Encoding.UTF8, "application/json");
            var response = httpClient.PutAsync($"api/Asignaturas/{id}", content).Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
        public static void DeleteAsignaturas()
        {
            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7116/");
            Console.Write("Id de la asignatura a eliminar: ");
            var id = Console.ReadLine();
            var response = httpClient.DeleteAsync($"api/Asignaturas/{id}").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(json);
        }
    }
}