using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventarioProductos
{
    public partial class Form1 : Form
    {
        private TextBox txtProducto;
        private TextBox txtPrecio;
        private TextBox txtStop;
        private TextBox txtId;
        private DataGridView dgvProductos;
        private Button btnGuardar;
        private Button btnListar;
        private Button btnActualizar;
        private Button btnEliminar;

        public Form1()
        {
            InitializeComponent();
            CrearControlesDinamicamente();
            AplicarColoresPersonalizados();
        }

        private void CrearControlesDinamicamente()
        {
            this.Text = "Inventario de Productos";
            this.Size = new Size(680, 390);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl1 = new Label() { Text = "Producto:", Location = new Point(20, 20), AutoSize = true };
            txtProducto = new TextBox() { Location = new Point(120, 20), Width = 150 };

            Label lbl2 = new Label() { Text = "Precio:", Location = new Point(20, 60), AutoSize = true };
            txtPrecio = new TextBox() { Location = new Point(120, 60), Width = 150 };

            Label lbl3 = new Label() { Text = "Stock ", Location = new Point(20, 100), AutoSize = true };
            txtStop = new TextBox() { Location = new Point(120, 100), Width = 150 };

            Label lbl4 = new Label() { Text = "ID (Mod/Eli):", Location = new Point(20, 140), AutoSize = true };
            txtId = new TextBox() { Location = new Point(120, 140), Width = 150 };

            // Configuración mejorada del DataGridView para que las columnas se adapten y no queden cortas
            dgvProductos = new DataGridView()
            {
                Location = new Point(290, 20),
                Size = new Size(350, 300),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            btnGuardar = new Button() { Text = "Guardar", Location = new Point(20, 190), Size = new Size(110, 35) };
            btnGuardar.Click += btnGuardar_Click;

            btnListar = new Button() { Text = "Listar", Location = new Point(150, 190), Size = new Size(110, 35) };
            btnListar.Click += btnListar_Click;

            btnActualizar = new Button() { Text = "Actualizar", Location = new Point(20, 240), Size = new Size(110, 35) };
            btnActualizar.Click += btnActualizar_Click;

            btnEliminar = new Button() { Text = "Eliminar", Location = new Point(150, 240), Size = new Size(110, 35) };
            btnEliminar.Click += btnEliminar_Click;

            this.Controls.Add(lbl1);
            this.Controls.Add(txtProducto);
            this.Controls.Add(lbl2);
            this.Controls.Add(txtPrecio);
            this.Controls.Add(lbl3);
            this.Controls.Add(txtStop);
            this.Controls.Add(lbl4);
            this.Controls.Add(txtId);
            this.Controls.Add(dgvProductos);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnListar);
            this.Controls.Add(btnActualizar);
            this.Controls.Add(btnEliminar);
        }

        private void AplicarColoresPersonalizados()
        {
            this.BackColor = ColorTranslator.FromHtml("#0A1F44");

            Color colorBoton = ColorTranslator.FromHtml("#1E3A8A");
            Color colorAcento = ColorTranslator.FromHtml("#38BDF8");

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = colorBoton;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = colorAcento;
                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = colorAcento;
                }
            }
        }

        private void CargarDatos()
        {
            using (var db = new AppDbContext())
            {
                dgvProductos.DataSource = db.Productos.ToList();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var nuevo = new Productos
                    {
                        Producto = txtProducto.Text,
                        Precio = decimal.Parse(txtPrecio.Text),
                        Stock = int.Parse(txtStop.Text)
                    };
                    db.Productos.Add(nuevo);
                    db.SaveChanges();
                }
                MessageBox.Show("¡Producto guardado exitosamente!");
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtId.Text, out int idBuscado))
                {
                    using (var db = new AppDbContext())
                    {
                        var prod = db.Productos.Find(idBuscado);
                        if (prod != null)
                        {
                            prod.Precio = decimal.Parse(txtPrecio.Text);
                            prod.Stock = int.Parse(txtStop.Text);
                            db.SaveChanges();
                            MessageBox.Show("¡Producto actualizado correctamente!");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró un producto con ese ID.");
                        }
                    }
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa un ID válido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtId.Text, out int idBuscado))
                {
                    using (var db = new AppDbContext())
                    {
                        var prod = db.Productos.Find(idBuscado);
                        if (prod != null)
                        {
                            db.Productos.Remove(prod);
                            db.SaveChanges();
                            MessageBox.Show("¡Producto eliminado correctamente!");
                        }
                        else
                        {
                            MessageBox.Show("No se encontró un producto con ese ID.");
                        }
                    }
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show("Por favor, ingresa un ID válido.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }
}