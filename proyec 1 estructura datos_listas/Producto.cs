namespace Listas;

    public class Producto
    {
        private string nombre;
        private string id;
        private decimal precio;

        public Producto() { }

        public Producto(string nombre, string id, decimal precio)
        {
            this.nombre = nombre;
            this.id = id;
            this.precio = precio;
        }

        public string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }

        public string Id
        {
            get { return this.id; }
        }

        public decimal Precio
        {
            get { return this.precio; }
            set { this.precio = value; }
        }

       
    }

