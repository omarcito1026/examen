namespace examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonCalcular_Click(object sender, EventArgs e)
        {

            //primero vamos a validar que el usuario haya ingresado un sueldo mensual.
            if (string.IsNullOrEmpty(TextBoxSueldo.Text))
            {
                MessageBox.Show("Por favor, ingrese un sueldo mensual.");
                return;
            }
            else
            {
                //ya que validamos ahora sacamos su sueldo del textbox y lo convertimos a double para poder hacer los calculos.
                double sueldo = double.Parse(TextBoxSueldo.Text);
                //usamos el metodo que cree
                double isr = ingreso(sueldo);

                double neto = sueldo - isr;
                //mostramos resultados (esta parte me ayudo el helper de visual para agilizar en mostrar y acortar el codigo?
                label4.Text = $"El ISR a pagar es: {isr:C2}";
                label5.Text = $"El sueldo neto es: {neto:C2}";

            }
        }
        //metodo a usar para calcular el ISR, este metodo se basa en las tablas
        //del SAT para calcular el impuesto a pagar dependiendo del sueldo mensual que se ingrese.
        private double ingreso(double sueldoMensual)
        {
            double cuotaFija = 0;
            double porcentaje = 0;
            double Limite_inferior = 0;


            if (sueldoMensual >= 0.01 && sueldoMensual <= 746.04)
            {
                porcentaje = 0.0192;
                Limite_inferior = 0.01;
                cuotaFija = 0;

            }
            else if (sueldoMensual <= 6332.05)
            {
                porcentaje = 0.064;
                Limite_inferior = 746.04;
                cuotaFija = 14.32;
            }
            else if (sueldoMensual <= 11128.01)
            {
                porcentaje = 0.1088;
                Limite_inferior = 6332.05;
                cuotaFija = 371.83;
            }
            else if (sueldoMensual <= 12935.82)
            {
                porcentaje = 0.16;
                Limite_inferior = 11128.01;
                cuotaFija = 893.63;
            }
            else if (sueldoMensual <= 15487.71)
            {
                porcentaje = 0.1792;
                Limite_inferior = 12935.82;
                cuotaFija = 1318.26;
            }
            else if (sueldoMensual <= 31236.49)
            {
                porcentaje = 0.2136;
                Limite_inferior = 15487.71;
                cuotaFija = 1972.12;
            }
            else if (sueldoMensual <= 49233.00)
            {
                porcentaje = 0.2352;
                Limite_inferior = 31236.49;
                cuotaFija = 5850.76;
            }
            else if (sueldoMensual <= 93993.90)
            {
                porcentaje = 0.30;
                Limite_inferior = 49233.00;
                cuotaFija = 10837.02;
            }
            else if (sueldoMensual <= 125325.20)
            {
                porcentaje = 0.32;
                Limite_inferior = 93993.90;
                cuotaFija = 26177.04;
            }
            else if (sueldoMensual <= 375975.61)
            {
                porcentaje = 0.34;
                Limite_inferior = 125325.20;
                cuotaFija = 38243.68;
            }


            else if (sueldoMensual <= double.MaxValue)
            {
                porcentaje = 0.35;
                Limite_inferior = 375975.61;
                cuotaFija = 142119.38;

            }

            double isr = (sueldoMensual - Limite_inferior) * porcentaje + cuotaFija;

            return isr;
        }
    }
}
