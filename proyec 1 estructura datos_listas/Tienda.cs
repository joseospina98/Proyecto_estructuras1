namespace Listas;

    public class Tienda
    {
        private string nombre;
        private string nit;
        private string direccion;
        private string telefono;

        private ListaEnlazada<Producto> productos;

        public Tienda() 
        {
            productos = new ListaEnlazada<Producto>();
        }

        public Tienda(string nombre, string nit, string direccion, string telefono)
        {
            this.nombre = nombre;
            this.nit = nit;
            this.direccion = direccion;
            this.telefono = telefono;
            this.productos = new ListaEnlazada<Producto>();
        }

        public string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }

        public string Nit
        {
            get { return this.nit; }
        }

        public string Direccion
        {
            get { return this.direccion; }
            set { this.direccion = value; }
        }

        public string Telefono
        {
            get { return this.telefono; }
            set { this.telefono = value; }
        }

        public ListaEnlazada<Producto> Productos
        {
            get { return this.productos; }
        }

        
    }

