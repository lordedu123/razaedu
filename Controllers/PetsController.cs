using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using razaedu.Models;

namespace razaedu.Controllers
{
    public class PetsController : Controller
    {
        private static List<Pet> pets = new List<Pet>();
        private static int nextId = 1;

        public PetsController()
        {
            if (!pets.Any())
            {
                var razasConImagenes = new Dictionary<string, string>
                {
                    { "Beagle", "https://vetplace.pe/wp-content/uploads/2021/07/beagle.jpg" },
                    { "Bulldog Francés", "https://vetplace.pe/wp-content/uploads/2021/07/Bulldog-frances-French-Bulldog.jpg" },
                    { "Golden Retriever", "https://vetplace.pe/wp-content/uploads/2021/09/Golden-Retriever.jpg" },
                    { "Labrador Retriever", "https://vetplace.pe/wp-content/uploads/2021/09/Labrador-Retriever.jpeg" },
                    { "Pastor Alemán", "https://vetplace.pe/wp-content/uploads/2021/09/pastor-aleman.jpg" },
                    { "Dálmata", "https://blog.dogfydiet.com/wp-content/uploads/2023/05/Perro-Dalmata-al-aire-libre.jpg" },
                    { "Chihuahua", "https://vetplace.pe/wp-content/uploads/2021/07/Chihuahua.jpg" },
                    { "Poodle", "https://vetplace.pe/wp-content/uploads/2021/09/Caniche-o-Poodle-Toy.jpg" },
                    { "Shih Tzu", "https://vetplace.pe/wp-content/uploads/2021/10/Shih-Tzu-consejos-de-esta-raza-de-perro-pequena.jpg" },
                    { "Husky Siberiano", "https://vetplace.pe/wp-content/uploads/2021/10/informacion-del-perro-siberian-husky.jpg" }
                };

                string[] tamanios = { "pequeño", "mediano", "grande" };

                string[] nombresPerros = {
                    "Luna", "Max", "Rocky", "Bella", "Toby", "Nala", "Zeus", "Milo", "Kira", "Thor",
                    "Simba", "Duke", "Chispa", "Coco", "Rex", "Bobby", "Lola", "Sasha", "Jack", "Maya",
                    "Tommy", "Oso", "Lucky", "Nina", "Bruno", "Daisy", "Shadow", "Chloe", "Kyra", "Benji",
                    "Rocco", "Pecas", "Jazz", "Cookie", "Leo", "Sol", "Moka", "Fiona", "Blue", "Balu",
                    "Greta", "Pancho", "Tango", "Lía", "Polo", "Gala", "Nube", "Tina", "Hachi", "Trixie"
                };

                var random = new Random();

                for (int i = 0; i < 100; i++)
                {
                    var raza = razasConImagenes.Keys.ElementAt(random.Next(razasConImagenes.Count));
                    var nombre = nombresPerros[random.Next(nombresPerros.Length)];

                    pets.Add(new Pet
                    {
                        Id = nextId++,
                        Nombre = nombre,
                        Edad = random.Next(1, 15),
                        Tamaño = tamanios[random.Next(tamanios.Length)],
                        Peso = Math.Round(random.NextDouble() * 50, 1),
                        Categoria = raza,
                        ImagenUrl = razasConImagenes[raza],
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        public IActionResult Index(string category)
        {
            var filtered = string.IsNullOrEmpty(category) || category == "all"
                ? pets
                : pets.Where(p => p.Categoria.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            return View(filtered);
        }

        public IActionResult Details(int id)
        {
            var pet = pets.FirstOrDefault(p => p.Id == id);
            if (pet == null) return NotFound();
            return View(pet);
        }
    }
}
