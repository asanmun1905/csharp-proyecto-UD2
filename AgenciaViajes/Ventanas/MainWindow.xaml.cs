using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AgenciaViajes.Database;
using AgenciaViajes.Models;

namespace AgenciaViajes.Ventanas
{
    public partial class MainWindow : Window
    {
        private const string TituloApp = "Agencia de viajes";

        private static readonly string[] Continentes =
        {
            "Europa", "Asia", "África", "América del Norte", "América del Sur", "Oceanía"
        };

        private readonly AgenciaDb _db = new AgenciaDb();

        private int _destinoEditandoId = 0;   // 0 = formulario en modo "nuevo"
        private int _viajeEditandoId = 0;     // 0 = formulario en modo "nuevo"
        private bool _cargando = false;       // evita eventos en cascada al recargar listas
        private bool _listo = false;          // true cuando la ventana ya terminó de cargar

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        // ============================================================
        //  Arranque
        // ============================================================
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.Inicializar();   // crea las tablas si no existen (y datos de ejemplo si está vacía)
                cmbContinente.ItemsSource = Continentes;
                CargarDestinos();
                LimpiarFormularioDestino();
                LimpiarFormularioViaje();
                _listo = true;
            }
            catch (Exception ex)
            {
                MostrarErrorBd(ex);
            }
        }

        // ============================================================
        //  Carga de listados
        // ============================================================

        // Carga el listado principal (destinos), aplicando el texto de búsqueda
        private void CargarDestinos(int? seleccionarId = null)
        {
            int? seleccionPrevia = seleccionarId;
            if (!seleccionPrevia.HasValue)
                seleccionPrevia = lbDestinos.SelectedValue as int?;

            _cargando = true;
            try
            {
                lbDestinos.ItemsSource = _db.ObtenerDestinos(txtBuscarDestino.Text.Trim());
                if (seleccionPrevia.HasValue)
                    lbDestinos.SelectedValue = seleccionPrevia.Value;

                // ComboBox del formulario de viajes: todos los destinos
                int? destinoCombo = cmbDestinoViaje.SelectedValue as int?;
                cmbDestinoViaje.ItemsSource = _db.ObtenerDestinos("");
                if (destinoCombo.HasValue)
                    cmbDestinoViaje.SelectedValue = destinoCombo.Value;
            }
            finally
            {
                _cargando = false;
            }

            CargarViajes();
        }

        // Carga el segundo listado: viajes del destino seleccionado + filtros
        private void CargarViajes()
        {
            int? destinoId = lbDestinos.SelectedValue as int?;
            string texto = txtBuscarViaje.Text.Trim();
            double? precioMax = null;
            if (sldPrecioMax.Value < sldPrecioMax.Maximum)
                precioMax = sldPrecioMax.Value;

            _cargando = true;
            try
            {
                dgViajes.ItemsSource = _db.ObtenerViajes(destinoId, texto, precioMax);
            }
            finally
            {
                _cargando = false;
            }

            Destino seleccionado = lbDestinos.SelectedItem as Destino;
            txtTituloViajes.Text = seleccionado != null ? "Viajes a " + seleccionado.Nombre : "Todos los viajes";
            ActualizarEstado();
        }

        private void ActualizarEstado()
        {
            txtEstado.Text = lbDestinos.Items.Count + " destinos  ·  " + dgViajes.Items.Count + " viajes mostrados";
        }

        // ============================================================
        //  Eventos de listas y filtros
        // ============================================================

        // Al elegir un destino se sincronizan el formulario y el listado de viajes
        private void lbDestinos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_cargando) return;

            Destino d = lbDestinos.SelectedItem as Destino;
            if (d != null)
                CargarDestinoEnFormulario(d);
            else
                LimpiarFormularioDestino();

            CargarViajes();
            LimpiarFormularioViaje();
        }

        private void dgViajes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_cargando) return;

            Viaje v = dgViajes.SelectedItem as Viaje;
            if (v != null)
                CargarViajeEnFormulario(v);
        }

        private void txtBuscarDestino_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_listo) return;
            CargarDestinos();
        }

        private void txtBuscarViaje_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_listo) return;
            CargarViajes();
        }

        private void sldPrecioMax_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_listo) return;

            if (sldPrecioMax.Value >= sldPrecioMax.Maximum)
                txtPrecioMaxEtiqueta.Text = "Precio máximo: sin límite";
            else
                txtPrecioMaxEtiqueta.Text = "Precio máximo: " + sldPrecioMax.Value.ToString("N0") + " €";

            CargarViajes();
        }

        private void btnVerTodos_Click(object sender, RoutedEventArgs e)
        {
            DeseleccionarDestino();
        }

        // Solo permite escribir dígitos en los campos numéricos enteros
        private void SoloNumeros_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        // ============================================================
        //  Formulario de DESTINOS
        // ============================================================
        private void CargarDestinoEnFormulario(Destino d)
        {
            _destinoEditandoId = d.Id;
            txtNombreDestino.Text = d.Nombre;
            txtPaisDestino.Text = d.Pais;
            cmbContinente.SelectedItem = d.Continente;
            txtModoDestino.Text = "Editando destino #" + d.Id;
        }

        private void LimpiarFormularioDestino()
        {
            _destinoEditandoId = 0;
            txtNombreDestino.Clear();
            txtPaisDestino.Clear();
            cmbContinente.SelectedIndex = -1;
            txtModoDestino.Text = "Nuevo destino";
        }

        // Quita la selección de la lista de destinos y muestra todos los viajes
        private void DeseleccionarDestino()
        {
            _cargando = true;
            lbDestinos.SelectedItem = null;
            _cargando = false;

            LimpiarFormularioDestino();
            CargarViajes();
            LimpiarFormularioViaje();
        }

        private void btnLimpiarDestino_Click(object sender, RoutedEventArgs e)
        {
            DeseleccionarDestino();
            txtNombreDestino.Focus();
        }

        // Valida los campos del destino y construye el objeto
        private bool TryLeerDestino(out Destino destino)
        {
            destino = null;
            string nombre = txtNombreDestino.Text.Trim();
            string pais = txtPaisDestino.Text.Trim();

            if (nombre.Length == 0)
            {
                Aviso("Escribe el nombre del destino.");
                txtNombreDestino.Focus();
                return false;
            }
            if (pais.Length == 0)
            {
                Aviso("Escribe el país del destino.");
                txtPaisDestino.Focus();
                return false;
            }
            if (cmbContinente.SelectedItem == null)
            {
                Aviso("Elige un continente.");
                cmbContinente.Focus();
                return false;
            }

            destino = new Destino
            {
                Nombre = nombre,
                Pais = pais,
                Continente = (string)cmbContinente.SelectedItem
            };
            return true;
        }

        private void btnGuardarDestino_Click(object sender, RoutedEventArgs e)
        {
            Destino d;
            if (!TryLeerDestino(out d)) return;

            try
            {
                int idSeleccion;
                if (_destinoEditandoId == 0)
                {
                    // Insertar nuevo registro en SQLite
                    idSeleccion = _db.InsertarDestino(d);
                    MessageBox.Show("Destino añadido correctamente.", TituloApp,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    if (MessageBox.Show("¿Quieres actualizar este destino?", TituloApp,
                            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                        return;

                    d.Id = _destinoEditandoId;
                    _db.ActualizarDestino(d);
                    idSeleccion = d.Id;
                    MessageBox.Show("Destino actualizado.", TituloApp,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CargarDestinos(idSeleccion);

                Destino seleccionado = lbDestinos.SelectedItem as Destino;
                if (seleccionado != null)
                    CargarDestinoEnFormulario(seleccionado);
                else
                    LimpiarFormularioDestino();

                LimpiarFormularioViaje();
            }
            catch (Exception ex)
            {
                MostrarErrorBd(ex);
            }
        }

        private void btnEliminarDestino_Click(object sender, RoutedEventArgs e)
        {
            if (_destinoEditandoId == 0)
            {
                Aviso("Selecciona un destino de la lista para eliminarlo.");
                return;
            }

            try
            {
                int numViajes = _db.ContarViajesDeDestino(_destinoEditandoId);
                string mensaje = "¿Seguro que quieres eliminar el destino \"" + txtNombreDestino.Text + "\"?";
                if (numViajes > 0)
                    mensaje += "\n\nTambién se eliminarán sus " + numViajes + " viaje(s).";

                if (MessageBox.Show(mensaje, TituloApp, MessageBoxButton.YesNo,
                        MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    return;

                _db.EliminarDestino(_destinoEditandoId);
                MessageBox.Show("Destino eliminado.", TituloApp,
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _cargando = true;
                cmbDestinoViaje.SelectedIndex = -1;
                lbDestinos.SelectedItem = null;
                _cargando = false;

                LimpiarFormularioDestino();
                CargarDestinos();
                LimpiarFormularioViaje();
            }
            catch (Exception ex)
            {
                MostrarErrorBd(ex);
            }
        }

        // ============================================================
        //  Formulario de VIAJES
        // ============================================================
        private void CargarViajeEnFormulario(Viaje v)
        {
            _viajeEditandoId = v.Id;
            txtNombreViaje.Text = v.Nombre;
            cmbDestinoViaje.SelectedValue = v.DestinoId;
            txtPrecio.Text = v.Precio.ToString("0.##", CultureInfo.CurrentCulture);
            dpFecha.SelectedDate = v.Fecha;
            txtDias.Text = v.DuracionDias.ToString();
            txtPlazas.Text = v.Plazas.ToString();
            txtModoViaje.Text = "Editando viaje #" + v.Id;
        }

        private void LimpiarFormularioViaje()
        {
            _viajeEditandoId = 0;
            txtNombreViaje.Clear();
            txtPrecio.Clear();
            dpFecha.SelectedDate = null;
            txtDias.Clear();
            txtPlazas.Clear();
            txtModoViaje.Text = "Nuevo viaje";

            // Si hay un destino seleccionado en la lista, se propone para el viaje nuevo
            int? destinoId = lbDestinos.SelectedValue as int?;
            if (destinoId.HasValue)
                cmbDestinoViaje.SelectedValue = destinoId.Value;
            else
                cmbDestinoViaje.SelectedIndex = -1;

            _cargando = true;
            dgViajes.SelectedItem = null;
            _cargando = false;
        }

        private void btnLimpiarViaje_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormularioViaje();
            txtNombreViaje.Focus();
        }

        // Valida los campos del viaje y construye el objeto
        private bool TryLeerViaje(out Viaje viaje)
        {
            viaje = null;
            string nombre = txtNombreViaje.Text.Trim();

            if (nombre.Length == 0)
            {
                Aviso("Escribe el nombre del viaje.");
                txtNombreViaje.Focus();
                return false;
            }
            if (!(cmbDestinoViaje.SelectedValue is int))
            {
                Aviso("Elige el destino del viaje.");
                cmbDestinoViaje.Focus();
                return false;
            }

            double precio;
            if (!double.TryParse(txtPrecio.Text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out precio) || precio <= 0)
            {
                Aviso("El precio debe ser un número mayor que 0 (usa coma para los decimales).");
                txtPrecio.Focus();
                return false;
            }
            if (!dpFecha.SelectedDate.HasValue)
            {
                Aviso("Elige la fecha de salida.");
                dpFecha.Focus();
                return false;
            }

            int dias;
            if (!int.TryParse(txtDias.Text.Trim(), out dias) || dias <= 0)
            {
                Aviso("Los días deben ser un número entero mayor que 0.");
                txtDias.Focus();
                return false;
            }

            int plazas;
            if (!int.TryParse(txtPlazas.Text.Trim(), out plazas) || plazas < 0)
            {
                Aviso("Las plazas deben ser un número entero (0 o más).");
                txtPlazas.Focus();
                return false;
            }

            viaje = new Viaje
            {
                Nombre = nombre,
                DestinoId = (int)cmbDestinoViaje.SelectedValue,
                Precio = precio,
                Fecha = dpFecha.SelectedDate.Value,
                DuracionDias = dias,
                Plazas = plazas
            };
            return true;
        }

        private void btnGuardarViaje_Click(object sender, RoutedEventArgs e)
        {
            Viaje v;
            if (!TryLeerViaje(out v)) return;

            try
            {
                if (_viajeEditandoId == 0)
                {
                    // Insertar nuevo registro en SQLite
                    _db.InsertarViaje(v);
                    MessageBox.Show("Viaje añadido correctamente.", TituloApp,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    if (MessageBox.Show("¿Quieres actualizar este viaje?", TituloApp,
                            MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                        return;

                    v.Id = _viajeEditandoId;
                    _db.ActualizarViaje(v);
                    MessageBox.Show("Viaje actualizado.", TituloApp,
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CargarViajes();
                LimpiarFormularioViaje();
            }
            catch (Exception ex)
            {
                MostrarErrorBd(ex);
            }
        }

        private void btnEliminarViaje_Click(object sender, RoutedEventArgs e)
        {
            if (_viajeEditandoId == 0)
            {
                Aviso("Selecciona un viaje de la lista para eliminarlo.");
                return;
            }

            if (MessageBox.Show("¿Seguro que quieres eliminar el viaje \"" + txtNombreViaje.Text + "\"?",
                    TituloApp, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                _db.EliminarViaje(_viajeEditandoId);
                MessageBox.Show("Viaje eliminado.", TituloApp,
                    MessageBoxButton.OK, MessageBoxImage.Information);

                CargarViajes();
                LimpiarFormularioViaje();
            }
            catch (Exception ex)
            {
                MostrarErrorBd(ex);
            }
        }

        // ============================================================
        //  Mensajes
        // ============================================================
        private void Aviso(string mensaje)
        {
            MessageBox.Show(mensaje, "Datos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void MostrarErrorBd(Exception ex)
        {
            MessageBox.Show("No se pudo completar la operación con la base de datos:\n" + ex.Message,
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
