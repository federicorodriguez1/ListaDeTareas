using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ListaDeTareas
{
    public partial class Form1 : Form
    {
        // Clase para representar cada tarea
        class Tarea
        {
            public string Descripcion { get; set; }
            public bool Completada { get; set; }

            public Tarea(string desc)
            {
                Descripcion = desc;
                Completada = false;
            }

            public override string ToString()
            {
                return (Completada ? "[✔] " : "[ ] ") + Descripcion;
            }
        }

        List<Tarea> tareas = new List<Tarea>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nuevaTarea = txtTarea.Text.Trim();

            // IF → validar que no esté vacío
            if (nuevaTarea != "")
            {
                tareas.Add(new Tarea(nuevaTarea));
                txtTarea.Clear();
                MostrarTareas();
            }
            else
            {
                MessageBox.Show("Por favor escribí una tarea antes de agregarla.");
            }
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            // IF → validar que haya una tarea seleccionada
            if (lstTareas.SelectedIndex >= 0)
            {
                tareas[lstTareas.SelectedIndex].Completada = true;
                MostrarTareas();
            }
            else
            {
                MessageBox.Show("Seleccioná una tarea para marcarla como completada.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstTareas.SelectedIndex >= 0)
            {
                tareas.RemoveAt(lstTareas.SelectedIndex);
                MostrarTareas();
            }
            else
            {
                MessageBox.Show("Seleccioná una tarea para eliminar.");
            }
        }

        private void MostrarTareas()
        {
            lstTareas.Items.Clear();

            // FOR → recorrer todas las tareas
            for (int i = 0; i < tareas.Count; i++)
            {
                lstTareas.Items.Add($"{i + 1}. {tareas[i]}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
