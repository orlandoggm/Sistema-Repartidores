using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Repartidores.Logica
{
    internal class Gestor
    {
        public bool HayPedido { get; set; } = false;
        public bool pedidoAceptado { get; set; } = false;
        public int DistanciaPedido { get; set; } = 0;
        public string Destinatario { get; set; } = "";
        public Repartidor RepartidorElegido { get; set; }
        private string[] nombres = {
            "Juan Pérez", "María López", "Carlos Hernández", "Ana García",
            "Luis Martínez", "Sofía Rodríguez", "Jorge Sánchez", "Laura Ramírez",
            "Miguel Torres", "Elena Flores", "Diego Vargas", "Fernanda Castillo",
            "Ricardo Morales", "Gabriela Ortiz", "Andrés Navarro", "Paola Cruz",
            "Daniel Reyes", "Valeria Mendoza", "Hugo Silva", "Camila Rojas",

            "Alejandro Ruiz", "Lucía Herrera", "Fernando Castro", "Patricia Delgado",
            "Raúl Vega", "Mónica Campos", "Esteban Aguilar", "Claudia Paredes",
            "Iván Salazar", "Daniela Fuentes", "Óscar Cabrera", "Verónica Peña",
            "Sergio Ibarra", "Natalia Escobar", "Alberto Medina", "Andrea Cárdenas",
            "Javier Domínguez", "Mariana Cortés", "Roberto León", "Carolina Mejía",

            "Eduardo Núñez", "Isabel Valdez", "Tomás Bravo", "Paula Gallardo",
            "Sebastián Lozano", "Alicia Rivas", "Guillermo Solís", "Teresa Figueroa",
            "Marco Jiménez", "Beatriz Maldonado", "Emilio Rocha", "Lorena Espinoza",
            "Ángel Acosta", "Rosa Villanueva", "Francisco Guerrero", "Julia Zamora",
            "Héctor Ponce", "Silvia Ochoa", "Rubén Cuevas", "Diana Beltrán",

            "Gerardo Luna", "Cecilia Miranda", "Ignacio Bautista", "Adriana Rosales",
            "Pablo Serrano", "Karina Montes", "Samuel Barrera", "Yolanda Tapia",
            "Arturo Calderón", "Lidia Peralta", "Víctor Carrillo", "Sandra Benítez",
            "Rafael Molina", "Gloria Andrade", "Jesús Valencia", "Martha Padilla",

            "Leonardo Chávez", "Susana Treviño", "Mauricio Galván", "Leticia Arce",
            "Enrique Santillán", "Olga Arellano", "Armando Esquivel", "Nora Castañeda",
            "Fabián Quintana", "Irene Téllez", "Rodrigo Monroy", "Elsa Valenzuela",
            "Cristian Palacios", "Paty Barragán", "Bruno Zavala", "Rebeca Cardona"
        };

        public void CrearPedido()
        {
            var random = new Random();
            HayPedido = true;
            DistanciaPedido = random.Next(1, 21);
            Destinatario = nombres[random.Next(1, nombres.Length-1)];
    
        }
    }
}
