namespace PruebaWinForms
{
    public partial class Form1 : Form
    {
        public int Count { get; set; }
        public Form1()
        {
            InitializeComponent();
            Count = 0;
            InicializarBoton();
        }

        private void InicializarBoton()
        {
            Button btnMostrarEtiqueta = new Button();
            btnMostrarEtiqueta.Text = "Mostrar";
            btnMostrarEtiqueta.Size = new Size(100, 100);
            btnMostrarEtiqueta.Location = new Point(50 , 160);
            btnMostrarEtiqueta.Click += btnMEClick;
            //btnMostrarEtiqueta.Click += btnContar_Click;
            this.Controls.Add(btnMostrarEtiqueta);
            
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            Count++;
            btnContar.Text = Count.ToString();
        }

        private void btnMEClick(object sender, EventArgs e)
        {
            int y = 160;
            Label lblEtiqueta = new Label();
            lblEtiqueta.Text = "Soy una mariposa!!!";
            lblEtiqueta.Size = new Size(100, 50);
            lblEtiqueta.Location = new Point(160, y);
            lblEtiqueta.ForeColor = Color.Purple;
            this.Controls.Add(lblEtiqueta);
        }
    }
}
